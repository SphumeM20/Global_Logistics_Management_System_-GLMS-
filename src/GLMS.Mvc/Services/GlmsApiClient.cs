using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using GLMS.Domain.Dtos;
using GLMS.Domain.Enums;
using Microsoft.Extensions.Options;

namespace GLMS.Mvc.Services;

public class GlmsApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ApiSettings _settings;
    private string? _token;
    private DateTime _tokenExpiryUtc;
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public GlmsApiClient(HttpClient httpClient, IOptions<ApiSettings> settings)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _httpClient.BaseAddress = new Uri(_settings.BaseUrl.TrimEnd('/') + "/");
    }

    private async Task EnsureAuthenticatedAsync()
    {
        if (!string.IsNullOrWhiteSpace(_token) && _tokenExpiryUtc > DateTime.UtcNow.AddMinutes(2))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
            return;
        }

        var payload = JsonSerializer.Serialize(new { username = _settings.Username, password = _settings.Password });
        using var response = await _httpClient.PostAsync("api/auth/login", new StringContent(payload, Encoding.UTF8, "application/json"));
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var login = JsonSerializer.Deserialize<LoginResponse>(json, _jsonOptions)!;
        _token = login.Token;
        _tokenExpiryUtc = login.ExpiresAtUtc;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _token);
    }

    public async Task<List<ClientDto>> GetClientsAsync()
    {
        await EnsureAuthenticatedAsync();
        return await _httpClient.GetFromJsonAsync<List<ClientDto>>("api/clients", _jsonOptions) ?? [];
    }

    public async Task CreateClientAsync(CreateClientRequest request)
    {
        await EnsureAuthenticatedAsync();
        using var response = await _httpClient.PostAsJsonAsync("api/clients", request, _jsonOptions);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ContractDto>> GetContractsAsync(ContractStatus? status, DateTime? startDate, DateTime? endDate)
    {
        await EnsureAuthenticatedAsync();
        var query = new List<string>();
        if (status.HasValue) query.Add($"status={status.Value}");
        if (startDate.HasValue) query.Add($"startDate={startDate.Value:yyyy-MM-dd}");
        if (endDate.HasValue) query.Add($"endDate={endDate.Value:yyyy-MM-dd}");
        var url = "api/contracts" + (query.Count > 0 ? "?" + string.Join("&", query) : string.Empty);
        return await _httpClient.GetFromJsonAsync<List<ContractDto>>(url, _jsonOptions) ?? [];
    }

    public async Task<ContractDto?> GetContractAsync(int id)
    {
        await EnsureAuthenticatedAsync();
        return await _httpClient.GetFromJsonAsync<ContractDto>($"api/contracts/{id}", _jsonOptions);
    }

    public async Task CreateContractAsync(CreateContractViewModel request)
    {
        await EnsureAuthenticatedAsync();
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(request.ClientId.ToString()), nameof(request.ClientId));
        form.Add(new StringContent(request.StartDate.ToString("yyyy-MM-dd")), nameof(request.StartDate));
        form.Add(new StringContent(request.EndDate.ToString("yyyy-MM-dd")), nameof(request.EndDate));
        form.Add(new StringContent(request.Status.ToString()), nameof(request.Status));
        form.Add(new StringContent(request.ServiceLevel ?? string.Empty), nameof(request.ServiceLevel));

        if (request.SignedAgreement is { Length: > 0 })
        {
            var fileContent = new StreamContent(request.SignedAgreement.OpenReadStream());
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(request.SignedAgreement.ContentType);
            form.Add(fileContent, nameof(request.SignedAgreement), request.SignedAgreement.FileName);
        }

        using var response = await _httpClient.PostAsync("api/contracts", form);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateContractStatusAsync(int id, ContractStatus status)
    {
        await EnsureAuthenticatedAsync();
        var request = JsonContent.Create(new { status });
        using var response = await _httpClient.PatchAsync($"api/contracts/{id}/status", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task<List<ServiceRequestDto>> GetServiceRequestsAsync(int? contractId)
    {
        await EnsureAuthenticatedAsync();
        var url = contractId.HasValue ? $"api/servicerequests?contractId={contractId.Value}" : "api/servicerequests";
        return await _httpClient.GetFromJsonAsync<List<ServiceRequestDto>>(url, _jsonOptions) ?? [];
    }

    public async Task CreateServiceRequestAsync(CreateServiceRequestRequest request)
    {
        await EnsureAuthenticatedAsync();
        using var response = await _httpClient.PostAsJsonAsync("api/servicerequests", request, _jsonOptions);
        response.EnsureSuccessStatusCode();
    }

    public async Task<CurrencyRateDto> GetUsdToZarRateAsync()
    {
        await EnsureAuthenticatedAsync();
        return await _httpClient.GetFromJsonAsync<CurrencyRateDto>("api/currency/usd-zar", _jsonOptions)
            ?? new CurrencyRateDto("USD", "ZAR", 18.50m);
    }


    public async Task<(byte[] Bytes, string ContentType, string FileName)> DownloadAgreementAsync(int contractId)
    {
        await EnsureAuthenticatedAsync();
        using var response = await _httpClient.GetAsync($"api/contracts/{contractId}/agreement");
        response.EnsureSuccessStatusCode();
        var bytes = await response.Content.ReadAsByteArrayAsync();
        var fileName = response.Content.Headers.ContentDisposition?.FileNameStar
            ?? response.Content.Headers.ContentDisposition?.FileName?.Trim('\"')
            ?? $"contract-{contractId}-agreement.pdf";
        var contentType = response.Content.Headers.ContentType?.MediaType ?? "application/pdf";
        return (bytes, contentType, fileName);
    }

    private record LoginResponse(string Token, DateTime ExpiresAtUtc);
}

public class CreateContractViewModel
{
    public int ClientId { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);
    public ContractStatus Status { get; set; } = ContractStatus.Draft;
    public string? ServiceLevel { get; set; }
    public IFormFile? SignedAgreement { get; set; }
}
