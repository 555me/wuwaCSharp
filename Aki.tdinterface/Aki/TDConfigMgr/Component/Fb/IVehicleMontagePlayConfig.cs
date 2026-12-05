using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IVehicleMontagePlayConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IVehicleMontagePlayConfig Instance;

	public virtual float MinMontageSpeedFactor => Instance.MinMontageSpeedFactor;

	public virtual float MaxMontageSpeedFactor => Instance.MaxMontageSpeedFactor;

	public virtual float MinVehicleSpeed => Instance.MinVehicleSpeed;

	public virtual float MaxVehicleSpeed => Instance.MaxVehicleSpeed;

	public virtual string TargetState => Instance.TargetState;

	public static IVehicleMontagePlayConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IVehicleMontagePlayConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleMontagePlayConfig
		{
			Instance = instance.Value
		};
	}
}
