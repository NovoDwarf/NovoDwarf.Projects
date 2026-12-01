using NovoDwarf.LeetCode.Problems.Solved;

namespace NovoDwarf.LeetCode.Tests;

[TestFixture]
public class AddStringsTests
{
	[Test]
	public void Test()
	{
		var num1 = "11";
		var num2 = "123";
		
		var result = AddStrings.Solve(num1, num2);
	}
}