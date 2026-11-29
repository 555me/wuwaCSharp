using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRenderFlowerBridgeT
{
	public ERenderSpecifiedRangeType Type { get; set; }

	public int Radius { get; set; }

	public TTargetEntityUnion CenterTarget { get; set; }

	public string AkEvent { get; set; }

	public IRenderFlowerBridgeT()
	{
		Type = ERenderSpecifiedRangeType.FlowerBridge;
		Radius = 0;
		CenterTarget = null;
		AkEvent = null;
	}
}
