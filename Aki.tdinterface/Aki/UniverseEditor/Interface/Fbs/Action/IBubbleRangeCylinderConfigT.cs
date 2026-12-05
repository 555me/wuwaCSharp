namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBubbleRangeCylinderConfigT
{
	public IBubbleCylinderConfigT InnerConfig { get; set; }

	public IBubbleCylinderConfigT OuterConfig { get; set; }

	public IBubbleRangeCylinderConfigT()
	{
		InnerConfig = null;
		OuterConfig = null;
	}
}
