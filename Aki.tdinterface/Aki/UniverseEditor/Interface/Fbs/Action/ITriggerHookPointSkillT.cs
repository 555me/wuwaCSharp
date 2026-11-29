namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerHookPointSkillT
{
	public EExecClientBattleActionType Type { get; set; }

	public int AssistCharacterId { get; set; }

	public int HookEntityId { get; set; }

	public EHookTriggerType SpecTriggerType { get; set; }

	public byte NullMask { get; set; }

	public ITriggerHookPointSkillT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		AssistCharacterId = 0;
		HookEntityId = 0;
		SpecTriggerType = EHookTriggerType.Motor;
		NullMask = 0;
	}
}
