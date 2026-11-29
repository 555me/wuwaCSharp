using System;
using CSharpScript.Game.Common.Event;

public class RedDotSpring25Reward : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.Spring25DrawRewardDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.Spring25SkinRewardDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.Spring25InviteDone, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.Spring25ActivityParseDone, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.Spring25DrawRewardDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.Spring25SkinRewardDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.Spring25InviteDone, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.Spring25ActivityParseDone, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return Spring25Model.Instance.HasAnyRewardExternal;
	}
}
