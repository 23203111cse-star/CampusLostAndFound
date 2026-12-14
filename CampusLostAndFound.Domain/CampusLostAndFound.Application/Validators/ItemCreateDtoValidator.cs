using CampusLostAndFound.Application.Items;
using FluentValidation;

namespace CampusLostAndFound.Application.Validators;

public class ItemCreateDtoValidator : AbstractValidator<ItemCreateDto>
{
    public ItemCreateDtoValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.ImageUrls).Must(urls => urls.Count <= 5)
            .WithMessage("You can add up to 5 images.");
    }
}
