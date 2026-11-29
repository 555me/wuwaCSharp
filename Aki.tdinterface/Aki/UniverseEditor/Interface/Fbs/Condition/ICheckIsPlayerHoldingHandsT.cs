namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsPlayerHoldingHandsT
{
	public ECheckHoldingHandsCharacter Type { get; set; }

	public ICheckIsPlayerHoldingHandsT()
	{
		Type = ECheckHoldingHandsCharacter.Player;
	}
}
