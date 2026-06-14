using MediatR;
using Microsoft.AspNetCore.Mvc;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Features.Note.CreateNote;
using NoteMaster.API.Features.Note.GetNote;
using NoteMaster.API.Features.Note.GetNotesResume;
using NoteMaster.API.Features.Note.UpdateNote;

namespace NoteMaster.API.Features.Note
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController(IMediator mediator) : ControllerBase
    {
        private readonly IMediator _mediator = mediator;

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateNoteCommand request)
        {
            var result = await _mediator.Send(request);

            return result.ToActionResult<CreateNoteResponse>(this);
        }

        [HttpGet]
        public async Task<IActionResult> GetNote([FromQuery] GetNoteQuery request)
        {
            var result = await _mediator.Send(request);
            return result.ToActionResult<GetNoteResponse>(this);
        }

        [HttpGet]
        public async Task<IActionResult> GetNotesResume([FromBody] GetNotesResumeQuery request)
        {
            var result = await _mediator.Send(request);

            return result.ToActionResult<List<GetNotesResumeResponse>>(this);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateNote([FromBody] UpdateNoteCommand request)
        {
            var result = await _mediator.Send(request);

            return result.ToActionResult<UpdateNoteResponse>(this);

        }
    }
}
