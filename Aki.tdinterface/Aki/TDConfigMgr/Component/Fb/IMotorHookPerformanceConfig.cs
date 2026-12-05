using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IMotorHookPerformanceConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookPerformanceConfig Instance;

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

	public static IMotorHookPerformanceConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IMotorHookPerformanceConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMotorHookPerformanceConfig
		{
			Instance = instance.Value
		};
	}
}
