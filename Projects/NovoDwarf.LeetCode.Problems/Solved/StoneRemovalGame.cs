namespace NovoDwarf.LeetCode.Problems.Solved;

public static class StoneRemovalGame
{
	public static bool Solve(int n)
	{
		var removed = 10;
		
		while (true)
		{
			// Alice
			if (!CanRemove(ref removed, ref n))
				return false;
			
			// Bob
			if (!CanRemove(ref removed, ref n))
				return true;
		}
	}

	private static bool CanRemove(ref int removable, ref int n)
	{
		if (n - removable < 0)
			return false;

		n -= removable;
		removable--;

		return true;
	}
}