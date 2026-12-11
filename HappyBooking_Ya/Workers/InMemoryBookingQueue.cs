

namespace HappyBooking_Ya.Workers
{
    /// <summary>
    /// Реализация интерфейса работы с очередью бронирований
    /// </summary>
    public class InMemoryBookingQueue : IBookingQueue
    {
        /// <summary>
        /// Очередь бронирований
        /// </summary>
        private readonly ConcurrentQueue<Guid> _bookingIdQueue = new();

        /// <summary>
        /// Реализация метода помещения бронирования в очередь на обработку
        /// </summary>
        /// <param name="bookingIdToProcess"> Id бронирования для постановки в очередь </param>
        public void Enqueue(Guid bookingIdToProcess)
        {
            _bookingIdQueue.Enqueue(bookingIdToProcess);
        }

        /// <summary>
        /// Реализация метода извлечения бронирования из очереди
        /// </summary>
        /// <param name="bookingIdProcessed"> Id бронирования, извлекаемого из очереди </param>
        /// <returns> Id извлеченного бронирования </returns>
        public bool TryDequeue(out Guid bookingIdProcessed)
        {
            return _bookingIdQueue.TryDequeue(out bookingIdProcessed);
        }
        
    }
}
