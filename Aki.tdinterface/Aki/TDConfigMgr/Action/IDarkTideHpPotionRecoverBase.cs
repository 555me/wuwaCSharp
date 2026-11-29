using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDarkTideHpPotionRecoverBase
{
	protected Aki.TDConfigMgr.Action.Fb.IDarkTideHpPotionRecoverBase? FbInstance;

	protected IDarkTideHpPotionRecoverBase_SetValue? PocoInterface;

	public virtual EDarkTideHpPotionRecoverType Type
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

	private IDarkTideHpPotionRecoverBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideHpPotionRecoverBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideHpPotionRecoverBase_SetValue());
	}

	public static IDarkTideHpPotionRecoverBase Create(Aki.TDConfigMgr.Action.Fb.IDarkTideHpPotionRecoverBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverBase
		{
			FbInstance = instance
		};
	}

	public static IDarkTideHpPotionRecoverBase CreateFromSetValue(IDarkTideHpPotionRecoverBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideHpPotionRecoverBase
		{
			PocoInterface = value
		};
	}

	public IDarkTideHpPotionRecoverBase_SetValue ToSetValue()
	{
		return new IDarkTideHpPotionRecoverBase_SetValue
		{
			Type = Type
		};
	}
}
