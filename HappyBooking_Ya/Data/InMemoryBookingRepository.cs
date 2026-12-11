namespace HappyBooking_Ya.Data
{
    /// <summary>
    /// Реализация интерфейса репозитория бронирований для in memory хранения
    /// </summary>
    public class InMemoryBookingRepository : IBookingRepository
    {
        /// <summary>
        /// Хранимый в памяти репозиторий бронирований в виде потокобезопасного словаря
        /// </summary>
        private readonly ConcurrentDictionary<Guid, BookingInfo> repoInMemory = new ConcurrentDictionary<Guid, BookingInfo>();

        /// <summary>
        /// Реализация метода получения бронирования по id
        /// </summary>
        /// <param name="id">Id бронирования</param>
        /// <returns> Завершенная задача с кземпляром класса бронирования </returns>
        public Task<BookingInfo?> GetBookingById(Guid id)
        {
            if (repoInMemory.TryGetValue(id, out var BookingFound))
            {
                return Task.FromResult(BookingFound);
            }
            return Task.FromResult<BookingInfo?>(null);
        }

        /// <summary>
        /// Реализация метода получения массива всех бронирований
        /// </summary>
        /// <returns> Массив бронирований </returns>
        public IEnumerable<BookingInfo> GetBookings()
        {
            IEnumerable<BookingInfo> query = repoInMemory.Values;

            return query;
        }

        /// <summary>
        /// Реализация метода, удаляющего запись о бронировании
        /// </summary>
        /// <param name="id"> идентификатор бронирования </param>
        /// <returns> результат операции </returns>
        public bool DeleteBooking(Guid id)
        {
            return repoInMemory.TryRemove(id, out var BookingToRemove);
        }

        /// <summary>
        /// Реализация метода создания бронирования
        /// </summary>
        /// <param name="eventId"> Идентификатор события для бронирования </param>
        /// <returns> Завершенная задача с экземпляром класса бронирования </returns>
        public Task<BookingInfo> CreateBooking(Guid eventId)
        {
            var newBookingGuid = Guid.NewGuid();

            var newBooking = new BookingInfo(
                newBookingGuid,
                eventId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                DateTime.MinValue
                );

            var booking = repoInMemory.GetOrAdd(newBookingGuid, newBooking);

            return Task.FromResult(newBooking);
        }

            /// <summary>
            /// Сохранение изменений в репозитории.
            /// Метод пустой, так как в данной реализации репозиторий находится в памяти и не требует операций с базой
            /// </summary>
            public void SaveChanges()
            {
                return;
            }
        }
    }
