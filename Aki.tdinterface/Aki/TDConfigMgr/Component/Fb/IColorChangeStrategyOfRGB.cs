using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IColorChangeStrategyOfRGB : IColorStrategyOfSplineEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IColorChangeStrategyOfRGB Instance;

	public override EColorChangeStrategyOfSplineEffect Type => (EColorChangeStrategyOfSplineEffect)Instance.Type;

	public virtual string BlueState => Instance.BlueState;

	public virtual string YellowState => Instance.YellowState;

	public virtual string RedState => Instance.RedState;

	public static IColorChangeStrategyOfRGB Create(Aki.UniverseEditor.Interface.Fbs.Component.IColorChangeStrategyOfRGB? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IColorChangeStrategyOfRGB
		{
			Instance = instance.Value
		};
	}
}
