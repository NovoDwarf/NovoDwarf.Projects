namespace NovoDwarf.Utilities.Entities;

#if NET11_0

public union Result<T, TError>(Success<T>, Failure<TError>) where TError : struct
{
    /// <summary>Whether the result contains a successful value.</summary>
    public bool IsSuccess => this is Success<T>;

    /// <summary>Whether the result contains a failure.</summary>
    public bool IsFailure => this is Failure<TError>;

    /// <summary>Returns the successful value when present.</summary>
    public bool TryGetValue([System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T value)
    {
        if (this is Success<T> success)
        {
            value = success.Value;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>Returns the failure, including its code and message, when present.</summary>
    public bool TryGetFailure([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out Failure<TError>? failure)
    {
        if (this is Failure<TError> result)
        {
            failure = result;
            return true;
        }

        failure = null;
        return false;
    }
}

#endif

