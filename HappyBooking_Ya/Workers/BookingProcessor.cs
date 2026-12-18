namespace HappyBooking_Ya.Workers
{
    /// <summary>
    /// Реализация фонового обработчика бронирований
    /// </summary>
    public class BookingProcessor : BackgroundService
    {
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
        /// Конструктор класса
        /// </summary>
        /// <param name="bookingIdQueue"> Экземпляр класса очереди бронирований </param>
        /// <param name="bookingRepository"> Экземпляр коллекции бронирований </param>
        /// <param name="eventRepository"> Экземпляр коллекции событий </param>
        /// <param name="logger"> Экземпляр логгера </param>
        public BookingProcessor(IBookingQueue bookingIdQueue,
                                IBookingRepository bookingRepository,
                                IEventRepository eventRepository,
                                ILogger<BookingProcessor> logger)
        {
            _bookingIdQueue = bookingIdQueue;
            _bookingRepository = bookingRepository;
            _eventRepository = eventRepository;
            _logger = logger;
        }

        /// <summary>
        /// Основной метод воркера
        /// </summary>
        /// <param name="ct"> Токен отмены </param>
        /// <returns> Экземпляр выполняемой работы </returns>
        protected override async Task ExecuteAsync(CancellationToken ct)
        {
            while (!ct.IsCancellationRequested)
            {
                try
                {
                    if (_bookingIdQueue.TryDequeue(out var bookingId))
                    {
                        await Task.Delay(TimeSpan.FromSeconds(2), ct);

                        var bookingToProcess = await _bookingRepository.GetBookingById(bookingId);

                        if (bookingToProcess != null && bookingToProcess.Status == BookingStatus.Pending)
                        {
                            var oldBookingStatus = bookingToProcess.Status;
                            var eventToBook = _eventRepository.GetEventById(bookingToProcess.EventId);
                            bookingToProcess.Status = eventToBook == null ? BookingStatus.Rejected : BookingStatus.Confirmed;   
                            bookingToProcess.ProcessedAt = DateTime.UtcNow;
                            _logger.LogInformation(
                                "Booking {BookingId} status changed from {OldStatus} to {NewStatus}",
                                bookingId,
                                oldBookingStatus,
                                bookingToProcess.Status);
                            _bookingRepository.SaveChanges();
                        }
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error occurred in booking processor loop.");
                }
            }
        }
    }
}
