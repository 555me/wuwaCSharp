using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetVehicleSpeedImmediatelyType
{
	protected Aki.TDConfigMgr.Action.Fb.ISetVehicleSpeedImmediatelyType? FbInstance;

	protected ISetVehicleSpeedImmediatelyType_SetValue? PocoInterface;

	public virtual ESetVehicleSpeedImmediatelyType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetVehicleSpeedImmediatelyType.TotalSpeed;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISetVehicleSpeedImmediatelyType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetVehicleSpeedImmediatelyType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetVehicleSpeedImmediatelyType_SetValue());
	}

	public static ISetVehicleSpeedImmediatelyType Create(Aki.TDConfigMgr.Action.Fb.ISetVehicleSpeedImmediatelyType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetVehicleSpeedImmediatelyType
		{
			FbInstance = instance
		};
	}

	public static ISetVehicleSpeedImmediatelyType CreateFromSetValue(ISetVehicleSpeedImmediatelyType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetVehicleSpeedImmediatelyType
		{
			PocoInterface = value
		};
	}

	public ISetVehicleSpeedImmediatelyType_SetValue ToSetValue()
	{
		return new ISetVehicleSpeedImmediatelyType_SetValue
		{
			Type = Type
		};
	}
}
