using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Cryptography;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Note.UpdateNote
{
    public class UpdateNoteHandler(NoteMasterDbContext context, LoggedUser loggedUser, EncryptionService encryptionService) : IRequestHandler<UpdateNoteCommand, Result<UpdateNoteResponse>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly LoggedUser _loggedUser = loggedUser;
        private readonly EncryptionService _encryptionService = encryptionService;

        public async Task<Result<UpdateNoteResponse>> Handle(UpdateNoteCommand request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var note = await _context.Notes.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (note is null)
                return Result<UpdateNoteResponse>.Failure(["Nota não existe ou não foi encontrada"]);

            if (request.TagId.HasValue)
            {
                var tag = await _context.Tags.FirstOrDefaultAsync(x => x.Id == request.TagId, cancellationToken);

                if (tag is null)
                    return Result<UpdateNoteResponse>.Failure(["Tag não existe ou não foi encontrada"]);

                note.Tag = tag;
            }

            if (!string.IsNullOrEmpty(request.Payload))
            {
                var payloadHash = _encryptionService.Encrypt(request.Payload);
                note.Payload = payloadHash;
            }

            if(!string.IsNullOrEmpty(request.Title))
                note.Title = request.Title;

            _context.SaveChanges();

            var response = new UpdateNoteResponse(note.Id, note.Title);
            return Result<UpdateNoteResponse>.Success(response);
        }
    }
}
