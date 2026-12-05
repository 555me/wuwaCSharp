using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class VehicleWaterfallClimbing : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.VehicleWaterfallClimbing? FbInstance;

	protected VehicleWaterfallClimbing_SetValue? PocoInterface;

	private IVehicleWaterfallClimbGravityConfig _ChangeGravityCache;

	private bool _ChangeGravityInited;

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual IVehicleWaterfallClimbGravityConfig? ChangeGravity
	{
		get
		{
			if (_ChangeGravityInited)
			{
				return _ChangeGravityCache;
			}
			_ChangeGravityInited = true;
			if (FbInstance != null)
			{
				_ChangeGravityCache = IVehicleWaterfallClimbGravityConfig.Create(FbInstance.ChangeGravity);
			}
			else
			{
				_ChangeGravityCache = PocoInterface?.ChangeGravity;
			}
			return _ChangeGravityCache;
		}
		set
		{
			GetOrCreatePoco().ChangeGravity = value;
			_ChangeGravityInited = false;
		}
	}

	private VehicleWaterfallClimbing_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("VehicleWaterfallClimbing 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new VehicleWaterfallClimbing_SetValue());
	}

	public static VehicleWaterfallClimbing Create(Aki.TDConfigMgr.Action.Fb.VehicleWaterfallClimbing? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new VehicleWaterfallClimbing
		{
			FbInstance = instance
		};
	}

	public static VehicleWaterfallClimbing CreateFromSetValue(VehicleWaterfallClimbing_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new VehicleWaterfallClimbing
		{
			PocoInterface = value
		};
	}

	public VehicleWaterfallClimbing_SetValue ToSetValue()
	{
		return new VehicleWaterfallClimbing_SetValue
		{
			SplineEntityId = SplineEntityId,
			ChangeGravity = ChangeGravity
		};
	}
}
