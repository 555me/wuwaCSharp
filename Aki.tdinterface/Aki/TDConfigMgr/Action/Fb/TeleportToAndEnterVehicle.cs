using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TeleportToAndEnterVehicle : ActionParams
{
	private ITeleportToAndEnterVehicle Instance;

	private ITeleportToAndEnterFishingBoat? _ToVehicleCache;

	private bool _ToVehicleInited;

	public virtual ITeleportToAndEnterFishingBoat ToVehicle
	{
		get
		{
			if (_ToVehicleInited)
			{
				return _ToVehicleCache;
			}
			_ToVehicleInited = true;
			_ToVehicleCache = ITeleportToAndEnterFishingBoat.Create(Instance.ToVehicle);
			return _ToVehicleCache;
		}
	}

	public static TeleportToAndEnterVehicle Create(ITeleportToAndEnterVehicle? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TeleportToAndEnterVehicle
		{
			Instance = instance.Value
		};
	}
}
