using HappyBooking_Ya.Data;
using HappyBooking_Ya.DTOs;
using HappyBooking_Ya.Enums;
using HappyBooking_Ya.models;
using HappyBooking_Ya.Services;
using HappyBooking_Ya.Workers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace HappyBooking_Ya.Test.Services
{
    public class BookingProcessorTest
    {
        /// <summary>
        /// Тестируемый экземпляр фонового сервиса обработки бронирований
        /// </summary>
        private BookingProcessor BookingProcessor;

        /// <summary>
        /// Экземпляр класса очереди бронирований 
        /// </summary>
        private readonly IBookingQueue _bookingIdQueue;

        /// <summary>
        /// Коллекция бронирований
        /// </summary>
        private readonly IBookingRepository _bookingRepository;

        /// <summary>
        /// Коллекция событий
        /// </summary>
        private readonly IEventRepository _eventRepository;

        /// <summary>
        /// Экземпляр логгера
        /// </summary>
        private readonly ILogger<BookingProcessor> _logger;

        /// <summary>
        /// Экземпляр события
        /// </summary>
        private readonly Event _createdEvent;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="bookingIdQueue"> Экземпляр класса очереди бронирований </param>
        /// <param name="bookingRepository"> Экземпляр коллекции бронирований </param>
        /// <param name="eventRepository"> Экземпляр коллекции событий </param>
        /// <param name="logger"> Экземпляр логгера </param>
        public BookingProcessorTest()
        {
            _bookingIdQueue = new InMemoryBookingQueue();
            _bookingRepository = new InMemoryBookingRepository();
            _eventRepository = new InMemoryEventRepository();
            _logger = NullLogger<BookingProcessor>.Instance; ;

            BookingProcessor = new BookingProcessor(_bookingIdQueue, _bookingRepository, _eventRepository, _logger);
            _createdEvent = _eventRepository.CreateEvent(new EventDTO
            {
                Title = "newEvent",
                Description = "CreatedForTest",
                StartAt = DateTime.UtcNow,
                EndAt = DateTime.UtcNow.AddDays(3)
            });
        }

        /// <summary>
        /// Метод тестирования обработки брони существующего события
        /// </summary>
        [Fact]
        public async Task ProcessExistingEventTest()
        {       
            var createdBookingInfo = await _bookingRepository.CreateBooking(_createdEvent.Id);
            _bookingIdQueue.Enqueue(createdBookingInfo.Id);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3)); 
            await BookingProcessor.StartAsync(cts.Token);

            try
            {
                BookingInfo? bookingToTest = null;
                while (!cts.Token.IsCancellationRequested)
                {
                    bookingToTest = await _bookingRepository.GetBookingById(createdBookingInfo.Id);

                    if (bookingToTest.Status == BookingStatus.Confirmed)
                    {
                        break;
                    }

                    await Task.Delay(20, cts.Token);
                }

                Assert.NotNull(bookingToTest);
                Assert.NotNull(bookingToTest.ProcessedAt);
                Assert.Equal(BookingStatus.Confirmed, bookingToTest.Status);
            }
            finally
            {
                await BookingProcessor.StopAsync(CancellationToken.None);
                BookingProcessor.Dispose();
            }
        }

        /// <summary>
        /// Метод тестирования обработки брони события, удаленного после создания запроса на бронирование
        /// </summary>
        [Fact]
        public async Task ProcessDeletedEventTest()
        {
            var createdBookingInfo = await _bookingRepository.CreateBooking(_createdEvent.Id);
            _bookingIdQueue.Enqueue(createdBookingInfo.Id);
            _eventRepository.DeleteEvent(_createdEvent.Id);

            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await BookingProcessor.StartAsync(cts.Token);

            try
            {
                BookingInfo? bookingToTest = null;
                while (!cts.Token.IsCancellationRequested)
                {
                    bookingToTest = await _bookingRepository.GetBookingById(createdBookingInfo.Id);

                    if (bookingToTest.Status == BookingStatus.Rejected)
                    {
                        break;
                    }

                    await Task.Delay(20, cts.Token);
                }

                Assert.NotNull(bookingToTest);
                Assert.NotNull(bookingToTest.ProcessedAt);
                Assert.Equal(BookingStatus.Rejected, bookingToTest.Status);
            }
            finally
            {
                await BookingProcessor.StopAsync(CancellationToken.None);
                BookingProcessor.Dispose();
            }
        }
    }
}
