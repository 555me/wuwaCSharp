namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterEnterMoveToPointT
{
	public EAssistCharacterMoveToPointOption Type { get; set; }

	public int AssistCharacterId { get; set; }

	public TAssistCharacterMoveTypeUnion MoveType { get; set; }

	public int Timeout { get; set; }

	public IAssistCharacterEnterMoveToPointT()
	{
		Type = EAssistCharacterMoveToPointOption.EnterMove;
		AssistCharacterId = 0;
		MoveType = null;
		Timeout = 0;
	}
}
