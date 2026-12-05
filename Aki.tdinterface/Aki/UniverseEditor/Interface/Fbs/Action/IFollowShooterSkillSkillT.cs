namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFollowShooterSkillSkillT
{
	public EExecClientBattleActionType Type { get; set; }

	public int SkillId { get; set; }

	public IFollowShooterSkillSkillT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		SkillId = 0;
	}
}
