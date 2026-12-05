using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IVehiclePlayerMotor : ITargetVehicle
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IVehiclePlayerMotor Instance;

	public override ETargetVehicle Type => (ETargetVehicle)Instance.Type;

	public virtual int? SummonPositionEntityId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.SummonPositionEntityId;
		}
	}

	public static IVehiclePlayerMotor Create(Aki.UniverseEditor.Interface.Fbs.Action.IVehiclePlayerMotor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IVehiclePlayerMotor
		{
			Instance = instance.Value
		};
	}
}
