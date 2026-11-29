using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFishingBoatVehicle : ITargetVehicle
{
	protected new Aki.TDConfigMgr.Action.Fb.IFishingBoatVehicle? FbInstance;

	protected new IFishingBoatVehicle_SetValue? PocoInterface;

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

	private IFishingBoatVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFishingBoatVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFishingBoatVehicle_SetValue());
	}

	public static IFishingBoatVehicle Create(Aki.TDConfigMgr.Action.Fb.IFishingBoatVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFishingBoatVehicle
		{
			FbInstance = instance
		};
	}

	public static IFishingBoatVehicle CreateFromSetValue(IFishingBoatVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFishingBoatVehicle
		{
			PocoInterface = value
		};
	}

	public new IFishingBoatVehicle_SetValue ToSetValue()
	{
		return new IFishingBoatVehicle_SetValue
		{
			Type = Type
		};
	}
}
