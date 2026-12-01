namespace NovoDwarf.LeetCode.Problems.Unsolved;

public static class DetectCapital
{
	public static bool Solve(string word)
	{
		for (var index = 0; index < word.Length; index++)
		{
			var t = word[index];
			
			var isLower = (t & 32) != 0;

			if (isLower)
				return false;
		}

		return true;
	}
}