namespace NovoDwarf.LeetCode.Problems.Unsolved;

public class SummaryRanges
{
	public IList<string> Solve(int[] nums)
	{
		var ranges = new List<string>();
		
		var start = 0;
		var end = 0;
		
		for (var index = 0; index < nums.Length; index++)
		{
			if (nums[index + 1] != nums[index] + 1)
			{
				
			}

			ranges.Add(start == end 
				? $"{nums[start]}"
				: $"{nums[start]}->{nums[end]}");
		}

		return ranges;
	}
}