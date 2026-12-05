using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryUnlockSlotT
{
	public ECondition Type { get; set; }

	public int ActivityId { get; set; }

	public EHonamiStoryRoleSlot RoleSlot { get; set; }

	public EHonamiStoryPluginSlot PluginSlot { get; set; }

	public bool IsUnlocked { get; set; }

	public ICheckHonamiStoryUnlockSlotT()
	{
		Type = ECondition.CompareVar;
		ActivityId = 0;
		RoleSlot = EHonamiStoryRoleSlot.None;
		PluginSlot = EHonamiStoryPluginSlot.None;
		IsUnlocked = false;
	}
}
