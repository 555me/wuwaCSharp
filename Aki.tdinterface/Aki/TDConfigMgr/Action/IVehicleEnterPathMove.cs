using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleEnterPathMove : IVehicleControlType
{
	protected new Aki.TDConfigMgr.Action.Fb.IVehicleEnterPathMove? FbInstance;

	protected new IVehicleEnterPathMove_SetValue? PocoInterface;

	private IVehicleCruisingParams _ControlParamsCache;

	private bool _ControlParamsInited;

	public override EVehicleControlType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EVehicleControlType.EnterPathMoving;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IVehicleCruisingParams ControlParams
	{
		get
		{
			if (_ControlParamsInited)
			{
				return _ControlParamsCache;
			}
			_ControlParamsInited = true;
			if (FbInstance != null)
			{
				_ControlParamsCache = IVehicleCruisingParams.Create(FbInstance.ControlParams);
			}
			else
			{
				_ControlParamsCache = PocoInterface?.ControlParams;
			}
			return _ControlParamsCache;
		}
		set
		{
			GetOrCreatePoco().ControlParams = value;
			_ControlParamsInited = false;
		}
	}

	public virtual ISplineMovePattern Pattern
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Pattern;
			}
			return PocoInterface?.Pattern;
		}
		set
		{
			GetOrCreatePoco().Pattern = value;
		}
	}

	private IVehicleEnterPathMove_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleEnterPathMove 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleEnterPathMove_SetValue());
	}

	public static IVehicleEnterPathMove Create(Aki.TDConfigMgr.Action.Fb.IVehicleEnterPathMove? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleEnterPathMove
		{
			FbInstance = instance
		};
	}

	public static IVehicleEnterPathMove CreateFromSetValue(IVehicleEnterPathMove_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleEnterPathMove
		{
			PocoInterface = value
		};
	}

	public new IVehicleEnterPathMove_SetValue ToSetValue()
	{
		return new IVehicleEnterPathMove_SetValue
		{
			Type = Type,
			ControlParams = ControlParams,
			Pattern = Pattern
		};
	}
}
