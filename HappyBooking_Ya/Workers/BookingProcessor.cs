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
        /// Конструктор класса
        /// </summary>
        /// <param name="bookingIdQueue"> Экземпляр класса очереди бронирований </param>
        /// <param name="bookingRepository"> Экземпляр коллекции бронирований </param>
        public BookingProcessor(IBookingQueue bookingIdQueue, IBookingRepository bookingRepository)
        {
            _bookingIdQueue = bookingIdQueue;
            _bookingRepository = bookingRepository;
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
                            bookingToProcess.Status = BookingStatus.Confirmed;
                            bookingToProcess.ProcessedAt = DateTime.UtcNow;
                            _bookingRepository.SaveChanges();
                        }
                    }
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested)
                {
                    break;
                }
                await Task.Delay(TimeSpan.FromSeconds(2), ct);
            }
        }
    }
}
