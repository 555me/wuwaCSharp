using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryWeaponEquipSettingT
{
	public EHonamiStoryRoleSlot RoleSlot { get; set; }

	public int WeaponId { get; set; }

	public IHonamiStoryWeaponEquipSettingT()
	{
		RoleSlot = EHonamiStoryRoleSlot.None;
		WeaponId = 0;
	}
}
