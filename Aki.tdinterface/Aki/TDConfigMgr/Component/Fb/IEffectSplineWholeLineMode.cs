using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IEffectSplineWholeLineMode : IEffectSplineCreationMode
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineWholeLineMode Instance;

	public override EEffectSplineCreateMode Type => (EEffectSplineCreateMode)Instance.Type;

	public static IEffectSplineWholeLineMode Create(Aki.UniverseEditor.Interface.Fbs.Component.IEffectSplineWholeLineMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IEffectSplineWholeLineMode
		{
			Instance = instance.Value
		};
	}
}
