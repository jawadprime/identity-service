namespace Common;

public sealed record Success(string Message) : Result;
public sealed record SuccessResult<T>(string Message) : Result<T>;