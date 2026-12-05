using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDarkTideApplyRewardEffectBase
{
	protected Aki.TDConfigMgr.Action.Fb.IDarkTideApplyRewardEffectBase? FbInstance;

	protected IDarkTideApplyRewardEffectBase_SetValue? PocoInterface;

	public virtual EDarkTideApplyRewardEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EDarkTideApplyRewardEffectType.RefreshDyingCount;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IDarkTideApplyRewardEffectBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideApplyRewardEffectBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideApplyRewardEffectBase_SetValue());
	}

	public static IDarkTideApplyRewardEffectBase Create(Aki.TDConfigMgr.Action.Fb.IDarkTideApplyRewardEffectBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectBase
		{
			FbInstance = instance
		};
	}

	public static IDarkTideApplyRewardEffectBase CreateFromSetValue(IDarkTideApplyRewardEffectBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectBase
		{
			PocoInterface = value
		};
	}

	public IDarkTideApplyRewardEffectBase_SetValue ToSetValue()
	{
		return new IDarkTideApplyRewardEffectBase_SetValue
		{
			Type = Type
		};
	}
}
