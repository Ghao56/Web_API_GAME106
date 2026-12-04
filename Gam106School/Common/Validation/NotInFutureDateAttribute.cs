using System.ComponentModel.DataAnnotations;

namespace Gam106School.Common.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class NotInFutureDateAttribute : ValidationAttribute
{
    // DateOnly.MinValue là giá trị mặc định khi client bỏ trống trường ngày sinh.
    public override bool IsValid(object? value) =>
        value is not DateOnly dateOfBirth
        || (dateOfBirth != default && dateOfBirth <= DateOnly.FromDateTime(DateTime.Today));
}
