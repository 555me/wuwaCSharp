namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMonsterNpcInteractT
{
	public EExecClientBattleActionType Type { get; set; }

	public int MonsterNpcEntityId { get; set; }

	public IMonsterNpcInteractTriggerHookT Config { get; set; }

	public IMonsterNpcInteractT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		MonsterNpcEntityId = 0;
		Config = null;
	}
}
