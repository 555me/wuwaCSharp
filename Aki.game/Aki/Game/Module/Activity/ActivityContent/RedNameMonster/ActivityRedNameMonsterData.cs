using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.Module.Activity.ActivityContent.RedNameMonster;

public class ActivityRedNameMonsterData : ActivityBaseData
{
	private enum ERedNameMonsterStorageKey
	{
		BossUnlockedSeen = 1,
		ActivityUnlockSeen
	}

	private const int CacheUnread = 0;

	private const int CacheRead = 1;

	private const int CacheSectionOffset = 10000000;

	private static int GetLocalCacheKey(ERedNameMonsterStorageKey section, int entityId = 0)
	{
		return (int)section * 10000000 + entityId;
	}

	protected override bool GetExDataFinishShowState()
	{
		return RedNameMonsterUtil.IsAllChecked();
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!CheckIfInShowTime() || IsHiddenByConfig())
		{
			return false;
		}
		return HasContentRedDot();
	}

	public override bool GetExternalButtonRedPointState()
	{
		if (!CheckIfInShowTime() || !IsUnLock())
		{
			return false;
		}
		if (!GetIfFirstOpen())
		{
			return HasContentRedDot();
		}
		return true;
	}

	public bool HasActivityUnlockRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		return GetActivityUnlockSeenState() == 0;
	}

	private int GetActivityUnlockSeenState()
	{
		int localCacheKey = GetLocalCacheKey(ERedNameMonsterStorageKey.ActivityUnlockSeen);
		return ActivityModel.Instance.GetActivityCacheDataByKey(Id, 0, localCacheKey);
	}

	public void SetActivityUnlockSeen()
	{
		if (IsUnLock() && GetActivityUnlockSeenState() != 1)
		{
			int localCacheKey = GetLocalCacheKey(ERedNameMonsterStorageKey.ActivityUnlockSeen);
			ActivityModel.Instance.SaveActivityDataByKey(Id, localCacheKey, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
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
		if (!HasActivityUnlockRedDot())
		{
			return HasAnyNewBossUnlockedRedDot();
		}
		return true;
	}

	public void GetMonsterclearCount(int configId)
	{
	}

	public void OnReceivePlayerVar(IReadOnlyDictionary<string, VarDefinePb> varInfos)
	{
	}
}
