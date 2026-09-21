using Matchly.Api.Models;
using Matchly.Application.Users;
using Microsoft.AspNetCore.Mvc;

namespace Matchly.Api.Controllers;

[ApiController]
[Route("users")]
public sealed class UsersController : ControllerBase
{
    private readonly CreateUserCommandHandler _createUserHandler;
    private readonly GetUserQueryHandler _getUserHandler;
    private readonly UpdateUserCommandHandler _updateUserHandler;
    private readonly DeleteUserCommandHandler _deleteUserHandler;

    public UsersController(
        CreateUserCommandHandler createUserHandler,
        GetUserQueryHandler getUserHandler,
        UpdateUserCommandHandler updateUserHandler,
        DeleteUserCommandHandler deleteUserHandler)
    {
        _createUserHandler = createUserHandler;
        _getUserHandler = getUserHandler;
        _updateUserHandler = updateUserHandler;
        _deleteUserHandler = deleteUserHandler;
    }

    [HttpGet("h")]
    public async Task<IActionResult> health()
    {
      return Ok("Solo se prueban cositas");
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _createUserHandler.HandleAsync(
            new CreateUserCommand(
                request.FirstName,
                request.LastName,
                request.BirthDate,
                request.Bio),
            cancellationToken);

        return CreatedAtAction(
            nameof(Get),
            new { id = user.Id },
            ToResponse(user));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(
        Guid id,
        CancellationToken cancellationToken)
    {
        var user = await _getUserHandler.HandleAsync(
            new GetUserQuery(id),
            cancellationToken);

        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _updateUserHandler.HandleAsync(
            new UpdateUserCommand(
                id,
                request.FirstName,
                request.LastName,
                request.BirthDate,
                request.Bio),
            cancellationToken);

        return user is null ? NotFound() : Ok(ToResponse(user));
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _deleteUserHandler.HandleAsync(
            new DeleteUserCommand(id),
            cancellationToken);

        return deleted ? NoContent() : NotFound();
    }

    private static UserResponse ToResponse(UserDto user)
    {
        return new UserResponse(
            user.Id,
            user.FirstName,
            user.LastName,
            user.BirthDate,
            user.Bio);
    }
}
