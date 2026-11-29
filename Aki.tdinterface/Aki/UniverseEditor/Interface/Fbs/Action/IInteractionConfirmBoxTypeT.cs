namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractionConfirmBoxTypeT
{
	public EInteractionConfirmBoxType Type { get; set; }

	public IInteractionConfirmBoxTypeT()
	{
		Type = EInteractionConfirmBoxType.Common;
	}
}
