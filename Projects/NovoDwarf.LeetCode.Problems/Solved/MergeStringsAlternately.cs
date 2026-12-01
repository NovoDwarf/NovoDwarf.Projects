using System.Text;

namespace NovoDwarf.LeetCode.Problems.Solved;

public static class MergeStringsAlternately
{
	public static string Solve(string word1, string word2)
	{
		var bb = new StringBuilder();
		var mL = Math.Max(word1.Length, word2.Length);

		for (var i = 0; i < mL; i++) 
		{
			char? a = i < word1.Length ? word1[i] : null;
			char? b = i < word2.Length ? word2[i] : null;

			if (a != null)
				bb.Append(a);
            
			if (b != null)
				bb.Append(b);
		}

		return bb.ToString();
	}
}