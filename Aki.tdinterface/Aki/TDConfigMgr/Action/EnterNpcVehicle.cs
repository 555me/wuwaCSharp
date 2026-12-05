using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterNpcVehicle : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterNpcVehicle? FbInstance;

	protected EnterNpcVehicle_SetValue? PocoInterface;

	public virtual int Target
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Target;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Target;
		}
		set
		{
			GetOrCreatePoco().Target = value;
		}
	}

	public virtual int Seat
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Seat;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Seat;
		}
		set
		{
			GetOrCreatePoco().Seat = value;
		}
	}

	private EnterNpcVehicle_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EnterNpcVehicle 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EnterNpcVehicle_SetValue());
	}

	public static EnterNpcVehicle Create(Aki.TDConfigMgr.Action.Fb.EnterNpcVehicle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnterNpcVehicle
		{
			FbInstance = instance
		};
	}

	public static EnterNpcVehicle CreateFromSetValue(EnterNpcVehicle_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EnterNpcVehicle
		{
			PocoInterface = value
		};
	}

	public EnterNpcVehicle_SetValue ToSetValue()
	{
		return new EnterNpcVehicle_SetValue
		{
			Target = Target,
			Seat = Seat
		};
	}
}
