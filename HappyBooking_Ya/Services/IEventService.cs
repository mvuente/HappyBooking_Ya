namespace HappyBooking_Ya.Services
{
    /// <summary>
    /// Интерфейс сервиса обработки событий
    /// </summary>
    public interface IEventService
    {
        /// <summary>
        /// Объявление метода, выполняющего GET запрос
        /// </summary>
        /// <param name="id"> идентификатор события </param>
        /// <returns> Неизменяемый экземпляр события с заданным id </returns>
        public EventResponse GetEvent(Guid id);

        /// <summary>
        /// Объявление метода, выполняющего GET запрос
        /// </summary>
        /// <param name="title"> Параметр фильтра по названию события </param>
        /// <param name="from"> Параметр фильтра по дате начала периода </param>
        /// <param name="to"> Параметр фильтра по дате окончания периода </param>
        /// <param name="page"> Номер страницы возвращаемого массива </param>
        /// <param name="pageSize"> Размер страницы возвращаемого массива </param>
        /// <returns> Постраничный массив событий </returns>
        public PaginatedResult GetAllEvents(
            string? title = null,
            DateTime? from = null, 
            DateTime? to = null,
            int page = 1,
            int pageSize = 10);

        /// <summary>
        /// Объявление метода, выполняющего POST запрос
        /// </summary>
        /// <param name="eventDTO"> экземпляр класса с параметрами события </param>
        /// <returns> экземпляр созданного класса события </returns>
        public Event CreateEvent(EventDTO eventDTO);

        /// <summary>
        /// Объявление метода, выполняющего PUT запрос
        /// </summary>
        /// <param name="id"> идентификатор события </param>
        /// <param name="eventDTO"> экземпляр класса с параметрами события </param>
        public void ReplaceEvent(Guid id, EventDTO eventDTO);

        /// <summary>
        /// Объявление метода, выполняющего DELETE запрос
        /// </summary>
        /// <param name="id"> идентификатор события </param>
        /// <returns> численный результат операции </returns>
        public int DeleteEvent(Guid id);

        //public Task<BookingResponse> BookEventAsync(Guid id, CancellationToken ct);
    }
}
