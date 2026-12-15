using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace SVNRValidierungsTool.Validation;

public class SvnrMatchesBirthdayAttribute : ValidationAttribute, IClientModelValidator
{
    public string BirthdayProperty { get; }

    public SvnrMatchesBirthdayAttribute(string birthdayProperty)
        : base("The SVNR doesn't match the date of birth")
        {
            BirthdayProperty = birthdayProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        {
            if (value is not string svnr || !Regex.IsMatch(svnr, @"^[1-9]\d{9}$"))
                return ValidationResult.Success;

            var birthday = context.ObjectType.GetProperty(BirthdayProperty)?
                .GetValue(context.ObjectInstance) as DateOnly?;

            if (birthday is null)
                return ValidationResult.Success;

            int day = int.Parse(svnr.Substring(4, 2));
            int month = int.Parse(svnr.Substring(6, 2));
            int year = int.Parse(svnr.Substring(8, 2));

            bool dayOk = day == birthday.Value.Day;
            bool yearOk = year == birthday.Value.Year % 100;
            bool monthOk = month == birthday.Value.Month || month is >= 13 and <= 15;

            return dayOk && monthOk && yearOk ? ValidationResult.Success : new ValidationResult(FormatErrorMessage(context.DisplayName), new[] { context.MemberName! });
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            context.Attributes["data-val"] = "true";
            context.Attributes["data-val-svnrbirthday"] = FormatErrorMessage(context.ModelMetadata.GetDisplayName());
            context.Attributes["data-val-svnrbirthday-other"] = BirthdayProperty;
        }
}