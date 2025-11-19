using MediatR;
using Microsoft.AspNetCore.Mvc;
using SmartExpenseTracker.Application.DTOs;
using SmartExpenseTracker.Application.Features.Auth.Commands;

namespace SmartExpenseTracker.API.Controllers
{
    public class AuthController : BaseController
    {
        public AuthController(IMediator mediator) : base(mediator)
        {
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto request)
        {
            var command = new RegisterCommand
            {
                Email = request.Email,
                Password = request.Password,
                Name = request.Name
            };

            var result = await Mediator.Send(command);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return CreatedAtAction(nameof(Register), new { }, result);
        }
    }
}
