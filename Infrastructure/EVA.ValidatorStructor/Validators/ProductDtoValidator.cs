using FluentValidation;
using EVA.Application.DTOClasses;

namespace EVA.ValidatorStructor.Validators
{
    public class ProductDtoValidator : AbstractValidator<ProductDto>
    {
        public ProductDtoValidator()
        {
            RuleFor(x => x.ProductName)
                .NotEmpty().WithMessage("Ürün adı boş olamaz")
                .MaximumLength(200).WithMessage("Ürün adı 200 karakterden uzun olamaz");
                
            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Birim fiyat 0'dan büyük olmalıdır");
                
            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz");
        }
    }
}

