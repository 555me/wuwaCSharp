namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGuideLineCreatorComponentT
{
	public bool Disabled { get; set; }

	public IColorChangeStrategyOfRGBT ColorChangeOption { get; set; }

	public int SplineEntityId { get; set; }

	public IGuideLineCreatorScanOptionT ScanOption { get; set; }

	public byte NullMask { get; set; }

	public IGuideLineCreatorComponentT()
	{
		Disabled = false;
		ColorChangeOption = null;
		SplineEntityId = 0;
		ScanOption = null;
		NullMask = 0;
	}
}
