namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventPianoEventT
{
	public EClientEventPianoEventType Type { get; set; }

	public IClientEventPianoEventT()
	{
		Type = EClientEventPianoEventType.UpdateSubtitle;
	}
}
