using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Ordering.Application.Features.Commands.CheckoutOrder;
using Ordering.Application.Features.Commands.CheckoutOrderV2;

namespace Ordering.Application.Features.Validators;
public class CheckOutOrderCommandValidatorsV2 : AbstractValidator<CheckOurOrderCommandV2>

{
    public CheckOutOrderCommandValidatorsV2()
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
    }
}
