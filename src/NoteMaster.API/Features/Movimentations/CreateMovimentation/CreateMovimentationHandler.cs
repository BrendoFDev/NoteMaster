using FluentValidation;
using MediatR;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Entities;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Movimentations.CreateMovimentation
{
    public class CreateMovimentationHandler(NoteMasterDbContext context, CreateMovimentationValidator validator) : IRequestHandler<CreateMovimentationCommand, Result<CreateMovimentationResponse>>
    {
        private readonly NoteMasterDbContext _context = context;
        private readonly IValidator<CreateMovimentationCommand> _validator = validator;
        public async Task<Result<CreateMovimentationResponse>> Handle(CreateMovimentationCommand request, CancellationToken cancellationToken)
        {
            var validate = await _validator.ValidateAsync(request, cancellationToken);

            if (!validate.IsValid)
            {
                var errors = validate.Errors.Select(x => x.ErrorMessage).ToList();
                return Result<CreateMovimentationResponse>.Failure(errors);
            }

            var movimentation = new Movimentation()
            {
                Title = request.Title,
                Type = request.Type
            };

            await _context.Movimentations.AddAsync(movimentation, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new CreateMovimentationResponse(movimentation.Id, movimentation.Title, movimentation.Type);

            return Result<CreateMovimentationResponse>.Success(response);
        }
    }
}
