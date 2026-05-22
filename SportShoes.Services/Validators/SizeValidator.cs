using FluentValidation;
using SportShoes.Entities;

namespace SportShoes.Services.Validators
{
    public class SizeValidator:AbstractValidator<Size>
    {
        public SizeValidator()
        {
            RuleFor(z => z.Number).GreaterThan(0)
                                  .WithMessage("The size number must be greater than zero!")
                                  .PrecisionScale(3,1,false)
                                  .WithMessage("The value must be between 9 digits in total, including 2 decimal places.");
        }
    }
}
