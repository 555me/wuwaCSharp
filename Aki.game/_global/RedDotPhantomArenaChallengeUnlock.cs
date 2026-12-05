using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaChallengeUnlock : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaChallengeUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaChallengeUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return PhantomArenaModel.Instance.GetChallengeUnlockRedDotById(uId);
	}
}
