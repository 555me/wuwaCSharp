using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public class DropCatchActivityData : ActivityBaseData
{
	private readonly Dictionary<int, DropCatchLevelData> LevelInfoMap = new Dictionary<int, DropCatchLevelData>();

	private int PreferredOpenLevelId;

	protected override void PhraseEx(ActivityData data)
	{
		if (data != null)
		{
			DropCatchActivityInfo dropCatchActivityInfo = data.DropCatchActivityInfo;
			if (dropCatchActivityInfo != null)
			{
				PreferredOpenLevelId = 0;
				OnLevelRewardUpdateNotify((IList<DropCatchLevelInfo>)dropCatchActivityInfo.DropCatchLevelInfos);
			}
		}
	}

	public DropCatchLevelData? GetLevelData(int configId)
	{
		LevelInfoMap.TryGetValue(configId, out DropCatchLevelData value);
		return value;
	}

	public DropCatchLevelData? GetLastLevelData(int configId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DropCatchGameplay> dropCatchGameplayByActivityId = DropCatchConfig.Instance.GetDropCatchGameplayByActivityId(Id);
		if (dropCatchGameplayByActivityId == null)
		{
			return null;
		}
		DropCatchLevelData result = null;
		foreach (DropCatchGameplay item in dropCatchGameplayByActivityId)
		{
			DropCatchGameplay current = item;
			if (current.NextGameplayId == configId)
			{
				result = GetLevelData(current.Id);
				break;
			}
		}
		return result;
	}

	public EDropCatchLevelState? GetLevelStarStatus(int configId, int starIndex)
	{
		if (GetLevelData(configId) != null)
		{
			LevelInfoMap.TryGetValue(configId, out DropCatchLevelData value);
			List<EDropCatchLevelState> list = value?.RewardStates;
			if (list != null && list.Count > starIndex)
			{
				return list[starIndex];
			}
		}
		return EDropCatchLevelState.Lock;
	}

	public int GetDefaultOpenCfgId()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DropCatchGameplay> dropCatchGameplayByActivityId = DropCatchConfig.Instance.GetDropCatchGameplayByActivityId(Id);
		if (dropCatchGameplayByActivityId == null || dropCatchGameplayByActivityId.Count == 0)
		{
			return 0;
		}
		if (PreferredOpenLevelId != 0)
		{
			int preferredOpenLevelId = PreferredOpenLevelId;
			PreferredOpenLevelId = 0;
			return preferredOpenLevelId;
		}
		int count = dropCatchGameplayByActivityId.Count;
		DropCatchGameplay val = dropCatchGameplayByActivityId[count - 1];
		int id = val.Id;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		bool flag = true;
		bool flag2 = true;
		for (int i = 0; i < count; i++)
		{
			val = dropCatchGameplayByActivityId[i];
			int id2 = val.Id;
			DropCatchLevelData levelData = GetLevelData(id2);
			if (levelData == null || !levelData.IsUnlock)
			{
				flag = false;
				continue;
			}
			if (i > 0)
			{
				val = dropCatchGameplayByActivityId[i - 1];
				int id3 = val.Id;
				DropCatchLevelData levelData2 = GetLevelData(id3);
				if (levelData2 != null && levelData2.GetTargetStarState(0) == EDropCatchLevelState.Lock)
				{
					flag = false;
					continue;
				}
			}
			num3 = id2;
			if (levelData.CanReceiveReward && num == 0)
			{
				num = id2;
			}
			if (!levelData.IsAllStar)
			{
				flag2 = false;
				if (num2 == 0)
				{
					num2 = id2;
				}
			}
		}
		if (num != 0)
		{
			return num;
		}
		if (flag)
		{
			if (!flag2 && num2 != 0)
			{
				return num2;
			}
			return id;
		}
		if (num3 != 0)
		{
			return num3;
		}
		val = dropCatchGameplayByActivityId[0];
		return val.Id;
	}

	public void SetPreferredOpenLevel(int levelId)
	{
		PreferredOpenLevelId = levelId;
	}

	public bool GetCanReceive()
	{
		foreach (DropCatchLevelData value in LevelInfoMap.Values)
		{
			if (value.RewardStates == null)
			{
				continue;
			}
			foreach (EDropCatchLevelState rewardState in value.RewardStates)
			{
				if (rewardState == EDropCatchLevelState.Unlock)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int GetFinishLevelCount()
	{
		int num = 0;
		foreach (DropCatchLevelData value in LevelInfoMap.Values)
		{
			if (value.IsAllRewarded)
			{
				num++;
			}
		}
		return num;
	}

	public void OnLevelRewardUpdateNotify(IList<DropCatchLevelInfo> levelInfos)
	{
		if (levelInfos == null || levelInfos.Count == 0)
		{
			return;
		}
		foreach (DropCatchLevelInfo levelInfo in levelInfos)
		{
			UpdateTargetLevelData(levelInfo);
		}
	}

	public void UpdateTargetLevelData(DropCatchLevelInfo info)
	{
		if (info == null)
		{
			return;
		}
		int dropCatchId = info.DropCatchId;
		if (!LevelInfoMap.TryGetValue(dropCatchId, out DropCatchLevelData value))
		{
			value = new DropCatchLevelData();
		}
		if (value == null)
		{
			return;
		}
		value.ConfigId = dropCatchId;
		value.RewardStates = new List<EDropCatchLevelState>();
		foreach (int rewardState in info.RewardStates)
		{
			value.RewardStates.Add((EDropCatchLevelState)rewardState);
		}
		value.UnlockTime = MathUtils.Instance.LongToNumber(info.UnlockTime);
		value.HighestScore = info.Score;
		if (LevelInfoMap.ContainsKey(dropCatchId))
		{
			LevelInfoMap[dropCatchId] = value;
		}
		else
		{
			LevelInfoMap.Add(dropCatchId, value);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetCanReceive();
	}

	protected override bool GetExDataFinishShowState()
	{
		if (LevelInfoMap == null || LevelInfoMap.Count == 0)
		{
			return false;
		}
		foreach (KeyValuePair<int, DropCatchLevelData> item in LevelInfoMap)
		{
			if (!item.Value.IsAllRewarded)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckLevelCompleted(int levelId)
	{
		DropCatchLevelData levelData = GetLevelData(levelId);
		if (levelData == null)
		{
			Log.Instance.Error((ELogModule)324, (ELogAuthor)88, "找不到对应关卡信息", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
			return false;
		}
		return levelData.GetTargetStarState(0) != EDropCatchLevelState.Lock;
	}

	public string? GetLevelUnlockHintText(int configId)
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		DropCatchLevelData levelData = GetLevelData(configId);
		if (levelData == null)
		{
			return null;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double unlockTime = levelData.UnlockTime;
		if (unlockTime > serverTime)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(unlockTime - serverTime);
			if (remainTimeDataFormat.CountDownText != null)
			{
				string multiTextByKey = TextConfig.Instance.GetMultiTextByKey("CoinCatch_LevelUnlockTimer_1");
				if (multiTextByKey != null)
				{
					return StringUtils.Format(multiTextByKey, new string[1] { remainTimeDataFormat.CountDownText });
				}
			}
			return null;
		}
		Nullable dropCatchGameplayById = DropCatchConfig.Instance.GetDropCatchGameplayById(configId);
		if (dropCatchGameplayById.HasValue)
		{
			string multiTextByKey2 = TextConfig.Instance.GetMultiTextByKey("CoinCatch_UnlockLevelCondition_1");
			if (multiTextByKey2 != null)
			{
				string[] array = new string[1];
				DropCatchGameplay value = dropCatchGameplayById.Value;
				array[0] = value.OpenDay.ToString();
				return StringUtils.Format(multiTextByKey2, array);
			}
		}
		return null;
	}
}
