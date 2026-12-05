using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleExitNpc : ActionParams
{
	private IVehicleExitNpc Instance;

	private Aki.TDConfigMgr.Action.IExitVehicleType _ExitTypeCache;

	private bool _ExitTypeInited;

	public virtual int TargetNpc => Instance.TargetNpc;

	public virtual Aki.TDConfigMgr.Action.IExitVehicleType ExitType
	{
		get
		{
			if (_ExitTypeInited)
			{
				return _ExitTypeCache;
			}
			_ExitTypeInited = true;
			_ExitTypeCache = ActionReadHelper.ReadVehicleExitNpc_ExitType(Instance);
			return _ExitTypeCache;
		}
	}

	public static VehicleExitNpc Create(IVehicleExitNpc? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleExitNpc
		{
			Instance = instance.Value
		};
	}
}
