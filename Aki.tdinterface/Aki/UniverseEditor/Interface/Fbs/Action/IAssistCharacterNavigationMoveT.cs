using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAssistCharacterNavigationMoveT
{
	public EAssistCharacterMoveType Type { get; set; }

	public IPosAT Destination { get; set; }

	public EMoveState MoveState { get; set; }

	public IAssistCharacterNavigationMoveT()
	{
		Type = EAssistCharacterMoveType.Navigation;
		Destination = null;
		MoveState = EMoveState.None;
	}
}
