namespace TwitterClone.Utilities.Extensions;

public static class ListExtensions
{
    public static T? LastOrNull<T>(this IReadOnlyList<T>? items) where T : class =>
        items is { Count: > 0 } ? items[^1] : null;
}
