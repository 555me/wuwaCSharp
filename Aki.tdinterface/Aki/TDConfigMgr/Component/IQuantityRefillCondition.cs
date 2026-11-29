using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IQuantityRefillCondition : ISpawnMonsterCompleteCondition
{
	protected new Aki.TDConfigMgr.Component.Fb.IQuantityRefillCondition? FbInstance;

	protected new IQuantityRefillCondition_SetValue? PocoInterface;

	public override ESpawnMonsterCompleteCondition Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESpawnMonsterCompleteCondition.AllKill;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Quantity
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Quantity;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Quantity;
		}
		set
		{
			GetOrCreatePoco().Quantity = value;
		}
	}

	public virtual float? DelayRefill
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DelayRefill;
			}
			return PocoInterface?.DelayRefill;
		}
		set
		{
			GetOrCreatePoco().DelayRefill = value;
		}
	}

	private IQuantityRefillCondition_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IQuantityRefillCondition 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IQuantityRefillCondition_SetValue());
	}

	public static IQuantityRefillCondition Create(Aki.TDConfigMgr.Component.Fb.IQuantityRefillCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IQuantityRefillCondition
		{
			FbInstance = instance
		};
	}

	public static IQuantityRefillCondition CreateFromSetValue(IQuantityRefillCondition_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IQuantityRefillCondition
		{
			PocoInterface = value
		};
	}

	public new IQuantityRefillCondition_SetValue ToSetValue()
	{
		return new IQuantityRefillCondition_SetValue
		{
			Type = Type,
			Quantity = Quantity,
			DelayRefill = DelayRefill
		};
	}
}
