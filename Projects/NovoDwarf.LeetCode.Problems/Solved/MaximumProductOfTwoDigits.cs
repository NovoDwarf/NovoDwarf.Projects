namespace NovoDwarf.LeetCode.Problems.Solved;

public static class MaximumProductOfTwoDigits
{
	public static int Solve(int n)
	{
		var aMax = 0;
		var bMax = 0;

		while (n > 0)
		{
			var digit = n % 10;

			if (digit > aMax)
			{
				bMax = aMax;
				aMax = digit;
			}
			else if (digit > bMax)
			{
				bMax = digit;
			}

			n /= 10;
		}

		return aMax * bMax;
	}
}