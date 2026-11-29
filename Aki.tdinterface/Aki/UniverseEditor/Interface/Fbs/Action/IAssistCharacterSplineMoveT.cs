namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterSplineMoveT
{
	public EAssistCharacterMoveType Type { get; set; }

	public int SplineId { get; set; }

	public IAssistCharacterSplineMoveT()
	{
		Type = EAssistCharacterMoveType.Navigation;
		SplineId = 0;
	}
}
