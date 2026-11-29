namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterStopMoveToPointT
{
	public EExecClientBattleActionType Type { get; set; }

	public int AssistCharacterId { get; set; }

	public IAssistCharacterStopMoveToPointT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		AssistCharacterId = 0;
	}
}
