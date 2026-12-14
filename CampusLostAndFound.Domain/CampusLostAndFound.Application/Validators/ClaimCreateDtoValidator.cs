using CampusLostAndFound.Application.Claims;
using FluentValidation;

namespace CampusLostAndFound.Application.Validators;

public class ClaimCreateDtoValidator : AbstractValidator<ClaimCreateDto>
{
    public ClaimCreateDtoValidator()
    {
        RuleFor(x => x.ItemPostId).NotEmpty();
        RuleFor(x => x.Message).MaximumLength(2000);
    }
}
