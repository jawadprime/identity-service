namespace Common;

public abstract record Failure(string Message) : Result;
public sealed record UnexpectedFailure(string Message, MaybeException MaybeException) : Failure(Message);

public abstract record Failure<T>(string Message) : Result<T>;
public sealed record UserNotFoundFailure<T>(string Message = "User not found") : Failure<T>(Message);

public abstract record MaybeException();
public sealed record HasException(Exception ex) : MaybeException;
public sealed record NoException : MaybeException;