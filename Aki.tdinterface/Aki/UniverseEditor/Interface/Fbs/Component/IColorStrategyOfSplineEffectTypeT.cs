namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IColorStrategyOfSplineEffectTypeT
{
	public EColorChangeStrategyOfSplineEffect Type { get; set; }

	public IColorStrategyOfSplineEffectTypeT()
	{
		Type = EColorChangeStrategyOfSplineEffect.RGB;
	}
}
