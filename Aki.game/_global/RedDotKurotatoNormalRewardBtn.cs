using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;

public class RedDotKurotatoNormalRewardBtn : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoNormalRewardData, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoNormalRewardData, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KurotatoActivityController.Instance.GetActivityData()?.IsNormalRewardViewHasRedDot() ?? false;
	}
}
