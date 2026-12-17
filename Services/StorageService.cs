using Microsoft.JSInterop;
using System.Text.Json;

namespace SemesterSurvival.Services;

public class StorageService : IStorageService
{
    private readonly IJSInProcessRuntime _js;

    public StorageService(IJSRuntime jsRuntime)
    {
        _js = (IJSInProcessRuntime)jsRuntime;
    }

    public T? Get<T>(string key)
    {
        var json = _js.Invoke<string?>("localStorage.getItem", key);
        return json == null ? default : JsonSerializer.Deserialize<T>(json);
    }

    public void Set<T>(string key, T value)
    {
        var json = JsonSerializer.Serialize(value);
        _js.InvokeVoid("localStorage.setItem", key, json);
    }

    public void Remove(string key)
    {
        _js.InvokeVoid("localStorage.removeItem", key);
    }
}
