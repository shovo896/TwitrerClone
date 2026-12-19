namespace TwitterClone.Application.Generics;

public sealed record ApiResponse<T>(bool Success, string Message, T? Data) where T : class;
