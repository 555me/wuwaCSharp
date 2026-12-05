using CSharpScript.Game.Common.Event;

public class RedDotPhantomInteractRouletteGrid : RedDotBase
{
	protected override bool OnCheck(int uId = 0)
	{
		return PhantomInteractModel.Instance.CheckAnyPhantomInteractUnlockRedDot();
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.PhantomInteractNewUnlock, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.PhantomInteractNewUnlock, EventCheckWithUid);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}
}
