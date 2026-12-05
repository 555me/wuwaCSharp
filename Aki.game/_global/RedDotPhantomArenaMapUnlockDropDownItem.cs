using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaMapUnlockDropDownItem : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.RedDotPhantomArenaMapUnlock;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaMapUnlockUpdate, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaMapUnlockUpdate, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomArenaModel.Instance.GetMapUnlockRedDotById(uId);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override int GetParentCheckUid(int uId)
	{
		return PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityData()?.Id ?? 0;
	}
}
