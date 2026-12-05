using System;
using CSharpScript.Game.Common.Event;

public class RedDotWeaponResonanceTab : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add<int, int>(EEventName.WeaponResonanceSuccess, OnWeaponResonanceSuccess);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int>(EEventName.WeaponResonanceSuccess, OnWeaponResonanceSuccess);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return WeaponModel.Instance.RedDotWeaponResonanceCondition(uId);
	}

	private void OnWeaponResonanceSuccess(int roleId, int weaponId)
	{
		EventCheckWithUid(roleId);
	}
}
