using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleFeature
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleFeature Instance;

	public virtual EVehicleFeatureFlag Type => (EVehicleFeatureFlag)Instance.Type;

	public static IVehicleFeature Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleFeature? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleFeature
		{
			Instance = instance.Value
		};
	}
}
