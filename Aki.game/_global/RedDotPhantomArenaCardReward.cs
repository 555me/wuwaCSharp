using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaCardReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPhantomArenaCollect;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaCardRewardUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaCardRewardUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (uId == 0)
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetCardRewardRedDot(uId);
	}
}
