using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITriggeredVehicle : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.ITriggeredVehicle? FbInstance;

	protected new ITriggeredVehicle_SetValue? PocoInterface;

	public override ETargetVehicle Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ETargetVehicle.Current;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ITriggeredVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITriggeredVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITriggeredVehicle_SetValue());
	}

	public static ITriggeredVehicle Create(Aki.TDConfigMgr.Action.Fb.ITriggeredVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITriggeredVehicle
		{
			FbInstance = instance
		};
	}

	public static ITriggeredVehicle CreateFromSetValue(ITriggeredVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITriggeredVehicle
		{
			PocoInterface = value
		};
	}

	public new ITriggeredVehicle_SetValue ToSetValue()
	{
		return new ITriggeredVehicle_SetValue
		{
			Type = Type
		};
	}
}
