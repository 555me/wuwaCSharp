namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsCharacterHoldingHandsT
{
	public ECondition Type { get; set; }

	public TCheckHoldingHandsCharacterUnion Target { get; set; }

	public bool IsHoldingHands { get; set; }

	public ICheckIsCharacterHoldingHandsT()
	{
		Type = ECondition.CompareVar;
		Target = null;
		IsHoldingHands = false;
	}
}
