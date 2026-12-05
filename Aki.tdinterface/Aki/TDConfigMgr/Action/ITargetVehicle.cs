using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITargetVehicle
{
	protected Aki.TDConfigMgr.Action.Fb.ITargetVehicle? FbInstance;

	protected ITargetVehicle_SetValue? PocoInterface;

	public virtual ETargetVehicle Type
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

	private ITargetVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITargetVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITargetVehicle_SetValue());
	}

	public static ITargetVehicle Create(Aki.TDConfigMgr.Action.Fb.ITargetVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITargetVehicle
		{
			FbInstance = instance
		};
	}

	public static ITargetVehicle CreateFromSetValue(ITargetVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITargetVehicle
		{
			PocoInterface = value
		};
	}

	public ITargetVehicle_SetValue ToSetValue()
	{
		return new ITargetVehicle_SetValue
		{
			Type = Type
		};
	}
}
