using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPlaneMovementOptimizationConfig : IPerformanceOptimization
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPlaneMovementOptimizationConfig Instance;

	public override EPerformanceOptimizationType Type => (EPerformanceOptimizationType)Instance.Type;

	public static IPlaneMovementOptimizationConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPlaneMovementOptimizationConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlaneMovementOptimizationConfig
		{
			Instance = instance.Value
		};
	}
}
