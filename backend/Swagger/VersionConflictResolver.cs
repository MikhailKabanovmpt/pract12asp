using Microsoft.AspNetCore.Mvc.ApiExplorer;

namespace OnlineStoreApi.Swagger;


public static class VersionConflictResolver
{
    public static ApiDescription Resolve(IEnumerable<ApiDescription> descriptions)
    {
        var list = descriptions.ToList();

        var onlyVersionDifference =
            list.All(d => !string.IsNullOrEmpty(d.GroupName)) &&
            list.Select(d => d.GroupName).Distinct(StringComparer.Ordinal).Count() == list.Count;

        if (!onlyVersionDifference)
        {
            var details = string.Join("; ", list.Select(d =>
                $"{d.HttpMethod} /{d.RelativePath} [{d.GroupName ?? "без версии"}] → {d.ActionDescriptor.DisplayName}"));
            throw new InvalidOperationException(
                "Конфликт маршрутов в Swagger не связан с версионированием API: " + details);
        }

        
        return list.OrderBy(d => d.GroupName, StringComparer.Ordinal).First();
    }
}
