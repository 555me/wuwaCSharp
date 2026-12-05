public class RedDotPhantomArenaCollect : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPhantomArenaActivity;
	}

	protected override bool IsMultiple()
	{
		return true;
	}
}
