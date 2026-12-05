namespace CSharpScript.Game.Module.HonamiStory;

public interface IHonamiStoryWeaponSuitData
{
	int SuitId { get; set; }

	HonamiStoryRoleEquipData? EquipData { get; set; }
}
