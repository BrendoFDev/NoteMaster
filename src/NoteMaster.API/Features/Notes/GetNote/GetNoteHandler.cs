using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Note.GetNote
{
    public class GetNoteHandler(NoteMasterDbContext context, LoggedUser loggedUser) : IRequestHandler<GetNoteQuery, Result<GetNoteResponse>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly LoggedUser _loggedUser = loggedUser;
        public async Task<Result<GetNoteResponse>> Handle(GetNoteQuery request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var response = await _context.Notes
                .AsNoTracking()
                .Where(x => x.Id == request.Id && x.UserId == user.Id)
                .Select(x => new GetNoteResponse(x.Id, x.Title, x.TagId, x.Tag != null ? x.Tag.Name.ToString() : string.Empty, x.Payload))
                .FirstOrDefaultAsync(cancellationToken);

            if (response == null)
                return Result<GetNoteResponse>.Failure(["Nota não existe ou não foi encontrada"]);

            return Result<GetNoteResponse>.Success(response);
        }
    }
}
