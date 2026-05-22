using FluentValidation;
using SportShoes.Entities;

namespace SportShoes.Services.Validators
{
    public class BrandValidator : AbstractValidator<Brand>
    {
        public BrandValidator()
        {
            RuleFor(b => b.BrandName).NotEmpty()
                                     .WithMessage("Brand name is required.")
                                     .MaximumLength(50)
                                     .MinimumLength(3)
                                     .WithMessage("Brand name must be between 3 and 50 characters.");

            RuleFor(b => b.Country).NotEmpty()
                                   .WithMessage("Country name is required.")
                                   .MinimumLength(3)
                                   .WithMessage("Country name must be at least 3 characters.");
        }
    }
}
