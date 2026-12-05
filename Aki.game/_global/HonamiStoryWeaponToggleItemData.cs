using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryWeaponToggleItemData : IHonamiStoryWeaponToggleItemData
{
	public int WeaponId { get; set; }

	public HonamiStoryRoleEquipData? EquipData { get; set; }

	public EHonamiStoryWeaponUseWay UseWay { get; set; }
}
