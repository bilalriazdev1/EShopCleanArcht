using FluentValidation;

namespace EShop.Application.Orders.Commands.UpdateOrder
{
    public class UpdateOrderCommandValidator : AbstractValidator<UpdateOrderCommand>
    {
        public UpdateOrderCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.RefNo)
                .NotEmpty().WithMessage("Reference number is required.")
                .MaximumLength(50).WithMessage("Reference number must not exceed 50 characters.");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Order date is required.");

            RuleFor(x => x.Notes)
                .MaximumLength(2000).WithMessage("Notes must not exceed 2000 characters.");

            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Customer is required.");
        }
    }
}
