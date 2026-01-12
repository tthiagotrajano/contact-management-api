using ContactManagement.ViewModel;
using FluentValidation;

namespace ContactManagement.Validators
{
    public class ContactViewModelValidator : AbstractValidator<ContactViewModel>
    {
        public ContactViewModelValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Name is required.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");

            RuleFor(c => c.Phone)
                .NotEmpty().WithMessage("Phone is required.");
        }
    }
}
