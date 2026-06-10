using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Note.CreateNote
{
    public record CreateNoteCommand(string Title, Guid? Tag, string Payload, Guid User) : IRequest<Result<CreateNoteResponse>>;
    public record CreateNoteResponse(Guid Id, string Title);
}
