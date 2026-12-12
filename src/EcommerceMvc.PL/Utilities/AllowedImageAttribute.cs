using System.ComponentModel.DataAnnotations;

namespace EcommerceMvc.PL.Utilities;

/// <summary>Accepts only small .jpg / .jpeg / .png / .webp files (checked by name and by size).</summary>
[AttributeUsage(AttributeTargets.Property)]
public class AllowedImageAttribute(int maxSizeKb) : ValidationAttribute
{
    public static readonly string[] Extensions = [".jpg", ".jpeg", ".png", ".webp"];

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not IFormFile file) return ValidationResult.Success; // the picture is optional

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!Extensions.Contains(extension))
            return new ValidationResult($"Only {string.Join(", ", Extensions)} files are allowed.");

        if (file.Length > maxSizeKb * 1024L)
            return new ValidationResult($"The picture must be smaller than {maxSizeKb / 1024.0:0.#} MB.");

        return ValidationResult.Success;
    }
}
