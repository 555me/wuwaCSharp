using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleEnteringTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringTarget Instance;

	public virtual EVehicleEnteringTarget Type => (EVehicleEnteringTarget)Instance.Type;

	public virtual int? TargetVehicle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.TargetVehicle;
		}
	}

	public static IVehicleEnteringTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleEnteringTarget
		{
			Instance = instance.Value
		};
	}
}
