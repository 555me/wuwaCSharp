using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena;

public class RedDotPhantomArenaActivity : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaChallengeUpdate, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnPhantomArenaMasterInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaRoleRewardUpdate, EventCheckWithUid);
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaCardRewardUpdate, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnPhantomArenaBadgeRewardUpdate, (Action)EventCheck);
		EventSystem.Instance.Add<int>(EEventName.OnPhantomArenaTaskAwardUpdate, EventCheckWithUid);
		EventSystem.Instance.Add(EEventName.OnPhantomArenaShopOpen, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaChallengeUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaMasterInfoUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaRoleRewardUpdate, EventCheckWithUid);
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaCardRewardUpdate, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaBadgeRewardUpdate, (Action)EventCheck);
		EventSystem.Instance.Remove<int>(EEventName.OnPhantomArenaTaskAwardUpdate, EventCheckWithUid);
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaShopOpen, (Action)EventCheck);
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (uId == 0)
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetPhantomArenaButtonRedDot(uId);
	}
}
