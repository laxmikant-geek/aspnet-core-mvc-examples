using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace AspNetCoreMvcExamples.Validation;

// Server-side rule + client-side hook: the date must be today or later.
public class FutureDateAttribute : ValidationAttribute, IClientModelValidator
{
    public int MaxMonthsAhead { get; set; } = 12;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is not DateTime date) return ValidationResult.Success; // [Required] handles empties

        if (date.Date < DateTime.Today)
            return new ValidationResult(ErrorMessage ?? $"{context.DisplayName} cannot be in the past.");

        if (date.Date > DateTime.Today.AddMonths(MaxMonthsAhead))
            return new ValidationResult($"{context.DisplayName} cannot be more than {MaxMonthsAhead} months ahead.");

        return ValidationResult.Success;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-futuredate", ErrorMessage ?? "Pick today or a future date.");
        context.Attributes.TryAdd("data-val-futuredate-maxmonths", MaxMonthsAhead.ToString());
    }
}
