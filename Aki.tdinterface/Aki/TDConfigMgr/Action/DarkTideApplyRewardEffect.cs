using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideApplyRewardEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideApplyRewardEffect? FbInstance;

	protected DarkTideApplyRewardEffect_SetValue? PocoInterface;

	private IDarkTideApplyRewardEffectRefreshDyingCount _RewardConfigCache;

	private bool _RewardConfigInited;

	public virtual IDarkTideApplyRewardEffectRefreshDyingCount RewardConfig
	{
		get
		{
			if (_RewardConfigInited)
			{
				return _RewardConfigCache;
			}
			_RewardConfigInited = true;
			if (FbInstance != null)
			{
				_RewardConfigCache = IDarkTideApplyRewardEffectRefreshDyingCount.Create(FbInstance.RewardConfig);
			}
			else
			{
				_RewardConfigCache = PocoInterface?.RewardConfig;
			}
			return _RewardConfigCache;
		}
		set
		{
			GetOrCreatePoco().RewardConfig = value;
			_RewardConfigInited = false;
		}
	}

	private DarkTideApplyRewardEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DarkTideApplyRewardEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DarkTideApplyRewardEffect_SetValue());
	}

	public static DarkTideApplyRewardEffect Create(Aki.TDConfigMgr.Action.Fb.DarkTideApplyRewardEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideApplyRewardEffect
		{
			FbInstance = instance
		};
	}

	public static DarkTideApplyRewardEffect CreateFromSetValue(DarkTideApplyRewardEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DarkTideApplyRewardEffect
		{
			PocoInterface = value
		};
	}

	public DarkTideApplyRewardEffect_SetValue ToSetValue()
	{
		return new DarkTideApplyRewardEffect_SetValue
		{
			RewardConfig = RewardConfig
		};
	}
}
