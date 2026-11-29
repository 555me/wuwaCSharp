namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventPianoUpdateSubtitleT
{
	public EClientEventPianoEventType Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public bool DisableMove { get; set; }

	public IClientEventPianoUpdateSubtitleT()
	{
		Type = EClientEventPianoEventType.UpdateSubtitle;
		Flow = null;
		DisableMove = false;
	}
}
