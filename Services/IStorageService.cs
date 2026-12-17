namespace SemesterSurvival.Services;

public interface IStorageService
{
    T? Get<T>(string key);
    void Set<T>(string key, T value);
    void Remove(string key);
}
