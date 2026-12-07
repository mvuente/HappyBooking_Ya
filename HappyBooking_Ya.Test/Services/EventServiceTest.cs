using FluentValidation.TestHelper;
using HappyBooking_Ya.Data;
using HappyBooking_Ya.DTOs;
using HappyBooking_Ya.Exceptions;
using HappyBooking_Ya.models;
using HappyBooking_Ya.Services;
using HappyBooking_Ya.Util;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using Moq;
using System.Net;

namespace HappyBooking_Ya.UnitTest.Services
{
    /// <summary>
    /// Класс юнит-тестов сервиса обработки событий
    /// </summary>
    public class EventServiceTest
    {
        /// <summary>
        /// Массив событий для тестов
        /// </summary>
        private List<Event> Events;

        /// <summary>
        /// Заглушка репозитория событий
        /// </summary>
        private Mock<IEventRepository> MockRepository;

        /// <summary>
        /// Заглушка сервиса обработки событий
        /// </summary>
        private Mock<IBookingService> MockService;

        /// <summary>
        /// Тестируемый экземпляр сервиса обработки событий
        /// </summary>
        private BasicEventService EventService;

        /// <summary>
        /// DTO с набором параметров для обновления события
        /// </summary>
        private EventDTO RequestUpdate;

        /// <summary>
        /// Экземпляр класса, выполняющего фильтрацию
        /// </summary>
        private readonly EventFilter Filter;

        /// <summary>
        /// Параметр тестов - дата начала события
        /// </summary>
        private DateTime Start1;

        /// <summary>
        /// Параметр тестов - дата начала события
        /// </summary>
        private DateTime Start2;

        /// <summary>
        /// Параметр тестов - дата начала события
        /// </summary>
        private DateTime Start3;

        /// <summary>
        /// Параметр тестов - дата окончания события
        /// </summary>
        private DateTime End1;

        /// <summary>
        /// Параметр тестов - дата окончания события
        /// </summary>
        private DateTime End2;

        /// <summary>
        /// Параметр тестов - дата окончания события
        /// </summary>
        private DateTime End3;

        /// <summary>
        /// Параметр тестов - идентификатор события
        /// </summary>
        private Guid EventId1;

        /// <summary>
        /// Параметр тестов - идентификатор события
        /// </summary>
        private Guid EventId2;

        /// <summary>
        /// Параметр тестов - идентификатор события
        /// </summary>
        private Guid EventId3;

        /// <summary>
        /// Параметр тестов - идентификатор несуществующего события
        /// </summary>
        private Guid UnexistingGuid;
        

        /// <summary>
        /// Конструктор класса
        /// </summary>
        public EventServiceTest()
        {
            MockRepository = new Mock<IEventRepository>();
            MockService = new Mock<IBookingService>();
            EventService = new BasicEventService(MockRepository.Object, MockService.Object);
            Filter = new EventFilter();
            Start1 = DateTime.UtcNow.AddDays(1);
            Start2 = DateTime.UtcNow.AddDays(2);
            Start3 = DateTime.UtcNow.AddDays(4);
            End1 = DateTime.UtcNow.AddDays(3);
            End2 = DateTime.UtcNow.AddDays(4);
            End3 = DateTime.UtcNow.AddDays(6); 
            EventId1 = Guid.NewGuid();
            EventId2 = Guid.NewGuid();
            EventId3 = Guid.NewGuid();
            UnexistingGuid = Guid.NewGuid();

            Events = new List<Event>
                {
                    new (EventId1,
                        "Start",
                        "Первое",
                        Start1,
                        End1),
                    new (EventId2,
                        "Constant",
                        "Второе",
                        Start2,
                        End2),
                    new (EventId3,
                        "Finish",
                        "Последнее",
                        Start3,
                        End3)
                };

            RequestUpdate = new EventDTO
            {
                Title = "updatedEvent",
                Description = "CreatedFromTest",
                StartAt = Start2,
                EndAt = End2
            };
        }

        /// <summary>
        /// Метод тестирования получения события по id
        /// </summary>
        [Fact]
        public void GetEventByIdTest()
        {
            MockRepository.Setup(method => method.GetEventById(EventId1)).Returns(Events.First());

            var result = EventService.GetEvent(EventId1);

            Assert.Equal(EventId1, result.Id);
            Assert.Equal("Start", result.Title);
            Assert.Equal("Первое", result.Description);
            Assert.Equal(Start1, result.StartAt);
            Assert.Equal(End1, result.EndAt);
        }

        /// <summary>
        /// Метод тестирования получения всех событий
        /// </summary>
        [Fact]
        public void GetAllEventsTest()
        {          
            MockRepository.Setup(method => method.GetEvents()).Returns(Events);

            var pagedResult = EventService.GetAllEvents();

            Assert.Equal(3, pagedResult.TotalEventsNumber);
            Assert.Equal("Start", pagedResult.Events.First().Title);
            Assert.Equal("Finish", pagedResult.Events.Last().Title);
        }

        /// <summary>
        /// Метод тестирования создания события
        /// </summary>
        [Fact]
        public void CreateEventTest()
        {
            var startAt3 = DateTime.UtcNow.AddDays(2);
            var endAt3 = DateTime.UtcNow.AddDays(4);

            EventDTO request = new EventDTO {
                Title = "newEvent",
                Description = "CreatedFromTest",
                StartAt = startAt3,
                EndAt = endAt3 };

            Event createdEvent = new Event (
                EventId3,
                "newEvent",
                "CreatedFromTest",
                startAt3,
                endAt3);
                
            MockRepository.Setup(method => method.CreateEvent(request)).Returns(createdEvent);

            var createdResult = EventService.CreateEvent(request);

            Assert.Equal(createdEvent, createdResult);
            MockRepository.Verify(repo => repo.CreateEvent(request), Times.Once);
        }

        /// <summary>
        /// Метод тестирования удаления события
        /// </summary>
        [Fact]
        public void DeleteEventTest()
        {
            MockRepository.Setup(method => method.DeleteEvent(EventId1)).Returns(1);

            var methodResult = EventService.DeleteEvent(EventId1);
            var expectedResult = 1;

            Assert.Equal(expectedResult, methodResult);
            MockRepository.Verify(repo => repo.DeleteEvent(EventId1), Times.Once);
        }

        /// <summary>
        /// Метод тестирования обновления события
        /// </summary>
        [Fact]
        public void ReplaceEventTest()
        {
            Event foundEvent = new Event(
                EventId2,
                "Constant",
                "Второе",
                Start2,
                End2);

            MockRepository.Setup(method => method.GetEventById(EventId2)).Returns(foundEvent);
            EventService.ReplaceEvent(EventId2, RequestUpdate);
  
            MockRepository.Verify(repo => repo.GetEventById(EventId2), Times.Once);
            Assert.Equal("updatedEvent", foundEvent.Title);
            Assert.Equal("CreatedFromTest", foundEvent.Description);    
        }

        /// <summary>
        /// Метод тестирования фильтрации событий по заголовку
        /// </summary>
        [Fact]
        public void FilterTitleEventTest()
        {
            var expectedResult = new List<string> { "Start", "Constant" };
            var notExpectedResult = "Finish";
            var stringExist = "ta";
            var stringDoesntExist = "gost";
            string? emptyTitle = null;

            var result = Filter.FilterByTitle(Events, stringExist).ToList(); 

            Assert.All(expectedResult, title => Assert.Contains(result, r => r.Title == title));
            Assert.DoesNotContain(notExpectedResult, result.Select(Event => Event.Title));

            result = Filter.FilterByTitle(Events, stringDoesntExist).ToList();
            Assert.Empty(result);

            result = Filter.FilterByTitle(Events, emptyTitle).ToList();
            Assert.Equal(3, result.Count());
        }

        /// <summary>
        /// Метод тестирования фильтрации событий по дате начала
        /// </summary>
        [Fact]
        public void FilterStartDateEventTest()
        {
            var notExpectedResult = new List<DateTime> { Start1, Start2 };
            var expectedResult = new List<DateTime>  { Start3 };
            var dateForCorrectRequest = DateTime.UtcNow.AddDays(3);
            var dateForUncorrectRequest = DateTime.UtcNow.AddDays(10);
            DateTime? emptyDate = null;

            var result = Filter.FilterByStart(Events, dateForCorrectRequest).ToList();

            Assert.All(expectedResult, startAt => Assert.Contains(result, r => r.StartAt == startAt));
            Assert.All(notExpectedResult, startAt => Assert.DoesNotContain(result, r => r.StartAt == startAt));

            result = Filter.FilterByStart(Events, dateForUncorrectRequest).ToList();
            Assert.Empty(result);

            result = Filter.FilterByStart(Events, emptyDate).ToList();
            Assert.Equal(3, result.Count());
        }

        /// <summary>
        /// Метод тестирования фильтрации событий по дате окончания
        /// </summary>
        [Fact]
        public void FilterEndDateEventTest()
        {
            var expectedResult = new List<DateTime> { End1, End2 };
            var notExpectedResult = new List<DateTime> { End3 };
            var dateForCorrectRequest = DateTime.UtcNow.AddDays(5);
            var dateForUncorrectRequest = DateTime.UtcNow.AddDays(1);
            DateTime? emptyDate = null;

            var result = Filter.FilterByEnd(Events, dateForCorrectRequest).ToList();

            Assert.All(expectedResult, endAt => Assert.Contains(result, r => r.EndAt == endAt));
            Assert.All(notExpectedResult, endAt => Assert.DoesNotContain(result, r => r.EndAt == endAt));

            result = Filter.FilterByEnd(Events, dateForUncorrectRequest).ToList();
            Assert.Empty(result);

            result = Filter.FilterByEnd(Events, emptyDate).ToList();
            Assert.Equal(3, result.Count());
        }

        /// <summary>
        /// Метод тестирования пагинации событий 
        /// </summary>
        [Fact]
        public void PageEventTest()
        {
            var result = Filter.PaginateEvents(Events, 1, 2);

            Assert.Equal(2, result.Count());
            Assert.Equal("Start", result.First().Title);
            Assert.Equal("Constant", result.Last().Title);

            result = Filter.PaginateEvents(Events, 2, 2);
            Assert.Single(result);

            result = Filter.PaginateEvents(Events, 2, 4);
            Assert.Empty(result);
        }

        /// <summary>
        /// Метод тестирования комбинированной фильтрации событий
        /// </summary>
        [Fact]
        public void GetAllEventsFilteredTest()
        {
            MockRepository.Setup(method => method.GetEvents()).Returns(Events);

            var pagedResult = EventService.GetAllEvents("ta", null, DateTime.UtcNow.AddDays(3), 1, 1);

            Assert.Equal(1, pagedResult.TotalEventsNumber);
            Assert.Equal("Start", pagedResult.Events.First().Title);
        }

        /// <summary>
        /// Метод тестирования исключений при GET запросе с несуществующим id
        /// </summary>
        [Fact]
        public void IncorrectIdExceptionTest()
        {
            var exception = Assert.Throws<NotFoundException>(() => EventService.GetEvent(UnexistingGuid));

            Assert.Equal($"событие с ID {UnexistingGuid} не найден", exception.Message); 
        }

        /// <summary>
        /// Метод тестирования исключений при запросе обновления с несуществующим id
        /// </summary>
        [Fact]
        public void IncorrectIdUpdateExceptionTest()
        {
            
            var exception = Assert.Throws<NotFoundException>(() => EventService.ReplaceEvent(UnexistingGuid, RequestUpdate));

            Assert.Equal($"событие с ID {UnexistingGuid} не найден", exception.Message);
        }

        /// <summary>
        /// Метод тестирования исключений при запросе удаления с несуществующим id
        /// </summary>
        [Fact]
        public void IncorrectIdDeleteExceptionTest()
        {
            var exception = Assert.Throws<NotFoundException>(() => EventService.DeleteEvent(UnexistingGuid));

            Assert.Equal($"событие с ID {UnexistingGuid} не найден", exception.Message);
        }

        /// <summary>
        /// Метод тестирования исключений при запросе с некорректными параметрами пагинации
        /// </summary>
        [Fact]
        public void InvalidPageParamsExceptionTest()
        {            
            var exception = Assert.Throws<FluentValidation.ValidationException>(() => EventService.GetAllEvents(null, null, null, 0, 10));
            exception = Assert.Throws<FluentValidation.ValidationException>(() => EventService.GetAllEvents(null, null, null, 1, -10));
        }

        /// <summary>
        /// Метод тестирования исключений при запросе с некорректными датами: дата начала больше даты окончания
        /// </summary>
        [Fact]
        public void IncorrectStartEndDatesExceptionTests()
        {
            var eventDTO = new EventDTO
            {
                Title = "incorrectDateDTO",
                Description = "DTO with incorrect dates",
                StartAt = End2,
                EndAt = Start2
            };
            var dateValidator = new EventValidator();
            var result = dateValidator.TestValidate(eventDTO);
            Assert.False(result.IsValid == true);
            result.ShouldHaveValidationErrorFor(x => x.StartAt);   
        }
    }
}
