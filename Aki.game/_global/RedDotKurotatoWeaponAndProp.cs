using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Kurotato.Data;

public class RedDotKurotatoWeaponAndProp : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnRefreshKurotatoWeaponAndPropRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshKurotatoWeaponAndPropRedDot, (Action)EventCheck);
	}

	protected override ERedDotName? OnGetParentName()
	{
		return null;
	}

	protected override bool OnCheck(int uId = 0)
	{
		KurotatoActivityData activityData = KurotatoActivityController.Instance.GetActivityData();
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.IsKurotatoItemHasRedDot())
		{
			return activityData.IsKurotatoWeaponHasRedDot();
		}
		return true;
	}
}
