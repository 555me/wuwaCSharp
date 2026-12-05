namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoboSoldierSpecialTriggerHookSkillT
{
	public EExecClientBattleActionType Type { get; set; }

	public int HookEntityId { get; set; }

	public IRoboSoldierSpecialTriggerHookSkillT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		HookEntityId = 0;
	}
}
