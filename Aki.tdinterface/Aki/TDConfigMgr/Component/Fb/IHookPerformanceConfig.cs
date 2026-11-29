using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IHookPerformanceConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IHookPerformanceConfig Instance;

	public virtual long? HookEffectBuffId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.HookEffectBuffId;
		}
	}

	public static IHookPerformanceConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IHookPerformanceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookPerformanceConfig
		{
			Instance = instance.Value
		};
	}
}
