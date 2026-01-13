using System.Text.Json;

namespace BtgOrders.Tests.Helpers;

public static class JsonAssertHelper
{
    public static JsonElement ToJson(object? value)
    {
        var json = JsonSerializer.Serialize(value);
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone();
    }
}
