namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITriggerMotorSkillT
{
	public EExecClientBattleActionType Type { get; set; }

	public int MotorSkillId { get; set; }

	public ITriggerMotorSkillT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		MotorSkillId = 0;
	}
}
