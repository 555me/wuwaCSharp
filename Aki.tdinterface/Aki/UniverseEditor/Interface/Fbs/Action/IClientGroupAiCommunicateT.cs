namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientGroupAiCommunicateT
{
	public EExecClientBattleActionType Type { get; set; }

	public int GroupEntityId { get; set; }

	public TGroupAiCommunicateOptionUnion Option { get; set; }

	public IClientGroupAiCommunicateT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		GroupEntityId = 0;
		Option = null;
	}
}
