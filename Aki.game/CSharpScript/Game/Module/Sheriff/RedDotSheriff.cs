using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Sheriff;

public class RedDotSheriff : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionMap;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override bool IsAllEventParamAsUId()
	{
		return false;
	}

	protected override bool OnCheck(int uId = 0)
	{
		List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(106);
		return ((activitiesByType.Count > 0) ? (activitiesByType[0] as SheriffActivityData) : null)?.GetTerminalRedPointShowState() ?? false;
	}
}
