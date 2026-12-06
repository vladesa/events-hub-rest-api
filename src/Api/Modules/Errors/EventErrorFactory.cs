using Application.Events.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class EventErrorFactory
{
    public static ObjectResult ToObjectResult(this EventException error)
    {
        return new ObjectResult(error.Message)
        {
            StatusCode = error switch
            {
                EventAlreadyExistsException => StatusCodes.Status409Conflict,
                EventNotFoundException or EventCategoriesNotFoundException => StatusCodes.Status404NotFound,
                InvalidEventStatusTransitionException => StatusCodes.Status400BadRequest,
                UnhandledEventException => StatusCodes.Status500InternalServerError,
                _ => throw new NotImplementedException("Event error handler not implemented")
            }
        };
    }
}