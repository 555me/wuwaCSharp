using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleCruisingParams
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleCruisingParams Instance;

	public virtual float ForwardSpeed => Instance.ForwardSpeed;

	public virtual float ForwardAcceleration => Instance.ForwardAcceleration;

	public virtual bool? DisableSprint
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DisableSprint;
		}
	}

	public static IVehicleCruisingParams Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleCruisingParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleCruisingParams
		{
			Instance = instance.Value
		};
	}
}
