using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;

public class RedDotKurotatoLimitRewardTabItem : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoLimitRewardData, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoLimitRewardData, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KurotatoActivityController.Instance.GetActivityData()?.IsLimitedTimeTaskTabHasAnyClaimable(uId) ?? false;
	}
}
