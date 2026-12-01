namespace NovoDwarf.LeetCode.Problems.Solved;

public class SmallestUniqueSubarray
{
	private const long Modulus = 1_000_000_007;
	private const long Radix = 100_003;

	// TODO: this is ... bullshit
	
	public long Solve(in int[] nums)
	{
		ReadOnlySpan<int> span = nums;

		var left = 1;
		var right = span.Length;

		while (left < right)
		{
			var mid = left + (right - left) / 2;

			if (HasUniqueSubarray(span, mid))
				right = mid;
			else
				left = mid + 1;
		}

		return left;
	}
	
	private bool HasUniqueSubarray(ReadOnlySpan<int> span, int length)
	{
		var power = CalculatePower(length);
		var hash = CalculateHash(span[..length]);

		var occurrences = new Dictionary<long, int> { { hash, 1 } };

		for (var i = length; i < span.Length; i++)
		{
			hash = Slide(span[i - length], hash, span[i], power);
			occurrences.TryGetValue(hash, out var count);
			occurrences[hash] = count + 1;
			
		}

		return occurrences.Any(kv => kv.Value == 1);
	}

	private long CalculateHash(ReadOnlySpan<int> span)
	{
		long hash = 0;

		foreach (var item in span)
		{
			hash = (hash * Radix + item) % Modulus;
		}

		return hash;
	}

	private long CalculatePower(int length)
	{
		long power = 1;

		for (var i = 1; i < length; i++)
		{
			power = (power * Radix) % Modulus;
		}

		return power;
	}
	
	private long Slide(int outgoing, long hash, int incoming, long power)
	{
		var p = (hash - outgoing * power) % Modulus;

		if (p < 0)
			p += Modulus;

		return (p * Radix + incoming) % Modulus;
	}
}