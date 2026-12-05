namespace CSharpScript.Launcher.SoPatch;

public class CheckConditions
{
	private int Expect;

	private int Value;

	public void ExpectChange(int num)
	{
		int num2 = 1 << num;
		if ((Expect & num2) <= 0)
		{
			Expect += 1 << num;
		}
	}

	public void ValueChange(int num)
	{
		int num2 = 1 << num;
		if ((Value & num2) <= 0)
		{
			Value += 1 << num;
		}
	}

	public bool Meet()
	{
		return Expect == Value;
	}
}
