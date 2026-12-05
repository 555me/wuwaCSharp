using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDarkTideHpPotionRecoverRefillFull : IDarkTideHpPotionRecoverBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDarkTideHpPotionRecoverRefillFull? FbInstance;

	protected new IDarkTideHpPotionRecoverRefillFull_SetValue? PocoInterface;

	public override EDarkTideHpPotionRecoverType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideHpPotionRecoverType.RefillFull;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideHpPotionRecoverRefillFull_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideHpPotionRecoverRefillFull 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideHpPotionRecoverRefillFull_SetValue());
	}

	public static IDarkTideHpPotionRecoverRefillFull Create(Aki.TDConfigMgr.Action.Fb.IDarkTideHpPotionRecoverRefillFull? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverRefillFull
		{
			FbInstance = instance
		};
	}

	public static IDarkTideHpPotionRecoverRefillFull CreateFromSetValue(IDarkTideHpPotionRecoverRefillFull_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverRefillFull
		{
			PocoInterface = value
		};
	}

	public new IDarkTideHpPotionRecoverRefillFull_SetValue ToSetValue()
	{
		return new IDarkTideHpPotionRecoverRefillFull_SetValue
		{
			Type = Type
		};
	}
}
