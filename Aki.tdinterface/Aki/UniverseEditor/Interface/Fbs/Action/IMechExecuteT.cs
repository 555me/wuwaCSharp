namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechExecuteT
{
	public EExecClientBattleActionType Type { get; set; }

	public int EntityId { get; set; }

	public IMechExecuteT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		EntityId = 0;
	}
}
