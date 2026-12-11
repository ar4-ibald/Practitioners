namespace Practitioners.Api.Services;

public static class CacheKeys
{
    public static string ById(Guid id) => $"practitioner:{id}";
}