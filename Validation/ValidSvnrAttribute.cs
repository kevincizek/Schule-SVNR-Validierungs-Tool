using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SVNRValidierungsTool.Validation;

public class ValidSvnrAttribute : ValidationAttribute, IClientModelValidator
{
    private static readonly int[] Weights = { 3, 7, 9, 0, 5, 8, 4, 2, 1, 6 };

    public ValidSvnrAttribute()
        : base("Please enter a valid SVNR (10 digits, no leading 0)") { }

    public override bool IsValid(object? value)
    {
        if (value is not string svnr || svnr.Length == 0)
            return true;

        if (!Regex.IsMatch(svnr, @"^[1-9]\d{9}$"))
            return false;

        int sum = 0;
        for (int i = 0; i < 10; i++)
            sum += (svnr[i] - '0') * Weights[i];

        return sum % 11 == svnr[3] - '0';
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes["data-val"] = "true";
        context.Attributes["data-val-validsvnr"] = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
    }
}