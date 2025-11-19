using MediatR;
using SmartExpenseTracker.Application.Common;
using SmartExpenseTracker.Application.DTOs;

namespace SmartExpenseTracker.Application.Features.Auth.Commands
{
    public class RegisterCommand : IRequest<BaseResponse<ProfileDto>>
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
