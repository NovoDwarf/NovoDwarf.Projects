namespace NovoDwarf.LeetCode.Problems.Solved;

public static class CountCommasInRange
{
	public static int Solve(int n) 
	{
		if (n < 1_000)
			return 0;
            
		return n - 999;
	}
}