using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEffectSplineCreationMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineCreationMode Instance;

	public virtual EEffectSplineCreateMode Type => (EEffectSplineCreateMode)Instance.Type;

	public static IEffectSplineCreationMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineCreationMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEffectSplineCreationMode
		{
			Instance = instance.Value
		};
	}
}
