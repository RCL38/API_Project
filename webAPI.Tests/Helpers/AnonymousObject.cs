namespace webAPI.Tests.Helpers;

// GET api/Products returns an anonymous object { items, totalCount }
public static class AnonymousObject
{
    public static T Read<T>(object value, string propertyName) =>
        (T)value.GetType().GetProperty(propertyName)!.GetValue(value)!;
}
