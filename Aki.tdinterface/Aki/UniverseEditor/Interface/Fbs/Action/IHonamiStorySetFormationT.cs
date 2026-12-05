using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStorySetFormationT
{
	public int ActivityId { get; set; }

	public List<IHonamiStoryRoleSettingT> RoleSetting { get; set; }

	public List<IHonamiStoryWeaponEquipSettingT> WeaponSetting { get; set; }

	public List<IHonamiStoryPluginEquipSettingT> PluginSetting { get; set; }

	public byte NullMask { get; set; }

	public IHonamiStorySetFormationT()
	{
		ActivityId = 0;
		RoleSetting = null;
		WeaponSetting = null;
		PluginSetting = null;
		NullMask = 0;
	}
}
