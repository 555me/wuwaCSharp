using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleEnteringPlayerTarget : IVehicleEnteringTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringPlayerTarget Instance;

	public override EVehicleEnteringTarget Type => (EVehicleEnteringTarget)Instance.Type;

	public override int? TargetVehicle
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

	public static IVehicleEnteringPlayerTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringPlayerTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleEnteringPlayerTarget
		{
			Instance = instance.Value
		};
	}
}
