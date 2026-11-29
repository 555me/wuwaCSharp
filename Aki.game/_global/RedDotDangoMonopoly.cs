public class RedDotDangoMonopoly : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return null;
	}

	protected override void AddCheckEvent()
	{
	}

	protected override void RemoveCheckEvent()
	{
	}

	protected override bool OnCheck(int uId = 0)
	{
		return false;
	}
}
