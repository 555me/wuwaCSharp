namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterMoveTypeT
{
	public EAssistCharacterMoveType Type { get; set; }

	public IAssistCharacterMoveTypeT()
	{
		Type = EAssistCharacterMoveType.Navigation;
	}
}
