using E_CommerceApi.DTOs.UserDTO;
using FluentValidation;

namespace E_CommerceApi.Validator.UserDTOsValidators
{
    public class UpdateUserValidator : AbstractValidator<UpdateUser>
    {
        public UpdateUserValidator()
        {
            RuleFor(u => u.Username)
                .MinimumLength(3).NotNull()
                .WithMessage("User Name Should Be More Than 2 Alphabits");

            RuleFor(u => u.FirstName)
                .MinimumLength(3).NotNull()
                .WithMessage("FirstName Should Be More Than 2 Alphabits");

            RuleFor(u => u.LastName)
                .MinimumLength(3).NotNull()
                .WithMessage("LastName Should Be More Than 2 Alphabits");

            RuleFor(u => u.Email)
                .EmailAddress().NotNull()
                .WithMessage("Invalid Email");

            RuleFor(i => i.Password)
                .MinimumLength(6).NotNull()
                .WithMessage("The Password Should Be More Than 5 Characters");

            RuleFor(i => i.ProfileImage)
                .NotNull()
                .Must(file => file?.Length <= 2 * 1024 * 1024)
                .WithMessage("The Picture Size Is Very Large");
        }
    }
}
