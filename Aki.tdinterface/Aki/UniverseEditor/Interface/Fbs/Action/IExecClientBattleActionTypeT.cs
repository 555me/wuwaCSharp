namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IExecClientBattleActionTypeT
{
	public EExecClientBattleActionType Type { get; set; }

	public IExecClientBattleActionTypeT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
	}
}
