using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SVNRValidierungsTool.Validation;

public class ValidBirthdayAttribute : ValidationAttribute, IClientModelValidator
{
    public int MaxAge { get; set; } = 120;

    public ValidBirthdayAttribute() : base("Please enter a valid date of birth") { }

    public override bool IsValid(object? value)
    {
        if (value is not DateOnly date) return true;

        var today = DateOnly.FromDateTime(DateTime.Today);
        return date <= today && date >= today.AddYears(-MaxAge);
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        var today = DateTime.Today;
        context.Attributes["data-val"] = "true";
        context.Attributes["data-val-validbirthday"] = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
        context.Attributes["data-val-validbirthday-min"] = today.AddYears(-MaxAge).ToString("yyyy-MM-dd");
        context.Attributes["data-val-validbirthday-max"] = today.ToString("yyyy-MM-dd");
    }
}