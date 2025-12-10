using FluentValidation;
using EVA.Application.DTOClasses;

namespace EVA.ValidatorStructor.Validators
{
    public class AttributeDtoValidator : AbstractValidator<AttributeDto>
    {
        public AttributeDtoValidator()
        {
            RuleFor(x => x.AttributeName)
                .NotEmpty().WithMessage("Özellik adı boş olamaz")
                .MaximumLength(100).WithMessage("Özellik adı 100 karakterden uzun olamaz");
                
            RuleFor(x => x.DataType)
                .NotEmpty().WithMessage("Veri tipi boş olamaz")
                .Must(x => new[] { "string", "int", "decimal", "bool" }.Contains(x.ToLower()))
                .WithMessage("Geçersiz veri tipi. Geçerli değerler: string, int, decimal, bool");
        }
    }
}

