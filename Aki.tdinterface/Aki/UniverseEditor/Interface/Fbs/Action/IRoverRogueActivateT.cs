namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRoverRogueActivateT
{
	public ERoverRogueActivateType InteractType { get; set; }

	public IRoverRogueActivateT()
	{
		InteractType = ERoverRogueActivateType.Shop;
	}
}
