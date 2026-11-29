using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDurabilityState
{
	protected Aki.TDConfigMgr.Component.Fb.IDurabilityState? FbInstance;

	protected IDurabilityState_SetValue? PocoInterface;

	public virtual int Durability
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Durability;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Durability;
		}
		set
		{
			GetOrCreatePoco().Durability = value;
		}
	}

	public virtual string State
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.State;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.State;
		}
		set
		{
			GetOrCreatePoco().State = value;
		}
	}

	private IDurabilityState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDurabilityState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDurabilityState_SetValue());
	}

	public static IDurabilityState Create(Aki.TDConfigMgr.Component.Fb.IDurabilityState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDurabilityState
		{
			FbInstance = instance
		};
	}

	public static IDurabilityState CreateFromSetValue(IDurabilityState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDurabilityState
		{
			PocoInterface = value
		};
	}

	public IDurabilityState_SetValue ToSetValue()
	{
		return new IDurabilityState_SetValue
		{
			Durability = Durability,
			State = State
		};
	}
}
