namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventFlyingFlowerUpdateSubtitleT
{
	public EClientEventFlyingFlowerEventType Type { get; set; }

	public IPlayFlowT Flow { get; set; }

	public IClientEventFlyingFlowerUpdateSubtitleT()
	{
		Type = EClientEventFlyingFlowerEventType.UpdateSubtitle;
		Flow = null;
	}
}
