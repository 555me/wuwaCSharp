namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHandInItemViewStyleT
{
	public EDeliverItemProbeCollectibleViewStyle Type { get; set; }

	public string TidDescText { get; set; }

	public IHandInItemViewStyleT()
	{
		Type = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
		TidDescText = null;
	}
}
