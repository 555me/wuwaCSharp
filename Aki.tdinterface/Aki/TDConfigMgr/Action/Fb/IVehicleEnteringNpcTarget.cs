using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehicleEnteringNpcTarget : IVehicleEnteringTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringNpcTarget Instance;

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

	public virtual int TargetNpc => Instance.TargetNpc;

	public static IVehicleEnteringNpcTarget Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehicleEnteringNpcTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehicleEnteringNpcTarget
		{
			Instance = instance.Value
		};
	}
}
