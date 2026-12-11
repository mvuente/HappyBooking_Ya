using HappyBooking_Ya.Data;
using HappyBooking_Ya.DTOs;
using HappyBooking_Ya.Enums;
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
        /// Массив бронирований для тестов
        /// </summary>
        private ConcurrentDictionary<Guid, BookingInfo> Bookings;

        /// <summary>
        /// Массив событий для тестов
        /// </summary>
        private List<Event> Events;

        /// <summary>
        /// Заглушка репозитория событий
        /// </summary>
        private Mock<IEventRepository> MockRepositoryEvents;

        /// <summary>
        /// Заглушка репозитория бронирований
        /// </summary>
        private Mock<IBookingRepository> MockRepositoryBookings;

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
        /// Конструктор класса
        /// </summary>
        public BookingServiceTest()
        {
            MockRepositoryBookings = new Mock<IBookingRepository>();
            BookingService = new BasicBookingService(MockRepositoryBookings.Object);
        }

        /// <summary>
        /// Метод тестирования создания брони существующего события
        /// </summary>
        [Fact]
        public async void BookExistingEventTest()
        {
            BookingInfo createdBooking = new BookingInfo(
                Guid.NewGuid(),
                EventExistId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                DateTime.MinValue);

            MockRepositoryBookings.Setup(method => method.CreateBooking(EventExistId)).ReturnsAsync(createdBooking);

            var createdResult = await BookingService.CreateBookingAsync(EventExistId);

            Assert.Equal(createdBooking, createdResult);
            Assert.Equal(BookingStatus.Pending, createdResult.Status);
            MockRepositoryBookings.Verify(repo => repo.CreateBooking(EventExistId), Times.Once);
        }
        
        /// <summary>
        /// Метод тестирования создания нескольких броней существующего события
        /// </summary>
        [Fact]
        public async void MultiBookExistingEventTest()
        {
            BookingInfo crtdBooking_frst = new BookingInfo(
                Guid.NewGuid(),
                EventExistId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                DateTime.MinValue);
            MockRepositoryBookings.Setup(method => method.CreateBooking(EventExistId)).ReturnsAsync(crtdBooking_frst);
            var crtdResult_frst = await BookingService.CreateBookingAsync(EventExistId);
            Assert.NotEqual(Guid.Empty, crtdResult_frst.Id);

            BookingInfo crtdBooking_scnd = new BookingInfo(
                Guid.NewGuid(),
                EventExistId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                DateTime.MinValue);           
            MockRepositoryBookings.Setup(method => method.CreateBooking(EventExistId)).ReturnsAsync(crtdBooking_scnd);
            var crtdResult_scnd = await BookingService.CreateBookingAsync(EventExistId);
            Assert.NotEqual(Guid.Empty, crtdResult_scnd.Id);
            Assert.NotEqual(crtdResult_frst.Id, crtdResult_scnd.Id);
        }
        /*
                /// <summary>
                /// Метод тестирования получения брони по id
                /// </summary>
                [Fact]
                public void GetBookingTest()
                {
                }
        */
    }
}
