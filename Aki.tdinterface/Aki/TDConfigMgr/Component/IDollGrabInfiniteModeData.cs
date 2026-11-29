using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDollGrabInfiniteModeData
{
	protected Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteModeData? FbInstance;

	protected IDollGrabInfiniteModeData_SetValue? PocoInterface;

	private List<IDollGrabStandbyPoolItem> _StandbyItemPoolCache;

	private bool _StandbyItemPoolInited;

	private List<IDollGrabInfiniteStageConfig>? _StageConfigsCache;

	private bool _StageConfigsInited;

	private List<IDollGrabInfiniteScoreReward>? _ScoreRewardsCache;

	private bool _ScoreRewardsInited;

	private IDollGrabInfiniteScoreReward _ScoreRewardCache;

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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDollGrabStandbyPoolItem> standbyItemPool = FbInstance.StandbyItemPool;
				if (standbyItemPool != null)
				{
					_StandbyItemPoolCache = new List<IDollGrabStandbyPoolItem>(standbyItemPool.Count);
					for (int i = 0; i < standbyItemPool.Count; i++)
					{
						_StandbyItemPoolCache.Add(IDollGrabStandbyPoolItem.Create(standbyItemPool[i]));
					}
				}
			}
			else
			{
				_StandbyItemPoolCache = PocoInterface?.StandbyItemPool;
			}
			return _StandbyItemPoolCache;
		}
		set
		{
			GetOrCreatePoco().StandbyItemPool = value;
			_StandbyItemPoolInited = false;
		}
	}

	public virtual string RefreshIntervalCurve
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.RefreshIntervalCurve;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.RefreshIntervalCurve;
		}
		set
		{
			GetOrCreatePoco().RefreshIntervalCurve = value;
		}
	}

	public virtual List<IDollGrabInfiniteStageConfig>? StageConfigs
	{
		get
		{
			if (_StageConfigsInited)
			{
				return _StageConfigsCache;
			}
			_StageConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteStageConfig> stageConfigs = FbInstance.StageConfigs;
				if (stageConfigs != null)
				{
					_StageConfigsCache = new List<IDollGrabInfiniteStageConfig>(stageConfigs.Count);
					for (int i = 0; i < stageConfigs.Count; i++)
					{
						_StageConfigsCache.Add(IDollGrabInfiniteStageConfig.Create(stageConfigs[i]));
					}
				}
			}
			else
			{
				_StageConfigsCache = PocoInterface?.StageConfigs;
			}
			return _StageConfigsCache;
		}
		set
		{
			GetOrCreatePoco().StageConfigs = value;
			_StageConfigsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteScoreReward> scoreRewards = FbInstance.ScoreRewards;
				if (scoreRewards != null)
				{
					_ScoreRewardsCache = new List<IDollGrabInfiniteScoreReward>(scoreRewards.Count);
					for (int i = 0; i < scoreRewards.Count; i++)
					{
						_ScoreRewardsCache.Add(IDollGrabInfiniteScoreReward.Create(scoreRewards[i]));
					}
				}
			}
			else
			{
				_ScoreRewardsCache = PocoInterface?.ScoreRewards;
			}
			return _ScoreRewardsCache;
		}
		set
		{
			GetOrCreatePoco().ScoreRewards = value;
			_ScoreRewardsInited = false;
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
			if (FbInstance != null)
			{
				_ScoreRewardCache = IDollGrabInfiniteScoreReward.Create(FbInstance.ScoreReward);
			}
			else
			{
				_ScoreRewardCache = PocoInterface?.ScoreReward;
			}
			return _ScoreRewardCache;
		}
		set
		{
			GetOrCreatePoco().ScoreReward = value;
			_ScoreRewardInited = false;
		}
	}

	public virtual int? UnlockConditionGroupId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UnlockConditionGroupId;
			}
			return PocoInterface?.UnlockConditionGroupId;
		}
		set
		{
			GetOrCreatePoco().UnlockConditionGroupId = value;
		}
	}

	private IDollGrabInfiniteModeData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDollGrabInfiniteModeData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDollGrabInfiniteModeData_SetValue());
	}

	public static IDollGrabInfiniteModeData Create(Aki.TDConfigMgr.Component.Fb.IDollGrabInfiniteModeData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDollGrabInfiniteModeData
		{
			FbInstance = instance
		};
	}

	public static IDollGrabInfiniteModeData CreateFromSetValue(IDollGrabInfiniteModeData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDollGrabInfiniteModeData
		{
			PocoInterface = value
		};
	}

	public IDollGrabInfiniteModeData_SetValue ToSetValue()
	{
		return new IDollGrabInfiniteModeData_SetValue
		{
			StandbyItemPool = StandbyItemPool,
			RefreshIntervalCurve = RefreshIntervalCurve,
			StageConfigs = StageConfigs,
			ScoreRewards = ScoreRewards,
			ScoreReward = ScoreReward,
			UnlockConditionGroupId = UnlockConditionGroupId
		};
	}
}
