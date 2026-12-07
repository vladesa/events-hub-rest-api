using Api.Dtos;
using Api.Modules.Errors;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Events.Commands;
using Domain.Categories;
using Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using DomainEventId = Domain.Events.EventId;

namespace Api.Controllers;

[ApiController]
[Route("events")]
[Produces("application/json")]
public class EventsController(
    ISender sender,
    IEventQueries eventQueries,
    IEventRepository eventRepository) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<EventDto>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] Guid? categoryId,
        [FromQuery] string? city,
        [FromQuery] EventStatus? status,
        CancellationToken cancellationToken)
    {
        var entities = await eventQueries.SearchAsync(
            search,
            categoryId.HasValue ? new CategoryId(categoryId.Value) : null,
            city,
            status,
            cancellationToken);

        return Ok(entities.Select(EventDto.FromDomainModel).ToList());
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventDto>> GetById(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var entity = await eventQueries.GetByIdAsync(new DomainEventId(id), cancellationToken);

        return entity.Match<ActionResult<EventDto>>(
            ev => Ok(EventDto.FromDomainModel(ev)),
            () => NotFound());
    }

    [HttpPost]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
            ev => CreatedAtAction(nameof(GetById), new { id = ev.Id.Value }, EventDto.FromDomainModel(ev)),
            e => e.ToObjectResult());
    }

    [HttpPut]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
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
            ev => Ok(EventDto.FromDomainModel(ev)),
            e => e.ToObjectResult());
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var input = new DeleteEventCommand { EventId = id };
        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult>(
            _ => NoContent(),
            e => e.ToObjectResult());
    }

    [HttpPost("{id:guid}/images")]
    [ProducesResponseType(typeof(EventImageDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventImageDto>> UploadImage(
        [FromRoute] Guid id,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        if (file is null || file.Length == 0)
        {
            ModelState.AddModelError(nameof(file), "File must not be empty.");
            return ValidationProblem(ModelState);
        }

        var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream, cancellationToken);
        memoryStream.Position = 0;

        var input = new UploadEventImageCommand
        {
            EventId = id,
            OriginalName = file.FileName,
            FileStream = memoryStream
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EventImageDto>>(
            img => Created(string.Empty, EventImageDto.FromDomainModel(img)),
            e => e.ToObjectResult());
    }

    [HttpPatch("{id:guid}/status")]
    [ProducesResponseType(typeof(EventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<EventDto>> ChangeStatus(
        [FromRoute] Guid id,
        [FromBody] ChangeEventStatusDto request,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var input = new ChangeEventStatusCommand
        {
            EventId = id,
            NewStatus = request.NewStatus,
            Reason = request.Reason
        };

        var result = await sender.Send(input, cancellationToken);

        return result.Match<ActionResult<EventDto>>(
            ev => Ok(EventDto.FromDomainModel(ev)),
            e => e.ToObjectResult());
    }

    [HttpGet("{id:guid}/status-history")]
    [ProducesResponseType(typeof(IReadOnlyList<EventStatusHistoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<EventStatusHistoryDto>>> GetStatusHistory(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        if (id == Guid.Empty)
        {
            ModelState.AddModelError(nameof(id), "Id must not be empty.");
            return ValidationProblem(ModelState);
        }

        var entity = await eventRepository.GetByIdWithHistoryAsync(new DomainEventId(id), cancellationToken);

        return entity.Match<ActionResult<IReadOnlyList<EventStatusHistoryDto>>>(
            ev => Ok(ev.StatusHistory.Select(EventStatusHistoryDto.FromDomainModel).ToList()),
            () => NotFound());
    }
}