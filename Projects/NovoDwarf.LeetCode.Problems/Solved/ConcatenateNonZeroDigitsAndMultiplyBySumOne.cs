namespace NovoDwarf.LeetCode.Problems.Solved;

public static class ConcatenateNonZeroDigitsAndMultiplyBySumOne
{
	public static long Solve(int n) 
	{
        
		var sum = 0;
		var result = 0L;
		var multiplier = 1L;

		while (n > 0) 
		{
			var mod = n % 10;
			n /= 10;

			if (mod == 0)
				continue;

			sum += mod;
			result += mod * multiplier;
			multiplier *= 10;
		}

		return result * sum;
	}
}