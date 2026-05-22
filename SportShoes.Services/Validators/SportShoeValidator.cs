using FluentValidation;
using SportShoes.Entities;

namespace SportShoes.Services.Validators
{
    public class SportShoeValidator : AbstractValidator<SportShoe>
    {
        public SportShoeValidator()
        {
            RuleFor(s => s.Model).NotEmpty()
                                 .WithMessage("The model is required.")
                                 .MaximumLength(150)
                                 .MinimumLength(3)
                                 .WithMessage("The model must be between 3 and 50 characters.");

            RuleFor(s => s.Price).GreaterThan(0)
                                 .WithMessage("The price must be greater than zero!")
                                 .PrecisionScale(9, 2, false)
                                 .WithMessage("The value must be between 9 digits in total, including 2 decimal places.");
            
            RuleFor(s => s.SportId).GreaterThan(0)
                                 .WithMessage("Sport is required!");
            
            RuleFor(s => s.SizeId).GreaterThan(0)
                                  .WithMessage("Size is required!");
            
            RuleFor(s => s.BrandId).GreaterThan(0)
                                   .WithMessage("Brand is required!");


        }
    }
}
