namespace NovoDwarf.LeetCode.Problems.Solved;

public static class GcdOfOddsEvenSum
{
	public static int Solve(int n) => n;
	
	public static int SolveVariant(int n) 
	{ 
		var sumOdd = 0;
		var sumEven = 0;

		for (var i = 0; i < n * 2; i++)
		{
			if (i % 2 == 0)
				sumEven += i;
			else
				sumOdd += i;
		}

		return Gcd(sumOdd, sumEven);
	}

	private static int Gcd(int a, int b)
	{
		a = Math.Abs(a);
		b = Math.Abs(b);

		while (b != 0)
			(a, b) = (b, a % b);

		return a;
	}
}