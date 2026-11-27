using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WebUI.Services;

public sealed class BankingApiClient : IBankingApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public BankingApiClient(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<ApiResult<T>> GetAsync<T>(string url, CancellationToken ct = default) =>
        SendAsync<T>(HttpMethod.Get, url, content: null, ct);

    public Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(
        string url,
        TRequest payload,
        CancellationToken ct = default
    ) => SendAsync<TResponse>(HttpMethod.Post, url, JsonContent.Create(payload, options: JsonOptions), ct);

    public Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, CancellationToken ct = default) =>
        SendAsync<TResponse>(HttpMethod.Post, url, content: null, ct);

    public Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(
        string url,
        TRequest payload,
        CancellationToken ct = default
    ) => SendAsync<TResponse>(HttpMethod.Put, url, JsonContent.Create(payload, options: JsonOptions), ct);

    public Task<ApiResult<TResponse>> DeleteAsync<TResponse>(string url, CancellationToken ct = default) =>
        SendAsync<TResponse>(HttpMethod.Delete, url, content: null, ct);

    private async Task<ApiResult<T>> SendAsync<T>(
        HttpMethod method,
        string url,
        HttpContent? content,
        CancellationToken ct
    )
    {
        using HttpRequestMessage request = new(method, url.TrimStart('/'));
        if (content is not null)
            request.Content = content;

        request.Headers.AcceptLanguage.Add(new StringWithQualityHeaderValue("tr"));

        string? token = _httpContextAccessor.HttpContext?.User.FindFirst("access_token")?.Value;
        if (!string.IsNullOrWhiteSpace(token))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        try
        {
            using HttpResponseMessage response = await _httpClient.SendAsync(request, ct);
            string body = await response.Content.ReadAsStringAsync(ct);

            if (response.IsSuccessStatusCode)
            {
                if (string.IsNullOrWhiteSpace(body))
                    return ApiResult<T>.Success(default, response.StatusCode);

                T? data = JsonSerializer.Deserialize<T>(body, JsonOptions);
                return ApiResult<T>.Success(data, response.StatusCode);
            }

            bool isUnauthorized = response.StatusCode == HttpStatusCode.Unauthorized;
            string errorMessage = ExtractProblemDetailsMessage(body, response.StatusCode);
            return ApiResult<T>.Failure(errorMessage, response.StatusCode, isUnauthorized);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Failure(
                "BankingCreditSystem API sunucusuna baglanilamadi. WebAPI servisinin calistigindan emin olun.",
                HttpStatusCode.ServiceUnavailable
            );
        }
        catch (TaskCanceledException)
        {
            return ApiResult<T>.Failure("API istegi zaman asimina ugradi.", HttpStatusCode.RequestTimeout);
        }
    }

    private static string ExtractProblemDetailsMessage(string body, HttpStatusCode statusCode)
    {
        if (string.IsNullOrWhiteSpace(body))
            return DefaultErrorMessage(statusCode);

        try
        {
            using JsonDocument doc = JsonDocument.Parse(body);
            JsonElement root = doc.RootElement;

            List<string> errors = [];
            if (root.TryGetProperty("Errors", out JsonElement errorsProp) || root.TryGetProperty("errors", out errorsProp))
            {
                if (errorsProp.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement item in errorsProp.EnumerateArray())
                    {
                        string propName =
                            (item.TryGetProperty("Property", out JsonElement p) || item.TryGetProperty("property", out p))
                                ? p.GetString() ?? string.Empty
                                : string.Empty;

                        if (
                            item.TryGetProperty("Errors", out JsonElement arr)
                            || item.TryGetProperty("errors", out arr)
                        )
                        {
                            if (arr.ValueKind == JsonValueKind.Array)
                            {
                                foreach (JsonElement msg in arr.EnumerateArray())
                                {
                                    string? text = msg.GetString();
                                    if (!string.IsNullOrWhiteSpace(text))
                                        errors.Add(string.IsNullOrWhiteSpace(propName) ? text : $"{propName}: {text}");
                                }
                            }
                        }
                    }
                }
                else if (errorsProp.ValueKind == JsonValueKind.Object)
                {
                    foreach (JsonProperty prop in errorsProp.EnumerateObject())
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (JsonElement msg in prop.Value.EnumerateArray())
                            {
                                string? text = msg.GetString();
                                if (!string.IsNullOrWhiteSpace(text))
                                    errors.Add($"{prop.Name}: {text}");
                            }
                        }
                    }
                }
            }

            if (errors.Count > 0)
                return string.Join(" | ", errors);

            if (
                (root.TryGetProperty("detail", out JsonElement detailProp) || root.TryGetProperty("Detail", out detailProp))
                && detailProp.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(detailProp.GetString())
            )
            {
                return detailProp.GetString()!;
            }

            if (
                (root.TryGetProperty("title", out JsonElement titleProp) || root.TryGetProperty("Title", out titleProp))
                && titleProp.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(titleProp.GetString())
            )
            {
                return titleProp.GetString()!;
            }
        }
        catch (JsonException)
        {
            if (body.Length <= 300)
                return body.Trim();
        }

        return DefaultErrorMessage(statusCode);
    }

    private static string DefaultErrorMessage(HttpStatusCode statusCode) =>
        statusCode switch
        {
            HttpStatusCode.Unauthorized => "Oturum süreniz doldu veya giriş yapmanız gerekiyor.",
            HttpStatusCode.Forbidden => "Bu işlem için yetkiniz bulunmamaktadır.",
            HttpStatusCode.NotFound => "İstenen kayıt bulunamadı.",
            HttpStatusCode.BadRequest => "Gönderilen bilgiler geçersiz.",
            _ => $"Sunucu hatası oluştu ({(int)statusCode})."
        };
}
