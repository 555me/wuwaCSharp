namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableSectionalSkillOperationT
{
	public ESkillOperationType Type { get; set; }

	public EDisplayModeInSkillOp DisplayMode { get; set; }

	public IDisableExploreSkillT DisableExploreSkill { get; set; }

	public bool DisableSkillWheel { get; set; }

	public IDisableBattleSkillOptionsT DisableBattleSkill { get; set; }

	public bool DisableSwitchRole { get; set; }

	public ETeamDisplayModeInSkillOp TeamDisplayMode { get; set; }

	public byte NullMask { get; set; }

	public IDisableSectionalSkillOperationT()
	{
		Type = ESkillOperationType.Enable;
		DisplayMode = EDisplayModeInSkillOp.Ashen;
		DisableExploreSkill = null;
		DisableSkillWheel = false;
		DisableBattleSkill = null;
		DisableSwitchRole = false;
		TeamDisplayMode = ETeamDisplayModeInSkillOp.Normal;
		NullMask = 0;
	}
}
