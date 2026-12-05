using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICurrentVehicle : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.ICurrentVehicle? FbInstance;

	protected new ICurrentVehicle_SetValue? PocoInterface;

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

	private ICurrentVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICurrentVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICurrentVehicle_SetValue());
	}

	public static ICurrentVehicle Create(Aki.TDConfigMgr.Action.Fb.ICurrentVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICurrentVehicle
		{
			FbInstance = instance
		};
	}

	public static ICurrentVehicle CreateFromSetValue(ICurrentVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICurrentVehicle
		{
			PocoInterface = value
		};
	}

	public new ICurrentVehicle_SetValue ToSetValue()
	{
		return new ICurrentVehicle_SetValue
		{
			Type = Type
		};
	}
}
