namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsEntityHoldingHandsT
{
	public ECheckHoldingHandsCharacter Type { get; set; }

	public int EntityId { get; set; }

	public ICheckIsEntityHoldingHandsT()
	{
		Type = ECheckHoldingHandsCharacter.Player;
		EntityId = 0;
	}
}
