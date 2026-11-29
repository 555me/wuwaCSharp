using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographTargetPlayerT
{
	public EPhotographTargetType Type { get; set; }

	public int RoleId { get; set; }

	public EOnCameraCheckType OnCameraCheckType { get; set; }

	public IConditionGroupT CommonCondition { get; set; }

	public byte NullMask { get; set; }

	public IPhotographTargetPlayerT()
	{
		Type = EPhotographTargetType.Player;
		RoleId = 0;
		OnCameraCheckType = EOnCameraCheckType.All;
		CommonCondition = null;
		NullMask = 0;
	}
}
