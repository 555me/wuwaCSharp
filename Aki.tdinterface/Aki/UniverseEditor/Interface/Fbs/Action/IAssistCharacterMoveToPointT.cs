namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterMoveToPointT
{
	public EExecClientBattleActionType Type { get; set; }

	public int AssistCharacterId { get; set; }

	public TAssistCharacterMoveTypeUnion MoveType { get; set; }

	public IAssistCharacterMoveToPointT()
	{
		Type = EExecClientBattleActionType.SendTagEventToControlCharacter;
		AssistCharacterId = 0;
		MoveType = null;
	}
}
