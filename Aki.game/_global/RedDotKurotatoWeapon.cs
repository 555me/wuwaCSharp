using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Kurotato;

public class RedDotKurotatoWeapon : RedDotBase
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
		return ERedDotName.RedDotKurotatoWeaponAndProp;
	}

	protected override bool OnCheck(int uId = 0)
	{
		return KurotatoActivityController.Instance.GetActivityData()?.IsKurotatoWeaponHasRedDot() ?? false;
	}
}
