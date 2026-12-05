namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableSkillOperationT
{
	public ESkillOperationType Type { get; set; }

	public EDisplayModeInSkillOp DisplayMode { get; set; }

	public bool DisableSkillWheel { get; set; }

	public byte NullMask { get; set; }

	public IDisableSkillOperationT()
	{
		Type = ESkillOperationType.Enable;
		DisplayMode = EDisplayModeInSkillOp.Ashen;
		DisableSkillWheel = false;
		NullMask = 0;
	}
}
