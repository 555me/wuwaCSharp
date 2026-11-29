using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaTaskReward : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPhantomArenaLimitReward;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaTaskAwardUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaTaskAwardUpdate, EventCheckWithUid);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomArenaModel.Instance.CheckTaskRedDot(uId);
	}
}
