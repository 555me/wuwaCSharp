using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public interface IPinballItemSyncWeaponGridViewData
{
	PinballWeaponData WeaponData { get; set; }

	bool IsSelected { get; set; }

	bool CanEquip { get; set; }

	bool IsCurRoleEquip { get; set; }

	int QualityId { get; set; }

	Action<IPinballItemToggleCallback> OnStateChangeDelegate { get; set; }

	int RoleId { get; set; }
}
