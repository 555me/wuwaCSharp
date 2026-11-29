namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IClientEventFlyingFlowerEventT
{
	public EClientEventFlyingFlowerEventType Type { get; set; }

	public IClientEventFlyingFlowerEventT()
	{
		Type = EClientEventFlyingFlowerEventType.UpdateSubtitle;
	}
}
