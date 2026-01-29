using FluentValidation;
using GravityBackend.DTOs; // Assuming Product creation uses a DTO, I should probably create one.

namespace GravityBackend.Validators
{
    // Need ProductDto first. I'll define validator for ProductDto.
    public class ProductDtoValidator : AbstractValidator<ProductDto>
    {
        public ProductDtoValidator()
        {
            RuleFor(x => x.Title).NotEmpty();
            RuleFor(x => x.Price).NotEmpty().GreaterThan(0);
        }
    }
}
