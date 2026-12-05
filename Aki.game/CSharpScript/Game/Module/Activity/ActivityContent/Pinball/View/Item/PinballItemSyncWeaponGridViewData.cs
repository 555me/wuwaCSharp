using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public class PinballItemSyncWeaponGridViewData : IPinballItemSyncWeaponGridViewData
{
	public PinballWeaponData WeaponData { get; set; }

	public bool IsSelected { get; set; }

	public bool CanEquip { get; set; }

	public bool IsCurRoleEquip { get; set; }

	public int QualityId { get; set; }

	public Action<IPinballItemToggleCallback> OnStateChangeDelegate { get; set; }

	public int RoleId { get; set; }
}
