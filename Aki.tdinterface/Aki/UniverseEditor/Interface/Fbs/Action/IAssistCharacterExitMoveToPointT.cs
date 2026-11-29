namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterExitMoveToPointT
{
	public EAssistCharacterMoveToPointOption Type { get; set; }

	public int AssistCharacterId { get; set; }

	public IAssistCharacterExitMoveToPointT()
	{
		Type = EAssistCharacterMoveToPointOption.EnterMove;
		AssistCharacterId = 0;
	}
}
