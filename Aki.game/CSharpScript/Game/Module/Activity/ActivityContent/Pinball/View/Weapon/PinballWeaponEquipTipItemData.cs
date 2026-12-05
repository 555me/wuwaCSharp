using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;

public class PinballWeaponEquipTipItemData : IPinballWeaponEquipTipItemData
{
	public PinballWeaponData WeaponData { get; set; }

	public bool ShowButton { get; set; }

	public EPinballWeaponEquipState State { get; set; }

	public Action ConfirmDelegate { get; set; }
}
