using NovoDwarf.LeetCode.Problems.Models;

namespace NovoDwarf.LeetCode.Problems.Unsolved;

public static class PathSum
{
	public static bool Solve(TreeNode? root, int targetSum)
	{
		if (root == null)
			return false;

		if (targetSum == 0)
			return true;
		
		var leftDepth = Solve(root.Left, targetSum - root.Value);
		var rightDepth = Solve(root.Right, targetSum - root.Value);

		return leftDepth || rightDepth;	
	}
}