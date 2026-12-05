using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;

public class RedDotKurotatoRole : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoRoleRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoRoleRedDot, (Action)EventCheck);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return null;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KurotatoActivityController.Instance.GetActivityData()?.IsRoleHasRedDot() ?? false;
	}
}
