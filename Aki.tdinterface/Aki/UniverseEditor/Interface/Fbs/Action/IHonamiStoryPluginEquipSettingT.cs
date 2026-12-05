using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryPluginEquipSettingT
{
	public EHonamiStoryRoleSlot RoleSlot { get; set; }

	public EHonamiStoryPluginSlot PluginSlot { get; set; }

	public int PluginId { get; set; }

	public IHonamiStoryPluginEquipSettingT()
	{
		RoleSlot = EHonamiStoryRoleSlot.None;
		PluginSlot = EHonamiStoryPluginSlot.None;
		PluginId = 0;
	}
}
