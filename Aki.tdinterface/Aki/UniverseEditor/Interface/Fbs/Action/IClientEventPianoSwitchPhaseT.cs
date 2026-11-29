namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventPianoSwitchPhaseT
{
	public EClientEventPianoEventType Type { get; set; }

	public IClientEventPianoSwitchPhaseT()
	{
		Type = EClientEventPianoEventType.UpdateSubtitle;
	}
}
