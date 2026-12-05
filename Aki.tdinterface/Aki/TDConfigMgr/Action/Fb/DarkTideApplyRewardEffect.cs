using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DarkTideApplyRewardEffect : ActionParams
{
	private IDarkTideApplyRewardEffect Instance;

	private IDarkTideApplyRewardEffectRefreshDyingCount? _RewardConfigCache;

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
			_RewardConfigCache = IDarkTideApplyRewardEffectRefreshDyingCount.Create(Instance.RewardConfig);
			return _RewardConfigCache;
		}
	}

	public static DarkTideApplyRewardEffect Create(IDarkTideApplyRewardEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DarkTideApplyRewardEffect
		{
			Instance = instance.Value
		};
	}
}
