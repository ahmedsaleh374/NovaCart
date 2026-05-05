using FluentValidation;
using Ordering.Application.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Application.Validators
{
    public class UpdateOrderCommandValidator:AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(o =>o.Id)
                .NotEmpty()
                .NotNull()
                .WithMessage("{Id} is required")
                .GreaterThan(0)
                .WithMessage("{TotalPrice} can not be -ve or 0");

            RuleFor(o => o.UserName)
                .NotEmpty()
                .WithMessage("{UserName} is required")
                .NotNull()
                .MaximumLength(70)
                .WithMessage("{UserName} must not exceed 70 characters");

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

            RuleFor(o => o.TotalPrice)
                .NotEmpty()
                .WithMessage("{TotalPrice} is required")
                .NotNull()
                .GreaterThan(-1)
                .WithMessage("{TotalPrice} can not be -ve");
        }
    }
}
