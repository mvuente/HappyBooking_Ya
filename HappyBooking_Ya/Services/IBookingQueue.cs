namespace HappyBooking_Ya.Services
{
    /// <summary>
    /// Интерфейс работы с очередью бронирований
    /// </summary>
    public interface IBookingQueue
    {
        /// <summary>
        /// Объявление метода помещения бронирования в очередь на обработку
        /// </summary>
        /// <param name="bookingIdToProcess"> Id бронирования для постановки в очередь </param>
        void Enqueue(Guid bookingIdToProcess);

        /// <summary>
        /// Объявление метода извлечения бронирования из очереди
        /// </summary>
        /// <param name="bookingIdProcessed"> Id бронирования, извлекаемого из очереди </param>
        /// <returns> Id извлеченного бронирования </returns>
        bool TryDequeue(out Guid bookingIdProcessed);
    }
}
