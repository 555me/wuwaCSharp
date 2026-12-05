using Aki.Protocol;

public class AbyssChallengeRoleHonor
{
	private int Type;

	private int Value;

	public new int GetType()
	{
		return Type;
	}

	public int GetValue()
	{
		return Value;
	}

	public void Phrase(AbyssChallengeRoleHonor? data)
	{
		if (data != null)
		{
			Type = data.Type;
			Value = data.Value;
		}
	}
}
