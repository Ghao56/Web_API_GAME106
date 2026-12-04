using System.ComponentModel.DataAnnotations;

namespace Gam106School.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NotInFutureDateAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) =>
        value is not DateOnly dateOfBirth || dateOfBirth <= DateOnly.FromDateTime(DateTime.Today);
}
