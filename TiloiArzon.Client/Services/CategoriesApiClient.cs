using System.Net.Http.Json;
using TiloiArzon.Client.Models;

namespace TiloiArzon.Client.Services;

public class CategoriesApiClient(HttpClient httpClient)
{
    public async Task<bool> IsApiAvailableAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await httpClient.GetAsync("api/Categories", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<List<CategoryViewModel>> GetCategoriesAsync(CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync("api/Categories", cancellationToken);
        await EnsureSuccessAsync(response, "получения категорий", cancellationToken);
        var data = await response.Content.ReadFromJsonAsync<List<CategoryViewModel>>(cancellationToken: cancellationToken);
        return data ?? [];
    }

    public async Task<CategoryViewModel?> CreateCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        var payload = new CreateCategoryRequest { Name = name };
        var response = await httpClient.PostAsJsonAsync("api/Categories", payload, cancellationToken);
        await EnsureSuccessAsync(response, "создания категории", cancellationToken);
        return await response.Content.ReadFromJsonAsync<CategoryViewModel>(cancellationToken: cancellationToken);
    }

    public async Task UpdateCategoryAsync(int id, string name, CancellationToken cancellationToken = default)
    {
        var payload = new UpdateCategoryRequest { Name = name };
        var response = await httpClient.PutAsJsonAsync($"api/Categories/{id}", payload, cancellationToken);
        await EnsureSuccessAsync(response, "обновления категории", cancellationToken);
    }

    public async Task DeleteCategoryAsync(int id, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.DeleteAsync($"api/Categories/{id}", cancellationToken);
        await EnsureSuccessAsync(response, "удаления категории", cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, string operation, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (string.IsNullOrWhiteSpace(body))
        {
            throw new InvalidOperationException($"Ошибка {operation}: HTTP {(int)response.StatusCode}.");
        }

        throw new InvalidOperationException($"Ошибка {operation}: HTTP {(int)response.StatusCode}. {body}");
    }
}
