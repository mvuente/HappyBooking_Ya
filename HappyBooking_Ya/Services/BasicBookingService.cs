namespace HappyBooking_Ya.Services
{
    /// <summary>
    /// Реализация интерфейса сервиса обработки бронирований
    /// </summary>
    public class BasicBookingService : IBookingService
    {
        /// <summary>
        /// Коллекция бронирований
        /// </summary>
        private readonly IBookingRepository bookingRepository;

        /// <summary>
        /// Сервис обработки событий
        /// </summary>
        private readonly IEventService eventService;

        /// <summary>
        /// Конструктор класса
        /// </summary>
        /// <param name="_bookingRepository">  Экземпляр репозитория бронирований</param>
        /// <param name="_eventService">  Экземпляр класса обработки событий</param>
        public BasicBookingService(IBookingRepository _bookingRepository, IEventService _eventService)
        {
            bookingRepository = _bookingRepository;
            eventService = _eventService;
        }

        /// <summary>
        /// Реализация метода, выполняющего получение брони по идентификатору
        /// </summary>
        /// <param name="bookingId"> идентификатор брони </param>
        /// <returns> Неизменяемый экземпляр бронирования с заданным id </returns>
        public async Task<BookingResponse> GetBookingByIdAsync(Guid bookingId)
        {
            var BookingFound = await bookingRepository.GetBookingById(bookingId);

            if (BookingFound == null)
            {
                throw new NotFoundException("бронирование", bookingId);
            }

            return new BookingResponse(
                BookingFound.Id,
                BookingFound.EventId,
                BookingFound.Status,
                BookingFound.CreatedAt,
                BookingFound.ProcessedAt);
        }

        /// <summary>
        /// Реализация метода, создающего бронь для указанного события
        /// </summary>
        /// <param name="eventId"> идентификатор события </param>
        /// <param name="ct"> токен отмены </param>
        /// <returns> неизменяемый экземпляр созданного класса брони </returns>
        public async Task<BookingResponse> CreateBookingAsync(Guid eventId, CancellationToken ct)
        {
            ct.ThrowIfCancellationRequested();

            var eventToBook = eventService.GetEvent(eventId);

            if (eventToBook == null)
            {
                throw new NotFoundException("событие", eventId);
            }

            var createdBooking = await bookingRepository.CreateBooking(eventId);

            return new BookingResponse(
                createdBooking.Id,
                createdBooking.EventId,
                createdBooking.Status,
                createdBooking.CreatedAt,
                createdBooking.ProcessedAt);
        }
    }
}
