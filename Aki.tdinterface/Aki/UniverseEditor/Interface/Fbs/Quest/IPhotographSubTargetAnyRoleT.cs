using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographSubTargetAnyRoleT
{
	public EPhotographSubTargetType Type { get; set; }

	public EOnCameraCheckType OnCameraCheckType { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IPhotographSubTargetAnyRoleT()
	{
		Type = EPhotographSubTargetType.SpecificRole;
		OnCameraCheckType = EOnCameraCheckType.All;
		Condition = null;
	}
}
