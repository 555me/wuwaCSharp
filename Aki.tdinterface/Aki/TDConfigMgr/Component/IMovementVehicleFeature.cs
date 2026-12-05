using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMovementVehicleFeature : IVehicleFeature
{
	protected new Aki.TDConfigMgr.Component.Fb.IMovementVehicleFeature? FbInstance;

	protected new IMovementVehicleFeature_SetValue? PocoInterface;

	private IMovementPerformConfig _MovePerformConfigCache;

	private bool _MovePerformConfigInited;

	public override EVehicleFeatureFlag Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVehicleFeatureFlag)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int? MoveSpline
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MoveSpline;
			}
			return PocoInterface?.MoveSpline;
		}
		set
		{
			GetOrCreatePoco().MoveSpline = value;
		}
	}

	public virtual IMovementPerformConfig? MovePerformConfig
	{
		get
		{
			if (_MovePerformConfigInited)
			{
				return _MovePerformConfigCache;
			}
			_MovePerformConfigInited = true;
			if (FbInstance != null)
			{
				_MovePerformConfigCache = IMovementPerformConfig.Create(FbInstance.MovePerformConfig);
			}
			else
			{
				_MovePerformConfigCache = PocoInterface?.MovePerformConfig;
			}
			return _MovePerformConfigCache;
		}
		set
		{
			GetOrCreatePoco().MovePerformConfig = value;
			_MovePerformConfigInited = false;
		}
	}

	private IMovementVehicleFeature_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMovementVehicleFeature 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMovementVehicleFeature_SetValue());
	}

	public static IMovementVehicleFeature Create(Aki.TDConfigMgr.Component.Fb.IMovementVehicleFeature? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMovementVehicleFeature
		{
			FbInstance = instance
		};
	}

	public static IMovementVehicleFeature CreateFromSetValue(IMovementVehicleFeature_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMovementVehicleFeature
		{
			PocoInterface = value
		};
	}

	public new IMovementVehicleFeature_SetValue ToSetValue()
	{
		return new IMovementVehicleFeature_SetValue
		{
			Type = Type,
			MoveSpline = MoveSpline,
			MovePerformConfig = MovePerformConfig
		};
	}
}
