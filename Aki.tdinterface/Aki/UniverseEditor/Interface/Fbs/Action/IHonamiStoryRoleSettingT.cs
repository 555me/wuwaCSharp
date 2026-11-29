using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryRoleSettingT
{
	public EHonamiStoryRoleSlot RoleSlot { get; set; }

	public int RoleId { get; set; }

	public IHonamiStoryRoleSettingT()
	{
		RoleSlot = EHonamiStoryRoleSlot.None;
		RoleId = 0;
	}
}
