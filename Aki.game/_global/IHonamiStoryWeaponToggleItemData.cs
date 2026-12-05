using CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryWeaponToggleItemData
{
	int WeaponId { get; set; }

	HonamiStoryRoleEquipData? EquipData { get; set; }

	EHonamiStoryWeaponUseWay UseWay { get; set; }
}
