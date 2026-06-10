using FluentValidation;
using MediatR;
using NoteMaster.API.Features.HelpCodes;
using NoteMaster.API.Infrastructure.Entities;
using NoteMaster.API.Infrastructure.Persistence;

namespace NoteMaster.API.Features.Users.CreateUser
{
    public class CreateUserHandler(
        NoteMasterDbContext db,
        IValidator<CreateUserCommand> validator) : IRequestHandler<CreateUserCommand, Result<CreateUserResponse>>
    {
        private readonly NoteMasterDbContext _db = db;
        private readonly IValidator<CreateUserCommand> _validator = validator;

        public async Task<Result<CreateUserResponse>> Handle(
            CreateUserCommand command,
            CancellationToken cancellationToken)
        {
            var validation = await _validator.ValidateAsync(command, cancellationToken);
            if (!validation.IsValid)
            {
                var errors = validation.Errors.Select(x => x.ErrorMessage).ToList();
                return Result<CreateUserResponse>.Failure(errors);
            }

            var emailExists = _db.Users.Any(u => u.Email == command.Email);
            if (emailExists)
                throw new InvalidOperationException("E-mail já cadastrado.");

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = command.Name,
                Email = command.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(command.Password),
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync(cancellationToken);

            var response = new CreateUserResponse(user.Id, user.Name, user.Email);

            return Result<CreateUserResponse>.Success(response);
        }
    }
}
