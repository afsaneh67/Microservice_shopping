using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Ordering.Application.Features.Commands.CheckoutOrder;

namespace Ordering.Application.Features.Validators;
public class CheckOutOrderCommandValidators : AbstractValidator<CheckOurOrderCommand>

{
    public CheckOutOrderCommandValidators()
    {
        RuleFor(x => x.UserName)
            .NotEmpty()
            .WithMessage("{UserName} is Required")
            .NotNull()
            .MaximumLength(70)
            .WithMessage("{UserName} must not exceed 70 Char");

        RuleFor(x => x.TotalPrice)
            .NotEmpty()
            .WithMessage("{TotalPrice} is Required")
            .GreaterThanOrEqualTo(1) //>=1
            .WithMessage("{TotalPrice} باید بیشتر از 1 تومان باشد");

        RuleFor(x => x.EmailAddress)
            .NotEmpty().NotNull()
            .WithMessage("{EmailAddress} is Required");

        RuleFor(x => x.FirstName)
            .NotEmpty().NotNull()
            .WithMessage("{FirstName} is Required");
    }
}
