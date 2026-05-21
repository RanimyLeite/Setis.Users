using FluentValidation;
using Setis.Users.Application.DTOs;
using Setis.Users.Application.Interfaces;

namespace Setis.Users.Application.Validators;

public class UpdateUserRequestValidator : AbstractValidator<UpdateUserRequest>
{
    private int _userId;

    public UpdateUserRequestValidator(IUserRepository userRepository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MaximumLength(50).WithMessage("Name must not exceed 50 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .MaximumLength(254).WithMessage("Email must not exceed 254 characters.")
            .EmailAddress().WithMessage("Email must be a valid email address.")
            .MustAsync(async (request, email, cancellation) =>
                !await userRepository.ExistsByEmailAsync(email, _userId, cancellation))
            .WithMessage("Email is already registered.");

        RuleFor(x => x.BirthDate)
            .Must(birthDate => birthDate <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Birth date cannot be in the future.");
    }

    /// <summary>
    /// Define o ID do usuário em atualização para validação de e-mail único.
    /// </summary>
    public void SetUserId(int userId) => _userId = userId;
}
