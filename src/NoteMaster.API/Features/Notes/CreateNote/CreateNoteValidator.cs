using FluentValidation;

namespace NoteMaster.API.Features.Note.CreateNote
{
    public class CreateNoteValidator : AbstractValidator<CreateNoteCommand>
    {
        public CreateNoteValidator()
        {
            RuleFor(x => x.User).NotEmpty().WithMessage("Usuário não pode ser vazio");
            RuleFor(x => x.Title).NotEmpty().WithMessage("A nota precisa de um título");
            RuleFor(x => x.Payload).NotEmpty().WithMessage("A nota não pode ser vazia");
        }
    }
}
