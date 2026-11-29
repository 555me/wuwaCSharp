namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterMoveToPointOptionT
{
	public EAssistCharacterMoveToPointOption Type { get; set; }

	public int AssistCharacterId { get; set; }

	public IAssistCharacterMoveToPointOptionT()
	{
		Type = EAssistCharacterMoveToPointOption.EnterMove;
		AssistCharacterId = 0;
	}
}
