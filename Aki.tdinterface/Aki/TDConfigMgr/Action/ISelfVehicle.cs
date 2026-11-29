using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISelfVehicle : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.ISelfVehicle? FbInstance;

	protected new ISelfVehicle_SetValue? PocoInterface;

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

	private ISelfVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISelfVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISelfVehicle_SetValue());
	}

	public static ISelfVehicle Create(Aki.TDConfigMgr.Action.Fb.ISelfVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISelfVehicle
		{
			FbInstance = instance
		};
	}

	public static ISelfVehicle CreateFromSetValue(ISelfVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISelfVehicle
		{
			PocoInterface = value
		};
	}

	public new ISelfVehicle_SetValue ToSetValue()
	{
		return new ISelfVehicle_SetValue
		{
			Type = Type
		};
	}
}
