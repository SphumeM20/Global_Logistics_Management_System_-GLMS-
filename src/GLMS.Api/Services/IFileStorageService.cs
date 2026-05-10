namespace GLMS.Api.Services;

public interface IFileStorageService
{
    Task<(string FileName, string FullPath)> SaveContractAgreementAsync(IFormFile file, CancellationToken cancellationToken = default);
}
