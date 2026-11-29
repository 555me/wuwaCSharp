namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryEvacuateConfirmBoxT
{
	public EInteractionConfirmBoxType Type { get; set; }

	public IHonamiStoryEvacuateConfirmBoxT()
	{
		Type = EInteractionConfirmBoxType.Common;
	}
}
