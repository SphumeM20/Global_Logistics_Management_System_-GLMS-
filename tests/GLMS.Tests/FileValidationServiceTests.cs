using GLMS.Domain.Services;
using Xunit;

namespace GLMS.Tests;

public class FileValidationServiceTests
{
    [Fact]
    public void ValidateSignedAgreement_WithPdf_DoesNotThrow()
    {
        var validator = new FileValidationService();
        validator.ValidateSignedAgreement("agreement.pdf", "application/pdf");
    }

    [Fact]
    public void ValidateSignedAgreement_WithExe_ThrowsError()
    {
        var validator = new FileValidationService();
        var error = Assert.Throws<InvalidOperationException>(() => validator.ValidateSignedAgreement("malware.exe", "application/octet-stream"));
        Assert.Contains("Only PDF", error.Message);
    }
}
