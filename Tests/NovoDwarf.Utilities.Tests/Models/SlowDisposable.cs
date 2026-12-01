namespace NovoDwarf.Utilities.Tests.Models;

internal class SlowDisposable : IDisposable
{
	private readonly TimeSpan _delay;

	public SlowDisposable(TimeSpan delay)
	{
		_delay = delay;
	}

	public void Dispose()
	{
		Thread.Sleep(_delay);
	}
}