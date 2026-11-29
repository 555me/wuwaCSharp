using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPhotographSubTargetSpecificRoleT
{
	public EPhotographSubTargetType Type { get; set; }

	public int RoleId { get; set; }

	public EOnCameraCheckType OnCameraCheckType { get; set; }

	public IConditionGroupT Condition { get; set; }

	public byte NullMask { get; set; }

	public IPhotographSubTargetSpecificRoleT()
	{
		Type = EPhotographSubTargetType.SpecificRole;
		RoleId = 0;
		OnCameraCheckType = EOnCameraCheckType.All;
		Condition = null;
		NullMask = 0;
	}
}
