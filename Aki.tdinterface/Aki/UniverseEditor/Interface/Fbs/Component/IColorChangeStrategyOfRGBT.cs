namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IColorChangeStrategyOfRGBT
{
	public EColorChangeStrategyOfSplineEffect Type { get; set; }

	public string BlueState { get; set; }

	public string YellowState { get; set; }

	public string RedState { get; set; }

	public IColorChangeStrategyOfRGBT()
	{
		Type = EColorChangeStrategyOfSplineEffect.RGB;
		BlueState = null;
		YellowState = null;
		RedState = null;
	}
}
