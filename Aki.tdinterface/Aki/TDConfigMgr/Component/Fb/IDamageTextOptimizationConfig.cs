using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDamageTextOptimizationConfig : IPerformanceOptimization
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDamageTextOptimizationConfig Instance;

	public override EPerformanceOptimizationType Type => (EPerformanceOptimizationType)Instance.Type;

	public virtual bool? UseRange
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.UseRange;
		}
	}

	public static IDamageTextOptimizationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDamageTextOptimizationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDamageTextOptimizationConfig
		{
			Instance = instance.Value
		};
	}
}
