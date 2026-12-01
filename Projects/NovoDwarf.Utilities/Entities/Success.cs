namespace NovoDwarf.Utilities.Entities;

public sealed record Success<T>(T Value);

public static class Success
{
	public static Success<T> Of<T>(T value)
	{
		return new Success<T>(value);
	}

	public static Success<Unit> Of()
	{
		return new Success<Unit>(default);
	}
}