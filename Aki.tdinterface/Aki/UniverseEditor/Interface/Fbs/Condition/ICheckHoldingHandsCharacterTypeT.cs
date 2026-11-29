namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHoldingHandsCharacterTypeT
{
	public ECheckHoldingHandsCharacter Type { get; set; }

	public ICheckHoldingHandsCharacterTypeT()
	{
		Type = ECheckHoldingHandsCharacter.Player;
	}
}
