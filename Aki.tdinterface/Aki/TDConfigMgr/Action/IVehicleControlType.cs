using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IVehicleControlType
{
	protected Aki.TDConfigMgr.Action.Fb.IVehicleControlType? FbInstance;

	protected IVehicleControlType_SetValue? PocoInterface;

	public virtual EVehicleControlType Type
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

	private IVehicleControlType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IVehicleControlType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IVehicleControlType_SetValue());
	}

	public static IVehicleControlType Create(Aki.TDConfigMgr.Action.Fb.IVehicleControlType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IVehicleControlType
		{
			FbInstance = instance
		};
	}

	public static IVehicleControlType CreateFromSetValue(IVehicleControlType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IVehicleControlType
		{
			PocoInterface = value
		};
	}

	public IVehicleControlType_SetValue ToSetValue()
	{
		return new IVehicleControlType_SetValue
		{
			Type = Type
		};
	}
}
