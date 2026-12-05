using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPerformanceVehicleFeature : IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPerformanceVehicleFeature Instance;

	public override EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public virtual string PerformConfig => Instance.PerformConfig;

	public static IPerformanceVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IPerformanceVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPerformanceVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
