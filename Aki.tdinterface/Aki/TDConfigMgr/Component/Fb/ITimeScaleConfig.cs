using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITimeScaleConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITimeScaleConfig Instance;

	public virtual bool IgnoreGlobalTimeScale => Instance.IgnoreGlobalTimeScale;

	public static ITimeScaleConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.ITimeScaleConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITimeScaleConfig
		{
			Instance = instance.Value
		};
	}
}
