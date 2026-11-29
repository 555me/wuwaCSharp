namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventUiFlyingFlowerT
{
	public EClientEventUiType Type { get; set; }

	public IClientEventFlyingFlowerUpdateSubtitleT EventType { get; set; }

	public IClientEventUiFlyingFlowerT()
	{
		Type = EClientEventUiType.PlayPiano;
		EventType = null;
	}
}
