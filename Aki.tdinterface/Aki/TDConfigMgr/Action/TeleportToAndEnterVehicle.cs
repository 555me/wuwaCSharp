using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TeleportToAndEnterVehicle : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TeleportToAndEnterVehicle? FbInstance;

	protected TeleportToAndEnterVehicle_SetValue? PocoInterface;

	private ITeleportToAndEnterFishingBoat _ToVehicleCache;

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
			if (FbInstance != null)
			{
				_ToVehicleCache = ITeleportToAndEnterFishingBoat.Create(FbInstance.ToVehicle);
			}
			else
			{
				_ToVehicleCache = PocoInterface?.ToVehicle;
			}
			return _ToVehicleCache;
		}
		set
		{
			GetOrCreatePoco().ToVehicle = value;
			_ToVehicleInited = false;
		}
	}

	private TeleportToAndEnterVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TeleportToAndEnterVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TeleportToAndEnterVehicle_SetValue());
	}

	public static TeleportToAndEnterVehicle Create(Aki.TDConfigMgr.Action.Fb.TeleportToAndEnterVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TeleportToAndEnterVehicle
		{
			FbInstance = instance
		};
	}

	public static TeleportToAndEnterVehicle CreateFromSetValue(TeleportToAndEnterVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TeleportToAndEnterVehicle
		{
			PocoInterface = value
		};
	}

	public TeleportToAndEnterVehicle_SetValue ToSetValue()
	{
		return new TeleportToAndEnterVehicle_SetValue
		{
			ToVehicle = ToVehicle
		};
	}
}
