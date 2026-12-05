namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventUiPlayPianoT
{
	public EClientEventUiType Type { get; set; }

	public TClientEventPianoEventUnion EventType { get; set; }

	public IClientEventUiPlayPianoT()
	{
		Type = EClientEventUiType.PlayPiano;
		EventType = null;
	}
}
