using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Kurotato.Data;

public class RedDotKurotatoLimitRewardBtn : RedDotBase
{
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
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.IsLimitTimeRewardViewHasRedDot())
		{
			return activityData.IsScoreRewardHasRedDot();
		}
		return true;
	}
}
