namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAiAssistCharacterMoveToPointT
{
	public EExecBattleActionType Type { get; set; }

	public int AssistCharacterId { get; set; }

	public TAssistCharacterMoveTypeUnion MoveType { get; set; }

	public int Timeout { get; set; }

	public IAiAssistCharacterMoveToPointT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		AssistCharacterId = 0;
		MoveType = null;
		Timeout = 0;
	}
}
