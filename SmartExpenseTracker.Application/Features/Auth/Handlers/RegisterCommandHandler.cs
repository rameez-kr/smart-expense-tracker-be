using MediatR;
using SmartExpenseTracker.Application.Common;
using SmartExpenseTracker.Application.DTOs;
using SmartExpenseTracker.Application.Features.Auth.Commands;

namespace SmartExpenseTracker.Application.Features.Auth.Handlers
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, BaseResponse<ProfileDto>>
    {
        public Task<BaseResponse<ProfileDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
