namespace NovoDwarf.LeetCode.Problems.Solved;

public static class ValidPalindrom
{
	public static bool Solve(string s)
	{
		var left = 0;
		var right = s.Length - 1;

		while (left < right)
		{
			var a = s[left];
			var b = s[right];

			if (!char.IsLetterOrDigit(a))
			{
				left++;
				continue;
			}

			if (!char.IsLetterOrDigit(b))
			{
				right--;
				continue;
			}

			if (char.ToUpperInvariant(a) != char.ToUpperInvariant(b))
				return false;

			left++;
			right--;
		}

		return true;
	}
}