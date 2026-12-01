namespace NovoDwarf.LeetCode.Problems.Solved;

public static class RemoveDuplicates
{
	public static int Solve(int[] nums)
	{
		if (nums.Length == 0)
			return 0;

		var write = 1;

		for (var read = 1; read < nums.Length; read++)
		{
			if (nums[read] != nums[write - 1])
				nums[write++] = nums[read];
		}

		return write;
	}
}