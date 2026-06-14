using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Auth;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Note.CreateNote
{
    public class CreateNoteHandler(
        NoteMasterDbContext context,
        IValidator<CreateNoteCommand> validator,
        LoggedUser loggedUser) : IRequestHandler<CreateNoteCommand, Result<CreateNoteResponse>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly IValidator<CreateNoteCommand> _validator = validator;
        private readonly LoggedUser _loggedUser = loggedUser;

        public async Task<Result<CreateNoteResponse>> Handle(CreateNoteCommand request, CancellationToken cancellationToken)
        {
            var user = await _loggedUser.GetCurrentUser();

            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
            {
                var errors = validation.Errors.Select(x => x.ErrorMessage).ToList();
                return Result<CreateNoteResponse>.Failure(errors);
            }

            var note = new Infrastructure.Entities.Note()
            {
               Payload = request.Payload,
               Title = request.Title,
               UserId = user.Id
            };

            if (request.Tag.HasValue)
            {
                var tag = await _context.Tags.FirstOrDefaultAsync(x => x.Id == request.Tag);

                if (tag == null)
                    return Result<CreateNoteResponse>.Failure(["Tag não encontrada ou não existe"]);

                note.Tag = tag;
            }

            await _context.Notes.AddAsync(note, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new CreateNoteResponse(note.Id, note.Title);

            return Result<CreateNoteResponse>.Success(response);
        }
    }
}
