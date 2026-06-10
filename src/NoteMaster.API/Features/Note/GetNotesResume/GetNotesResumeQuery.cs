using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Note.GetNotesResume
{
    public record GetNotesResumeQuery(Guid? Tag, string? Term) : IRequest<Result<List<GetNotesResumeResponse>>>;
    public record GetNotesResumeResponse(Guid NoteId, string Title, Guid? TagId, string? TagName, DateTime CreatedAt);
}
