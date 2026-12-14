using CampusLostAndFound.Application.Claims;
using FluentValidation;

namespace CampusLostAndFound.Application.Validators;

public class ClaimReviewDtoValidator : AbstractValidator<ClaimReviewDto>
{
    public ClaimReviewDtoValidator()
    {
        RuleFor(x => x.ClaimRequestId).NotEmpty();
        RuleFor(x => x.Note).MaximumLength(2000);
    }
}
