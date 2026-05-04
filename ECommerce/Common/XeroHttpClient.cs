using ECommerce.Constants;
using ECommerce.Repository.Interfaces;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

public class XeroHttpClient
{
    private readonly HttpClient _http;
    private readonly ILogger<XeroHttpClient> _logger;
    private readonly IunitOfWork _unit;

    public XeroHttpClient(HttpClient http, ILogger<XeroHttpClient> logger, IunitOfWork unit)
    {
        _http = http;
        _logger = logger;
        _unit = unit;
    }

    
    public async Task<string> GetContactsAsync(string endpoint)
    {
        await SetBearerHeadersAsync();
        var response = await _http.GetAsync($"{XeroConstants.AccountingBaseUrl}/{endpoint}");
        return await HandleXeroResponseAsync(response);
    }

    // ✅ Single entry point for all Xero POST calls
    public async Task<string> PostCreateContactandInvoiceAsync(string endpoint, object payload)
    {
        await SetBearerHeadersAsync();
        var json = JsonConvert.SerializeObject(payload);
        var response = await _http.PostAsync(
            $"{XeroConstants.AccountingBaseUrl}/{endpoint}",
            new StringContent(json, Encoding.UTF8, XeroConstants.JsonContentType));
        return await HandleXeroResponseAsync(response);
    }

    // ✅ For token exchange (uses Basic auth, different base URL)
    public async Task<string> PostFormAccessTokenAsync(string url, Dictionary<string, string> formData)
    {
        var response = await _http.PostAsync(url, new FormUrlEncodedContent(formData));
        return await HandleXeroResponseAsync(response);
    }

    // ✅ Auth is handled internally — XeroService never touches headers
    private async Task SetBearerHeadersAsync()
    {
        var connection = await _unit.XeroIntegrations.GetActiveAsync()
            ?? throw new Exception("Xero connection not found");

        if (connection.AccessTokenExpiry <= DateTime.UtcNow)
            throw new Exception("Xero token expired — refresh first");

        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(XeroConstants.BearerScheme, connection.AccessToken);
        _http.DefaultRequestHeaders.Add(XeroConstants.TenantHeaderKey, connection.TenantId);
    }

    public void SetBasicAuthHeader(string clientId, string clientSecret)
    {
        var basicToken = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));
        _http.DefaultRequestHeaders.Clear();
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue(XeroConstants.BasicScheme, basicToken);
    }

    private async Task<string> HandleXeroResponseAsync(HttpResponseMessage response)
    {
        var result = await response.Content.ReadAsStringAsync();
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Xero API failed [{StatusCode}]: {Body}", response.StatusCode, result);
            throw new Exception($"Xero API failed: {result}");
        }
        return result;
    }
}
