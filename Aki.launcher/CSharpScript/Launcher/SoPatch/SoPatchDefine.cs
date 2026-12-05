namespace CSharpScript.Launcher.SoPatch;

public static class SoPatchDefine
{
	public static void CheckCondition(string expect, string value, CheckConditions condition, int num)
	{
		condition.ExpectChange(num);
		if (string.IsNullOrEmpty(expect) || expect == value)
		{
			condition.ValueChange(num);
		}
	}
}
