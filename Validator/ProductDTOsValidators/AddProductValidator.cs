using E_CommerceApi.DTOs.Product;
using FluentValidation;

namespace E_CommerceApi.Validator.ProductDTOsValidators
{
    public class AddProductValidator : AbstractValidator<AddProduct>
    {
        public AddProductValidator()
        {
            RuleFor(x => x.Name)
                .NotNull()
                .MinimumLength(4)
                .WithMessage("Product Name Should Be More Than 3 Characters");

            RuleFor(x => x.Description)
                .NotNull()
                .MinimumLength(21)
                .WithMessage("Product Description Should Be More Than 20 Characters");

            RuleFor(x => x.Price)
                .NotNull()
                .Must(price => price > 0)
                .WithMessage("Product Price Must Be Greater Than Zero");

            RuleFor(x => x.DiscountPercentage)
                .NotNull()
                .Must(d => d >= 0 && d <= 100)
                .WithMessage("Discount Percentage Must Be Between 0 and 100");

            RuleFor(x => x.QuantityInStock)
                .NotNull()
                .Must(q => q > 0)
                .WithMessage("Quantity In Stock Must Be More Than One");

            RuleFor(x => x.Images)
                .NotNull()
                .Must(images => images != null && images.Count > 0)
                .WithMessage("At Least One Image Per Product Is Required");

        }
    }
}
