using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleExitPlayer : ActionParams
{
	private IVehicleExitPlayer Instance;

	private Aki.TDConfigMgr.Action.IExitVehicleType _ExitTypeCache;

	private bool _ExitTypeInited;

	public virtual bool? DestroyVehicle
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.DestroyVehicle;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IExitVehicleType ExitType
	{
		get
		{
			if (_ExitTypeInited)
			{
				return _ExitTypeCache;
			}
			_ExitTypeInited = true;
			_ExitTypeCache = ActionReadHelper.ReadVehicleExitPlayer_ExitType(Instance);
			return _ExitTypeCache;
		}
	}

	public static VehicleExitPlayer Create(IVehicleExitPlayer? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleExitPlayer
		{
			Instance = instance.Value
		};
	}
}
