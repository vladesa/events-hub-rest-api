using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Events.Commands;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("events")]
public class EventsController(
    ISender sender,
    IEventQueries eventQueries) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<EventDto>>> GetAll(CancellationToken cancellationToken)
    {
        var entities = await eventQueries.GetAllAsync(cancellationToken);
        return Ok(entities.Select(EventDto.FromDomainModel).ToList());
    }

    [HttpPost]
    public async Task<ActionResult<EventDto>> Create(
        [FromBody] CreateEventDto request,
        CancellationToken cancellationToken)
    {
        var input = new CreateEventCommand
        {
            Title = request.Title,
            Description = request.Description,
            CategoryIds = request.CategoryIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EventDto>>(
            e => StatusCode(StatusCodes.Status201Created, EventDto.FromDomainModel(e)),
            err => err.ToObjectResult());
    }

    [HttpPut]
    public async Task<ActionResult<EventDto>> Update(
        [FromBody] UpdateEventDto request,
        CancellationToken cancellationToken)
    {
        var input = new UpdateEventCommand
        {
            EventId = request.Id,
            Title = request.Title,
            Description = request.Description,
            CategoryIds = request.CategoryIds,
            Details = request.Details?.ToDomainModel()
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EventDto>>(
            e => Ok(EventDto.FromDomainModel(e)),
            err => err.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var input = new DeleteEventCommand { EventId = id };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            err => err.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    public async Task<ActionResult<EventImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile? file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "File is required.");
            return ValidationProblem(ModelState);
        }

        await using var stream = file.OpenReadStream();

        var input = new UploadEventImageCommand
        {
            EventId = id,
            OriginalName = file.FileName,
            FileStream = stream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EventImageDto>>(
            img => StatusCode(StatusCodes.Status201Created, EventImageDto.FromDomainModel(img)),
            err => err.ToObjectResult());
    }
}