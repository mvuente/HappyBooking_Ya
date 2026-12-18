using HappyBooking_Ya.Controllers;
using HappyBooking_Ya.Data;
using HappyBooking_Ya.DTOs;
using HappyBooking_Ya.Enums;
using HappyBooking_Ya.Exceptions;
using HappyBooking_Ya.models;
using HappyBooking_Ya.Services;
using HappyBooking_Ya.Workers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Net.NetworkInformation;

namespace HappyBooking_Ya.Test.Services
{
    /// <summary>
    /// Класс юнит-тестов метода бронирования контроллера обработки событий 
    /// </summary>
    public class EventsControllerTest
    {
        /// <summary>
        /// Метод тестирования успешного создания брони события
        /// </summary>
        [Fact]
        public async Task BookEventAsyncTest()
        {
            var eventId = Guid.NewGuid();
            var MockEventService = new Mock<IEventService>();
            var MockBookingService = new Mock<IBookingService>();
            var bookingIdQueue = new InMemoryBookingQueue();
            var controller = new EventsController(MockEventService.Object, MockBookingService.Object, bookingIdQueue);
            var createdBooking = new BookingResponse(
                Guid.NewGuid(),
                eventId,
                BookingStatus.Pending,
                DateTime.UtcNow,
                null);

            MockBookingService.Setup(method => method.CreateBookingAsync(
                eventId,
                CancellationToken.None))
                .ReturnsAsync(createdBooking);
            var actionResult = await controller.BookEventAsync(eventId, CancellationToken.None);

            var acceptedResult = Assert.IsType<AcceptedAtRouteResult>(actionResult.Result);
            Assert.Equal(StatusCodes.Status202Accepted, acceptedResult.StatusCode);
            Assert.Equal(nameof(BookingsController.Get), acceptedResult.RouteName);
            Assert.NotNull(acceptedResult.RouteValues);
            Assert.Equal(createdBooking.Id, acceptedResult.RouteValues["id"]);

            var apiResult = Assert.IsType<ApiResult<BookingResponse>>(acceptedResult.Value);
            Assert.Equal(createdBooking.Id, apiResult.Data.Id);
        }
    }
}
