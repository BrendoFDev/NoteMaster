using MediatR;
using NoteMaster.API.Features.HelpCodes;

namespace NoteMaster.API.Features.Note.GetNote
{
    public record GetNoteQuery(Guid Id) : IRequest<Result<GetNoteResponse>>;
    public record GetNoteResponse(Guid Id, string Title, Guid? TagId, string TagName,string Payload);
}
