namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeliverItemProbeCollectiblesConfigT
{
	public IHandInItemViewStyleT ViewStyle { get; set; }

	public int CollectiblesDetectionId { get; set; }

	public IDeliverItemProbeCollectiblesConfigT()
	{
		ViewStyle = null;
		CollectiblesDetectionId = 0;
	}
}
