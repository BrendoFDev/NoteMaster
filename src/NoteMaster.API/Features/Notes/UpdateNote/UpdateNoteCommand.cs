using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Note.UpdateNote
{
    public record UpdateNoteCommand(Guid Id, string? Payload, string? Title, Guid? TagId) : IRequest<Result<UpdateNoteResponse>>;
    public record UpdateNoteResponse(Guid Id, string Title);
}
