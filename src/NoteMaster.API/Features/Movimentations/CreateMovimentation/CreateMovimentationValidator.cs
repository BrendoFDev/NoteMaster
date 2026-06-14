using FluentValidation;

namespace NoteMaster.API.Features.Movimentations.CreateMovimentation
{
    public class CreateMovimentationValidator : AbstractValidator<CreateMovimentationCommand>
    {
        public CreateMovimentationValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("A movimentação deve possuir um título");
            RuleFor(x => x.Type).IsInEnum().WithMessage("Tipo de movimentação é inválido");
        }
    }
}
