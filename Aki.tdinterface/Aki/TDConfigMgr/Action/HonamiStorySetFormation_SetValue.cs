using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class HonamiStorySetFormation_SetValue
{
	public int ActivityId;

	public List<IHonamiStoryRoleSetting>? RoleSetting;

	public List<IHonamiStoryWeaponEquipSetting>? WeaponSetting;

	public List<IHonamiStoryPluginEquipSetting>? PluginSetting;
}
