using System;
using CSharpScript.Game.Common.Event;

public class RedDotRoleWeaponBreakUp : RedDotBase
{
	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.WeaponLevelUp, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.WeaponBreakUp, (Action)EventCheck);
		EventSystem.Instance.Add<int, int>(EEventName.WeaponResonanceSuccess, OnWeaponResonanceSuccess);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.WeaponLevelUp, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.WeaponBreakUp, (Action)EventCheck);
		EventSystem.Instance.Remove<int, int>(EEventName.WeaponResonanceSuccess, OnWeaponResonanceSuccess);
	}

	protected override bool OnCheck(int uId = 0)
	{
		if (WeaponModel.Instance.RedDotWeaponBreachCondition(uId))
		{
			return true;
		}
		if (WeaponModel.Instance.RedDotWeaponResonanceConditionByRole(uId))
		{
			return true;
		}
		return WeaponSkinModel.Instance.RedDotWeaponSkinCondition(uId);
	}

	private void OnWeaponResonanceSuccess(int roleId, int weaponId)
	{
		EventCheckWithUid(roleId);
	}
}
