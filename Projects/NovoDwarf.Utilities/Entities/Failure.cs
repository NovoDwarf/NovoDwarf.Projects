namespace NovoDwarf.Utilities.Entities;

public sealed record Failure<TError>(TError Code, string? Message) where TError : struct;

public static class Failure
{
	public static Failure<TError> Of<TError>(TError code, string? message = "") where TError : struct
	{
		return new Failure<TError>(code, message);
	}
}
