namespace NovoDwarf.LeetCode.Problems.Solved;

public class MaximumProductOfThreeDigits
{
	public static int Solve(int[] nums)
	{
		var aMax = int.MinValue;
		var bMax = int.MinValue;
		var cMax = int.MinValue;

		var aMin = int.MaxValue;
		var bMin = int.MaxValue;

		foreach (var num in nums)
		{
			if (num > aMax)
			{
				cMax = bMax;
				bMax = aMax;
				aMax = num;
			}
			else if (num > bMax)
			{
				cMax = bMax;
				bMax = num;
			}
			else if (num > cMax)
			{
				cMax = num;
			}

			if (num < aMin)
			{
				bMin = aMin;
				aMin = num;
			}
			else if (num < bMin)
			{
				bMin = num;
			}
		}

		return Math.Max(aMax * bMax * cMax, aMax * aMin * bMin);
	}
}