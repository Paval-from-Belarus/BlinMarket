using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace BlinMarket.Models;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class DateNotPastAttribute : ValidationAttribute, IClientModelValidator
{
    public DateNotPastAttribute()
    {
        ErrorMessage = "The date must be today or in the future.";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null)
            return ValidationResult.Success; // [Required] should handle null/empty

        if (value is DateTime dt)
        {
            var today = DateTime.Today;
            if (dt.Date < today)
            {
                return new ValidationResult(ErrorMessage);
            }
            return ValidationResult.Success;
        }

        return new ValidationResult("Invalid date value.");
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-datenotpast", ErrorMessage ?? "The date must be today or in the future.");
    }

    private static void MergeAttribute(IDictionary<string, string> attributes, string key, string value)
    {
        if (attributes.ContainsKey(key)) return;
        attributes.Add(key, value);
    }
}
