namespace NovoDwarf.LeetCode.Problems.Unsolved;

public class DayOfTheWeek
{
	private readonly int[] _days = [1, 2, 3, 4, 5, 6, 7];
	
	public string Solve(int day, int month, int year)
	{
		ArgumentOutOfRangeException.ThrowIfGreaterThan(day, 31);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(day);
		
		ArgumentOutOfRangeException.ThrowIfGreaterThan(month, 12);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(month);
		
		ArgumentOutOfRangeException.ThrowIfGreaterThan(year, 9999);
		ArgumentOutOfRangeException.ThrowIfNegativeOrZero(year);

		// 01.01.1971 -> FRIDAY
		var knownYear = 1971;
		var elapsedDays = 0;

		return "";
	}
}