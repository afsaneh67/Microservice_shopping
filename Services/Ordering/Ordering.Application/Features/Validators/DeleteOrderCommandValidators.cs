using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using Ordering.Application.Features.Commands.CheckoutOrder;
using Ordering.Application.Features.Commands.DeleteOrder;

namespace Ordering.Application.Features.Validators;
public class DeleteOrderCommandValidators : AbstractValidator<DeleteOrderCommand>

{
    public DeleteOrderCommandValidators()
    {
        RuleFor(x => x.Id)
    .NotEmpty()
    .NotNull()
    .WithMessage("{Id} is Required")
    .GreaterThan(0)
    .WithMessage("{Id} can not be -ve");
    }
}
