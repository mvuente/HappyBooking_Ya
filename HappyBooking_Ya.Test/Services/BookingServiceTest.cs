using HappyBooking_Ya.Data;
using HappyBooking_Ya.DTOs;
using HappyBooking_Ya.Enums;
using HappyBooking_Ya.Exceptions;
using HappyBooking_Ya.models;
using HappyBooking_Ya.Services;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace HappyBooking_Ya.Test.Services
{
    /// <summary>
    /// Класс юнит-тестов сервиса обработки бронирований
    /// </summary>
    public class BookingServiceTest
    {
        /// <summary>
        /// Заглушка репозитория бронирований
        /// </summary>
        private Mock<IBookingRepository> MockRepositoryBookings;

        /// <summary>
        /// Заглушка сервиса обработки событий
        /// </summary>
        private Mock<IEventService> MockService;

        /// <summary>
        /// Тестируемый экземпляр сервиса обработки бронирований
        /// </summary>
        private BasicBookingService BookingService;

        /// <summary>
        /// Параметр тестов - идентификатор существующего события
        /// </summary>
        private Guid EventExistId;

        /// <summary>
        /// Параметр тестов - идентификатор несуществующего события
        /// </summary>
        private Guid EventUnexistId;

        /// <summary>
        /// Параметр тестов - неизменяемый экземпляр существующего события
        /// </summary>
        private EventResponse existingEvent;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        public BookingServiceTest()
        {
            MockRepositoryBookings = new Mock<IBookingRepository>();
            MockService = new Mock<IEventService>();
            BookingService = new BasicBookingService(MockRepositoryBookings.Object, MockService.Object);
            EventExistId = Guid.NewGuid();
            EventUnexistId = Guid.NewGuid();
            existingEvent = new EventResponse(
                EventExistId,
                "first",
                "existing",
                DateTime.UtcNow,
                DateTime.UtcNow.AddDays(3));
        }

        /// <summary>
        /// Метод тестирования создания брони существующего события
        /// </summary>
        [Fact]
        public async Task BookExistingEventTest()
        {
            BookingInfo createdBooking = new BookingInfo(
                Guid.NewGuid(),
                EventExistId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                null);
            BookingResponse createdBookingRecord = new BookingResponse(
                createdBooking.Id,
                createdBooking.EventId,
                createdBooking.Status,
                createdBooking.CreatedAt,
                createdBooking.ProcessedAt);

            MockRepositoryBookings.Setup(method => method.CreateBooking(EventExistId)).ReturnsAsync(createdBooking);
            MockService.Setup(method => method.GetEvent(EventExistId)).Returns(existingEvent);

            var createdResult = await BookingService.CreateBookingAsync(EventExistId, CancellationToken.None);

            Assert.Equal(createdBookingRecord, createdResult);
            Assert.Equal(BookingStatus.Pending, createdResult.Status);
            MockRepositoryBookings.Verify(repo => repo.CreateBooking(EventExistId), Times.Once);
        }

        /// <summary>
        /// Метод тестирования создания нескольких броней существующего события
        /// </summary>
        [Fact]
        public async Task MultiBookExistingEventTest()
        {
            MockService.Setup(method => method.GetEvent(EventExistId)).Returns(existingEvent);
            MockRepositoryBookings.Setup(method => method.CreateBooking(EventExistId))
                .ReturnsAsync((Guid id) => new BookingInfo(
                    Guid.NewGuid(),
                    EventExistId,
                    BookingStatus.Pending,
                    DateTime.UtcNow,
                    null));

            var crtdResult_frst = await BookingService.CreateBookingAsync(EventExistId, CancellationToken.None);
            Assert.NotEqual(Guid.Empty, crtdResult_frst.Id);
            var crtdResult_scnd = await BookingService.CreateBookingAsync(EventExistId, CancellationToken.None);
            Assert.NotEqual(Guid.Empty, crtdResult_scnd.Id);
            Assert.NotEqual(crtdResult_frst.Id, crtdResult_scnd.Id);
            MockRepositoryBookings.Verify(repo => repo.CreateBooking(EventExistId), Times.Exactly(2));

        }

        /// <summary>
        /// Метод тестирования получения брони по id
        /// </summary>
        [Fact]
        public async Task GetBookingTest()
        {
            var bookingId = Guid.NewGuid();
            BookingInfo createdBooking = new BookingInfo(
                                                                                bookingId,
                EventExistId,
                BookingStatus.Confirmed,
                DateTime.UtcNow,
                null);
            BookingResponse createdBookingRecord = new BookingResponse(
                createdBooking.Id,
                createdBooking.EventId,
                createdBooking.Status,
                createdBooking.CreatedAt,
                createdBooking.ProcessedAt);

            MockRepositoryBookings.Setup(method => method.GetBookingById(bookingId)).ReturnsAsync(createdBooking);
            var createdResult = await BookingService.GetBookingByIdAsync(bookingId);
            Assert.Equal(BookingStatus.Confirmed, createdResult.Status);
            Assert.Equal(createdBookingRecord, createdResult);
            MockRepositoryBookings.Verify(repo => repo.GetBookingById(bookingId), Times.Once);
        }

        /// <summary>
        /// Метод тестирования создания брони несуществующего события
        /// </summary>
        [Fact]
        public async Task BookUnexistingEventTest()
        {
            MockService.Setup(method => method.GetEvent(EventUnexistId)).Throws(new NotFoundException("событие", EventUnexistId));
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => BookingService.CreateBookingAsync(EventUnexistId, CancellationToken.None));

            Assert.Equal($"событие с ID {EventUnexistId} не найден", exception.Message);
        }

        /// <summary>
        /// Метод тестирования создания брони удаленного события
        /// </summary>
        [Fact]
        public async Task BookDeletedEventTest()
        {
            var inMemoryEventRepo = new InMemoryEventRepository();
            var eventService = new BasicEventService(inMemoryEventRepo);
            BookingService = new BasicBookingService(MockRepositoryBookings.Object, eventService);

            var testEvent = eventService.CreateEvent(new EventDTO
                            {
                                Title = "newEvent",
                                Description = "CreatedForTest",
                                StartAt = DateTime.UtcNow,
                                EndAt = DateTime.UtcNow.AddDays(3)
                            });
            eventService.DeleteEvent(testEvent.Id);
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => BookingService.CreateBookingAsync(testEvent.Id, CancellationToken.None));
            Assert.Equal($"событие с ID {testEvent.Id} не найден", exception.Message);
        }

        // <summary>
        /// Метод тестирования получения брони по несуществующему id
        /// </summary>
        [Fact]
        public async Task GetUnexistingBookingTest()
        {
            var unexistBookingId = Guid.NewGuid();
            var exception = await Assert.ThrowsAsync<NotFoundException>(() => BookingService.GetBookingByIdAsync(unexistBookingId));

            Assert.Equal($"бронирование с ID {unexistBookingId} не найден", exception.Message);
        }
    }
}
