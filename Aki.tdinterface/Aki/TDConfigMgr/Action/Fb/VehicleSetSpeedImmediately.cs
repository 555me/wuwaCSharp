using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class VehicleSetSpeedImmediately : ActionParams
{
	private IVehicleSetSpeedImmediately Instance;

	private Aki.TDConfigMgr.Action.ISetVehicleSpeedImmediatelyType _SetSpeedConfigCache;

	private bool _SetSpeedConfigInited;

	public virtual Aki.TDConfigMgr.Action.ISetVehicleSpeedImmediatelyType SetSpeedConfig
	{
		get
		{
			if (_SetSpeedConfigInited)
			{
				return _SetSpeedConfigCache;
			}
			_SetSpeedConfigInited = true;
			_SetSpeedConfigCache = ActionReadHelper.ReadVehicleSetSpeedImmediately_SetSpeedConfig(Instance);
			return _SetSpeedConfigCache;
		}
	}

	public static VehicleSetSpeedImmediately Create(IVehicleSetSpeedImmediately? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new VehicleSetSpeedImmediately
		{
			Instance = instance.Value
		};
	}
}
