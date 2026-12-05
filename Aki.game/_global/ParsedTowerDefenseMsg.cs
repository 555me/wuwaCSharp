using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.TowerDefence;

public class ParsedTowerDefenseMsg : ActivityBaseData
{
	public Dictionary<int, TowerDefencePhantomInfo> OwnPhantomInBattleDataCache = new Dictionary<int, TowerDefencePhantomInfo>();

	public Dictionary<int, bool> OwnPhantomInBattleNewLevelUpFlagCache = new Dictionary<int, bool>();

	public Dictionary<int, TowerDefenceReward> ScoreRewardCache = new Dictionary<int, TowerDefenceReward>();

	public List<ITowerDefenseParsedStageMessage> StageListCache = new List<ITowerDefenseParsedStageMessage>();

	public Dictionary<int, ITowerDefenseParsedStageMessage> StageMapCache = new Dictionary<int, ITowerDefenseParsedStageMessage>();

	public int TotalScore;

	protected override void OnInit(ActivityData data)
	{
		EventSystem.Instance.Emit(EEventName.TowerDefenseDataInit);
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenceActivityInfo towerDefenceActivityData = data.TowerDefenceActivityData;
		if (towerDefenceActivityData == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ActivityId", data.Id);
			buffer[1] = ("ActivityType", data.Type);
			instance.Error((ELogModule)172, (ELogAuthor)65, "塔防数据为空，请确认活动协议类型是否正确", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			ParseTowerDefenseActivityData(towerDefenceActivityData);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!TowerDefenseController.Instance.CheckHasNewStage())
		{
			return TowerDefenseController.Instance.CheckHasReward();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnLock())
		{
			return false;
		}
		if (StageListCache.Count == 0)
		{
			return false;
		}
		foreach (ITowerDefenseParsedStageMessage item in StageListCache)
		{
			if (!item.Passed || !item.Rewarded)
			{
				return false;
			}
		}
		IReadOnlyList<TowerDefenceReward> configList = ConfigTowerDefenceRewardAll.GetConfigList(true);
		if (configList == null)
		{
			return false;
		}
		foreach (TowerDefenceReward item2 in configList)
		{
			TowerDefenceReward current2 = item2;
			if (current2.ActivityId == Id && !ScoreRewardCache.ContainsKey(current2.Id))
			{
				return false;
			}
		}
		return true;
	}

	public void ParseTowerDefenseActivityData(TowerDefenceActivityInfo data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ScoreRewardCache.Clear();
		TotalScore = 0;
		foreach (int rewardedScoreId in data.RewardedScoreIds)
		{
			TowerDefenceReward value = ConfigTowerDefenceRewardById.GetConfig(rewardedScoreId, true).Value;
			ScoreRewardCache[rewardedScoreId] = value;
		}
		ParseTowerDefenseInstanceDataList((IEnumerable<TowerDefenceInstanceInfo>)data.InstanceInfos);
		TotalScore = data.TotalScore;
	}

	public void ParseTowerDefenseInstanceDataList(IEnumerable<TowerDefenceInstanceInfo> dataList, bool isFull = true)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		TowerDefenceInstance value;
		if (isFull)
		{
			TotalScore = 0;
			StageListCache.Clear();
			StageMapCache.Clear();
			{
				foreach (TowerDefenceInstanceInfo data in dataList)
				{
					Nullable config = ConfigTowerDefenceInstanceById.GetConfig(data.Id, true);
					if (!config.HasValue)
					{
						Log.Instance.Error((ELogModule)172, (ELogAuthor)65, "塔防副本协议数据与配置不匹配，协议ID：" + data.Id, default(ReadOnlySpan<(string, object)>));
						continue;
					}
					TowerDefenseParsedStageMessage towerDefenseParsedStageMessage = new TowerDefenseParsedStageMessage
					{
						Meta = data,
						Id = data.Id,
						UnlockTime = data.UnlockTime,
						Passed = data.Passed,
						PassTime = data.PassTime,
						Rewarded = data.Rewarded,
						Record = data.MaxScore
					};
					int maxScore = data.MaxScore;
					value = config.Value;
					towerDefenseParsedStageMessage.RecordOverThreshold = maxScore >= value.RewardScore;
					ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage2 = towerDefenseParsedStageMessage;
					StageListCache.Add(towerDefenseParsedStageMessage2);
					StageMapCache[data.Id] = towerDefenseParsedStageMessage2;
				}
				return;
			}
		}
		foreach (TowerDefenceInstanceInfo data2 in dataList)
		{
			if (!StageMapCache.ContainsKey(data2.Id))
			{
				Log.Instance.Info((ELogModule)172, (ELogAuthor)65, "塔防关卡协议存量更新时，出现未缓存的数据，本条协议不更新", new ReadOnlySpan<(string, object)>(("协议数据", (object)dataList)));
				return;
			}
		}
		foreach (TowerDefenceInstanceInfo data3 in dataList)
		{
			Nullable config2 = ConfigTowerDefenceInstanceById.GetConfig(data3.Id, true);
			ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage3 = StageMapCache[data3.Id];
			towerDefenseParsedStageMessage3.Meta = data3;
			towerDefenseParsedStageMessage3.Id = data3.Id;
			towerDefenseParsedStageMessage3.UnlockTime = data3.UnlockTime;
			towerDefenseParsedStageMessage3.Passed = data3.Passed;
			towerDefenseParsedStageMessage3.PassTime = data3.PassTime;
			towerDefenseParsedStageMessage3.Rewarded = data3.Rewarded;
			towerDefenseParsedStageMessage3.Record = data3.MaxScore;
			int maxScore2 = data3.MaxScore;
			value = config2.Value;
			towerDefenseParsedStageMessage3.RecordOverThreshold = maxScore2 >= value.RewardScore;
		}
	}

	public void ParseTowerDefenseOwnPhantomDataList(IEnumerable<TowerDefencePhantomInfo> infoList)
	{
		foreach (TowerDefencePhantomInfo info in infoList)
		{
			TowerDefencePhantomInfo value = null;
			if (OwnPhantomInBattleDataCache.TryGetValue(info.Id, out value) && info.Level > value.Level)
			{
				OwnPhantomInBattleNewLevelUpFlagCache[info.Id] = true;
			}
			OwnPhantomInBattleDataCache[info.Id] = info;
		}
	}

	public EActivityRewardState GetScoreRewardStateById(int rewardId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceRewardById.GetConfig(rewardId, true);
		int totalScore = TotalScore;
		TowerDefenceReward value = config.Value;
		if (totalScore < value.Score)
		{
			return EActivityRewardState.Disabled;
		}
		if (ScoreRewardCache.ContainsKey(rewardId))
		{
			return EActivityRewardState.Claimed;
		}
		return EActivityRewardState.Enable;
	}

	public EActivityRewardState GetPassRewardStateById(int instanceId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceById.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return EActivityRewardState.Disabled;
		}
		ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage = StageMapCache[instanceId];
		TowerDefenceInstance value = config.Value;
		if (value.IsDifficult)
		{
			if (!towerDefenseParsedStageMessage.Passed)
			{
				return EActivityRewardState.Disabled;
			}
			if (towerDefenseParsedStageMessage.Rewarded)
			{
				return EActivityRewardState.Claimed;
			}
			return EActivityRewardState.Enable;
		}
		if (!towerDefenseParsedStageMessage.RecordOverThreshold)
		{
			return EActivityRewardState.Disabled;
		}
		if (towerDefenseParsedStageMessage.Rewarded)
		{
			return EActivityRewardState.Claimed;
		}
		return EActivityRewardState.Enable;
	}

	public void UpdateByScoreRewardRequest(int rewardId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ScoreRewardCache[rewardId] = ConfigTowerDefenceRewardById.GetConfig(rewardId, true).Value;
	}

	public void UpdateByInstanceRewardRequest(int instanceId)
	{
		ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage = StageMapCache[instanceId];
		towerDefenseParsedStageMessage.Rewarded = true;
		towerDefenseParsedStageMessage.Meta.Rewarded = true;
	}

	public bool IsStageUnLocked(int instanceId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		if (!config.HasValue)
		{
			return false;
		}
		TowerDefenceInstance value = config.Value;
		return IsStageUnlockedByTowerDefenseInstanceId(value.Id);
	}

	public bool IsStageUnlockedByTowerDefenseInstanceId(int towerDefenseInstanceId)
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		ITowerDefenseParsedStageMessage value = null;
		if (!StageMapCache.TryGetValue(towerDefenseInstanceId, out value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("TowerDefenseInstanceId", towerDefenseInstanceId);
			buffer[1] = ("关卡协议缓存", StageMapCache);
			instance.Error((ELogModule)172, (ELogAuthor)65, "塔防关卡协议数据丢失", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		long unlockTime = value.UnlockTime;
		return serverTimeStamp > (double)unlockTime;
	}

	public bool IsPassedInstance(int instanceId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = StageMapCache;
		TowerDefenceInstance value = config.Value;
		ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage = stageMapCache[value.Id];
		if (towerDefenseParsedStageMessage == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = config.Value;
			reference = ("TowerDefenseInstanceId", value.Id);
			buffer[1] = ("关卡协议缓存", StageMapCache);
			instance.Error((ELogModule)172, (ELogAuthor)65, "是否通关数据查询,塔防关卡协议数据丢失", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return towerDefenseParsedStageMessage.Passed;
	}

	public double GetPassTimeByInstanceId(int instanceId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigTowerDefenceInstanceByInstanceId.GetConfig(instanceId, true);
		Dictionary<int, ITowerDefenseParsedStageMessage> stageMapCache = StageMapCache;
		TowerDefenceInstance value = config.Value;
		ITowerDefenseParsedStageMessage towerDefenseParsedStageMessage = stageMapCache[value.Id];
		if (towerDefenseParsedStageMessage == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			value = config.Value;
			reference = ("TowerDefenseInstanceId", value.Id);
			buffer[1] = ("关卡协议缓存", StageMapCache);
			instance.Error((ELogModule)172, (ELogAuthor)65, "获取通关时间数据,塔防关卡协议数据丢失", (ReadOnlySpan<(string, object)>)buffer);
			return 0.0;
		}
		return towerDefenseParsedStageMessage.PassTime;
	}

	public int GetSuitableInstanceId()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		foreach (ITowerDefenseParsedStageMessage item in StageListCache)
		{
			if (!IsStageUnlockedByTowerDefenseInstanceId(item.Id))
			{
				continue;
			}
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			int num;
			TowerDefenceInstance value;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				value = config.Value;
				num = value.InstanceId;
			}
			result = num;
			if (item.Record == 0)
			{
				if (!config.HasValue)
				{
					break;
				}
				value = config.Value;
				if (!value.IsDifficult || !item.Passed)
				{
					break;
				}
			}
		}
		return result;
	}

	public int GetSuitableStageId()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		foreach (ITowerDefenseParsedStageMessage item in StageListCache)
		{
			if (!IsStageUnlockedByTowerDefenseInstanceId(item.Id))
			{
				continue;
			}
			Nullable config = ConfigTowerDefenceInstanceById.GetConfig(item.Id, true);
			int num;
			TowerDefenceInstance value;
			if (!config.HasValue)
			{
				num = 0;
			}
			else
			{
				value = config.Value;
				num = value.Id;
			}
			result = num;
			if (item.Record == 0)
			{
				if (!config.HasValue)
				{
					break;
				}
				value = config.Value;
				if (!value.IsDifficult || !item.Passed)
				{
					break;
				}
			}
		}
		return result;
	}
}
