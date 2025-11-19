using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace SmartExpenseTracker.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BaseController : ControllerBase
    {
        private readonly IMediator _mediator;

        protected BaseController(IMediator mediator)
        {
            _mediator = mediator;
        }
        protected IMediator Mediator => _mediator;
    }
}
