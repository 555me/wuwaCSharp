using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDarkTideApplyRewardEffectRefreshDyingCount : IDarkTideApplyRewardEffectBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IDarkTideApplyRewardEffectRefreshDyingCount? FbInstance;

	protected new IDarkTideApplyRewardEffectRefreshDyingCount_SetValue? PocoInterface;

	public override EDarkTideApplyRewardEffectType Type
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

	private IDarkTideApplyRewardEffectRefreshDyingCount_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDarkTideApplyRewardEffectRefreshDyingCount 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDarkTideApplyRewardEffectRefreshDyingCount_SetValue());
	}

	public static IDarkTideApplyRewardEffectRefreshDyingCount Create(Aki.TDConfigMgr.Action.Fb.IDarkTideApplyRewardEffectRefreshDyingCount? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectRefreshDyingCount
		{
			FbInstance = instance
		};
	}

	public static IDarkTideApplyRewardEffectRefreshDyingCount CreateFromSetValue(IDarkTideApplyRewardEffectRefreshDyingCount_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDarkTideApplyRewardEffectRefreshDyingCount
		{
			PocoInterface = value
		};
	}

	public new IDarkTideApplyRewardEffectRefreshDyingCount_SetValue ToSetValue()
	{
		return new IDarkTideApplyRewardEffectRefreshDyingCount_SetValue
		{
			Type = Type
		};
	}
}
