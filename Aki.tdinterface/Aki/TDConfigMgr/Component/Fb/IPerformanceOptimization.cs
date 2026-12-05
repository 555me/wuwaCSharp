using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPerformanceOptimization
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPerformanceOptimization Instance;

	public virtual EPerformanceOptimizationType Type => (EPerformanceOptimizationType)Instance.Type;

	public static IPerformanceOptimization Create(Aki.UniverseEditor.Interface.Fbs.Component.IPerformanceOptimization? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerformanceOptimization
		{
			Instance = instance.Value
		};
	}
}
