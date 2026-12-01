namespace NovoDwarf.LeetCode.Problems.Solved;

public static class MaximumNumbersOfItemsFromSaleOne
{
	public static int MaximumSaleItems(int[][] items, int budget)
	{
		var n = items.Length;
		var minPrice = int.MaxValue;
		var gain = new int[n];

		for (var i = 0; i < n; i++)
		{
			minPrice = Math.Min(minPrice, items[i][1]);

			for (var j = 0; j < n; j++)
			{
				if (items[j][0] % items[i][0] == 0)
					gain[i]++;
			}
		}

		var dp = new int[budget + 1];

		for (var b = 0; b <= budget; b++)
			dp[b] = b / minPrice;

		for (var i = 0; i < n; i++)
		{
			var price = items[i][1];

			for (var b = budget; b >= price; b--) 
				dp[b] = Math.Max(dp[b], dp[b - price] + gain[i]);
		}

		return dp[budget];
	}

}