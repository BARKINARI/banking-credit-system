namespace WebUI.Services;

public interface IBankingApiClient
{
    Task<ApiResult<T>> GetAsync<T>(string url, CancellationToken ct = default);
    Task<ApiResult<TResponse>> PostAsync<TRequest, TResponse>(string url, TRequest payload, CancellationToken ct = default);
    Task<ApiResult<TResponse>> PostAsync<TResponse>(string url, CancellationToken ct = default);
    Task<ApiResult<TResponse>> PutAsync<TRequest, TResponse>(string url, TRequest payload, CancellationToken ct = default);
    Task<ApiResult<TResponse>> DeleteAsync<TResponse>(string url, CancellationToken ct = default);
}
