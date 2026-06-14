using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Note.GetNotesResume
{
    public class GetNotesResumeHandler(NoteMasterDbContext context, LoggedUser loggedUser) : IRequestHandler<GetNotesResumeQuery, Result<List<GetNotesResumeResponse>>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly LoggedUser _loggedUser = loggedUser;
        public async Task<Result<List<GetNotesResumeResponse>>> Handle(GetNotesResumeQuery request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var query = _context.Notes
                .AsNoTracking()
                .Where(x => x.UserId == user.Id);

            if (request.Tag.HasValue)
                query = query.Where(x => x.TagId == request.Tag);

            if (!string.IsNullOrEmpty(request.Term))
                query = query.Where(x => EF.Functions.Like(x.Title, $"{request.Term}"));

            var result = await query
                .Select(x => new GetNotesResumeResponse(
                    x.Id,
                    x.Title,
                    x.TagId,
                    x.Tag != null ? x.Tag.Name : null,
                    x.CreatedAt))
                .ToListAsync(cancellationToken);

            return Result<List<GetNotesResumeResponse>>.Success(result);
        }
    }
}
