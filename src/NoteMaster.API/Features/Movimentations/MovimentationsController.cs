using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Features.Movimentations.CreateMovimentation;
using NoteMaster.API.Features.Movimentations.DeleteMovimentation;
using NoteMaster.API.Features.Movimentations.GetMovimentations;
using NoteMaster.API.Filter;

namespace NoteMaster.API.Features.Movimentations
{
    [Route("api/[controller]")]
    [ApiController]
    [AuthenticateUser]
    public class MovimentationsController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> CreateMovimentation([FromBody] CreateMovimentationCommand request)
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult<CreateMovimentationResponse>(this);
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteMovimentation([FromBody] DeleteMovimentationQuery request)
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult(this);
        }

        [HttpGet]
        public async Task<IActionResult> GetMovimentations([FromBody] GetMovimentationsQuery request)
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult<List<GetMovimentationsResponse>>(this);
        }
    }
}
