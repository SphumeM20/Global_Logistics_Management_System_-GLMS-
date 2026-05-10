namespace GLMS.Domain.Services;

public interface IFileValidationService
{
    void ValidateSignedAgreement(string fileName, string? contentType);
}

/// <summary>
/// Ensures that only signed agreement PDF files are accepted.
/// </summary>
public class FileValidationService : IFileValidationService
{
    private static readonly string[] AllowedExtensions = [".pdf"];
    private static readonly string[] AllowedContentTypes = ["application/pdf", "application/octet-stream"];

    public void ValidateSignedAgreement(string fileName, string? contentType)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidOperationException("A signed agreement file is required.");
        }

        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            throw new InvalidOperationException("Only PDF signed agreement files are allowed.");
        }

        if (!string.IsNullOrWhiteSpace(contentType) && !AllowedContentTypes.Contains(contentType.ToLowerInvariant()))
        {
            throw new InvalidOperationException("The uploaded file content type is not allowed. Upload a PDF file.");
        }
    }
}
