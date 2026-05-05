using FluentValidation;
using Ordering.Application.Commands;
using Ordering.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application.Validators
{
    public class CheckoutOrderCommandValidator : AbstractValidator<CheckoutOrderCommand>
    {
        public CheckoutOrderCommandValidator()
        {
            RuleFor(o => o.UserName)
                .NotEmpty()
                .WithMessage("{UserName} is required")
                .NotNull()
                .MaximumLength(70)
                .WithMessage("{UserName} must not exceed 70 characters");

            RuleFor(o => o.TotalPrice)
                .NotEmpty()
                .WithMessage("{TotalPrice} is required")
                .NotNull()
                .GreaterThan(-1)
                .WithMessage("{TotalPrice} do not be -ve");

            RuleFor(o => o.FirstName)
                .NotEmpty()
                .WithMessage("{FirstName} is required")
                .NotNull()
                .MaximumLength(20)
                .WithMessage("{FirstName} must not exceed 20 characters");

            RuleFor(o => o.LastName)
                .NotEmpty()
                .WithMessage("{LastName} is required")
                .NotNull()
                .MaximumLength(20)
                .WithMessage("{LastName} must not exceed 20 characters");

            RuleFor(o => o.EmailAddress)
                .NotEmpty()
                .WithMessage("{EmailAddress} is required");


        }
    }
}
