using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabInfiniteModeData
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteModeData Instance;

	private List<IDollGrabStandbyPoolItem> _StandbyItemPoolCache;

	private bool _StandbyItemPoolInited;

	private List<IDollGrabInfiniteStageConfig>? _StageConfigsCache;

	private bool _StageConfigsInited;

	private List<IDollGrabInfiniteScoreReward>? _ScoreRewardsCache;

	private bool _ScoreRewardsInited;

	private IDollGrabInfiniteScoreReward? _ScoreRewardCache;

	private bool _ScoreRewardInited;

	public virtual List<IDollGrabStandbyPoolItem> StandbyItemPool
	{
		get
		{
			if (_StandbyItemPoolInited)
			{
				return _StandbyItemPoolCache;
			}
			_StandbyItemPoolInited = true;
			int standbyItemPoolLength = Instance.StandbyItemPoolLength;
			_StandbyItemPoolCache = new List<IDollGrabStandbyPoolItem>(standbyItemPoolLength);
			for (int i = 0; i < standbyItemPoolLength; i++)
			{
				_StandbyItemPoolCache.Add(IDollGrabStandbyPoolItem.Create(Instance.StandbyItemPool(i)));
			}
			return _StandbyItemPoolCache;
		}
	}

	public virtual string RefreshIntervalCurve => Instance.RefreshIntervalCurve;

	public virtual List<IDollGrabInfiniteStageConfig>? StageConfigs
	{
		get
		{
			if (_StageConfigsInited)
			{
				return _StageConfigsCache;
			}
			_StageConfigsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int stageConfigsLength = Instance.StageConfigsLength;
			_StageConfigsCache = new List<IDollGrabInfiniteStageConfig>(stageConfigsLength);
			for (int i = 0; i < stageConfigsLength; i++)
			{
				_StageConfigsCache.Add(IDollGrabInfiniteStageConfig.Create(Instance.StageConfigs(i)));
			}
			return _StageConfigsCache;
		}
	}

	public virtual List<IDollGrabInfiniteScoreReward>? ScoreRewards
	{
		get
		{
			if (_ScoreRewardsInited)
			{
				return _ScoreRewardsCache;
			}
			_ScoreRewardsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int scoreRewardsLength = Instance.ScoreRewardsLength;
			_ScoreRewardsCache = new List<IDollGrabInfiniteScoreReward>(scoreRewardsLength);
			for (int i = 0; i < scoreRewardsLength; i++)
			{
				_ScoreRewardsCache.Add(IDollGrabInfiniteScoreReward.Create(Instance.ScoreRewards(i)));
			}
			return _ScoreRewardsCache;
		}
	}

	public virtual IDollGrabInfiniteScoreReward? ScoreReward
	{
		get
		{
			if (_ScoreRewardInited)
			{
				return _ScoreRewardCache;
			}
			_ScoreRewardInited = true;
			_ScoreRewardCache = IDollGrabInfiniteScoreReward.Create(Instance.ScoreReward);
			return _ScoreRewardCache;
		}
	}

	public virtual int? UnlockConditionGroupId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.UnlockConditionGroupId;
		}
	}

	public static IDollGrabInfiniteModeData Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteModeData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabInfiniteModeData
		{
			Instance = instance.Value
		};
	}
}
