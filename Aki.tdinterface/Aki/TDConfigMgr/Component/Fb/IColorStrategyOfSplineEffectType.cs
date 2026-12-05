using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IColorStrategyOfSplineEffectType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IColorStrategyOfSplineEffectType Instance;

	public virtual EColorChangeStrategyOfSplineEffect Type => (EColorChangeStrategyOfSplineEffect)Instance.Type;

	public static IColorStrategyOfSplineEffectType Create(Aki.UniverseEditor.Interface.Fbs.Component.IColorStrategyOfSplineEffectType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IColorStrategyOfSplineEffectType
		{
			Instance = instance.Value
		};
	}
}
