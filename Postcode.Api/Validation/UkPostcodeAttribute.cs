using System.ComponentModel.DataAnnotations;

namespace Postcode.Api.Validation;

[AttributeUsage(
    AttributeTargets.Property |
    AttributeTargets.Field |
    AttributeTargets.Parameter)]
public sealed class UkPostcodeAttribute : ValidationAttribute
{
    public UkPostcodeAttribute()
        : base("The postcode must be a valid UK postcode.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is null)
        {
            return true;
        }

        return value is string postcode && PostcodeNormalizer.IsValid(postcode);
    }
}