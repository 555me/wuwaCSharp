using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public interface IPinballWeaponEquipTipItemData
{
	PinballWeaponData WeaponData { get; set; }

	bool ShowButton { get; set; }

	EPinballWeaponEquipState State { get; set; }

	Action ConfirmDelegate { get; set; }
}
