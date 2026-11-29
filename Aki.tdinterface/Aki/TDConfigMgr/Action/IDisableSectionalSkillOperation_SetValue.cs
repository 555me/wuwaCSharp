namespace Aki.TDConfigMgr.Action;

public class IDisableSectionalSkillOperation_SetValue
{
	public ESkillOperationType Type;

	public EDisplayModeInSkillOp? DisplayMode;

	public IDisableExploreSkill? DisableExploreSkill;

	public bool? DisableSkillWheel;

	public IDisableBattleSkillOptions? DisableBattleSkill;

	public bool? DisableSwitchRole;

	public ETeamDisplayModeInSkillOp? TeamDisplayMode;
}
