namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAiAssistCharacterStopMoveToPointT
{
	public EExecBattleActionType Type { get; set; }

	public int AssistCharacterId { get; set; }

	public IAiAssistCharacterStopMoveToPointT()
	{
		Type = EExecBattleActionType.SetBattleTags;
		AssistCharacterId = 0;
	}
}
