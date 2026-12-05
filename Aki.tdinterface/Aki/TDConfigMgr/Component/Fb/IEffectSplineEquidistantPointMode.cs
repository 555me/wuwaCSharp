using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEffectSplineEquidistantPointMode : IEffectSplineCreationMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineEquidistantPointMode Instance;

	public override EEffectSplineCreateMode Type => (EEffectSplineCreateMode)Instance.Type;

	public virtual int Space => Instance.Space;

	public static IEffectSplineEquidistantPointMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineEquidistantPointMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEffectSplineEquidistantPointMode
		{
			Instance = instance.Value
		};
	}
}
