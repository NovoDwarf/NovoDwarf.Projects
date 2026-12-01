namespace NovoDwarf.LeetCode.Problems.Unsolved;

public class FindTheIndexOfTheFirstOccurrenceInAString
{
	public int Solve(string haystack, string needle)
	{
		var nl = needle.Length;
		var hl = haystack.Length;

		var i = 0;
		var j = 0;
		
		var first = -1;
		var fb = false;
		
		while (true)
		{
			char? h = i < hl ? haystack[i] : null;
			char? n = j < nl ? needle[j] : null;

			if (h == null)
				return -1;

			if (h == n)
			{
				if (fb == false)
				{
					
				}
				
				j++;
			}

			i++;
		}
	}
}