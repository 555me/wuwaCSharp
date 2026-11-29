using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

public class ActivityRedNameMonsterData : ActivityBaseData
{
	private enum ERedNameMonsterStorageKey
	{
		BossUnlockedSeen = 1
	}

	private readonly HashSet<int> ClearedLevelPlayIds = new HashSet<int>();

	private const int CacheUnread = 0;

	private const int CacheRead = 1;

	private const int CacheSectionOffset = 10000000;

	private static int GetLocalCacheKey(ERedNameMonsterStorageKey section, int entityId = 0)
	{
		return (int)section * 10000000 + entityId;
	}

	protected override bool GetExDataFinishShowState()
	{
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return HasContentRedDot();
	}

	public override bool GetExternalButtonRedPointState()
	{
		return GetExternalNewActivityRedDotState();
	}

	public void Start()
	{
		SyncClearedLevelPlays();
	}

	public void Stop()
	{
	}

	public void SyncClearedLevelPlays()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			SyncClearedLevelPlay(current.PlayId);
		}
		foreach (RedNameBoss item2 in RedNameMonsterConfig.Instance.GetAllBossConfig())
		{
			RedNameBoss current2 = item2;
			SyncClearedLevelPlay(current2.PlayId);
		}
	}

	private void SyncClearedLevelPlay(int levelPlayId)
	{
		if (RedNameMonsterUtil.IsLevelPlayPassed(levelPlayId))
		{
			ClearedLevelPlayIds.Add(levelPlayId);
		}
	}

	public bool IsLevelPlayCleared(int levelPlayId)
	{
		if (!ClearedLevelPlayIds.Contains(levelPlayId))
		{
			SyncClearedLevelPlay(levelPlayId);
		}
		return ClearedLevelPlayIds.Contains(levelPlayId);
	}

	public bool MarkLevelPlayCleared(int levelPlayId)
	{
		if (!RedNameMonsterConfig.Instance.IsRedNameLevelPlay(levelPlayId))
		{
			return false;
		}
		return ClearedLevelPlayIds.Add(levelPlayId);
	}

	public bool MarkBossInstanceCleared(int instanceId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable bossConfigByInstanceId = RedNameMonsterConfig.Instance.GetBossConfigByInstanceId(instanceId);
		if (bossConfigByInstanceId.HasValue)
		{
			RedNameBoss value = bossConfigByInstanceId.Value;
			return MarkLevelPlayCleared(value.PlayId);
		}
		return false;
	}

	public int GetClearedMonsterCount()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (RedNameMonster item in RedNameMonsterConfig.Instance.GetAllMonsterConfig())
		{
			RedNameMonster current = item;
			if (IsLevelPlayCleared(current.PlayId))
			{
				num++;
			}
		}
		return num;
	}

	private bool GetExternalNewActivityRedDotState()
	{
		if (!CheckIfInShowTime() || IsHiddenByConfig() || !IsUnLock())
		{
			return false;
		}
		return GetIfFirstOpen();
	}

	public bool HasNewBossUnlockedRedDot(int bossId)
	{
		if (bossId <= 0 || !RedNameMonsterUtil.IsBossUnlocked(bossId))
		{
			return false;
		}
		return GetBossUnlockedSeenState(bossId) == 0;
	}

	public bool HasAnyNewBossUnlockedRedDot()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (RedNameBoss item in RedNameMonsterConfig.Instance.GetAllBossConfig())
		{
			RedNameBoss current = item;
			if (HasNewBossUnlockedRedDot(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public int GetBossUnlockedSeenState(int bossId)
	{
		int localCacheKey = GetLocalCacheKey(ERedNameMonsterStorageKey.BossUnlockedSeen, bossId);
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, localCacheKey);
	}

	public void SetBossUnlockedSeen(int bossId, bool enable)
	{
		if (bossId > 0 && RedNameMonsterUtil.IsBossUnlocked(bossId))
		{
			int num = (enable ? 1 : 0);
			if (GetBossUnlockedSeenState(bossId) != num)
			{
				int localCacheKey = GetLocalCacheKey(ERedNameMonsterStorageKey.BossUnlockedSeen, bossId);
				ActivityModel.Instance.SaveActivityDataByKey(Id, localCacheKey, num);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			}
		}
	}

	public bool HasContentRedDot()
	{
		if (IsUnLock())
		{
			return HasAnyNewBossUnlockedRedDot();
		}
		return false;
	}

	public void GetMonsterclearCount(int configId)
	{
	}

	public void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> varInfos)
	{
	}
}
