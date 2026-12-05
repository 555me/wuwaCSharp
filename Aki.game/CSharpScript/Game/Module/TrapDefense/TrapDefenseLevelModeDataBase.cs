using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.TrapDefense;

public abstract class TrapDefenseLevelModeDataBase : ITrapDefenseLevelModeData<TrapDefenseLevelModeDataBase>
{
	public readonly List<TrapDefenseLevelData> LevelDataList = new List<TrapDefenseLevelData>();

	public int ActivityId { get; set; }

	protected abstract void Init();

	public static T Create<T>(int activityId) where T : TrapDefenseLevelModeDataBase, new()
	{
		T val = new T();
		val.ActivityId = activityId;
		val.Init();
		val.InitLocalData();
		return val;
	}

	public virtual void InitLocalData()
	{
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.TrapDefenseLevelReachOpenTime, (EClientStorageSystemIdType)88);
	}

	public void SaveCacheReachOpenTimeLevels()
	{
	}

	public TrapDefenseLevelData AddLevelConfig(TrapDefenseActivity config)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseLevelData trapDefenseLevelData = TrapDefenseLevelData.Create(config);
		LevelDataList.Add(trapDefenseLevelData);
		return trapDefenseLevelData;
	}

	public void SortLevelDataList()
	{
		LevelDataList.Sort((TrapDefenseLevelData a, TrapDefenseLevelData b) =>
		{
			int nextId = a.Config.NextId;
			int nextId2 = b.Config.NextId;
			if (nextId == nextId2)
			{
				return a.Id - b.Id;
			}
			if (nextId == 0)
			{
				return 1;
			}
			return (nextId2 == 0) ? (-1) : (nextId - nextId2);
		});
		for (int num = 0; num < LevelDataList.Count; num++)
		{
			LevelDataList[num].SetPosition(num + 1);
		}
	}

	public (int, int) GetModeStarProgress()
	{
		return (GetModeAllGetStarNum(), GetModeTotalStar());
	}

	public int GetModeAllGetStarNum()
	{
		int num = 0;
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			num += levelData.ReachTargetIndexList.Count;
		}
		return num;
	}

	public int GetModeTotalStar()
	{
		int num = 0;
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			num += levelData.Config.StarRatingConditionsLength;
		}
		return num;
	}

	public TrapDefenseLevelData GetNextChallengeData()
	{
		int num = LevelDataList.FindIndex((TrapDefenseLevelData data) => !data.IsUnlock);
		if (num < 0)
		{
			if (LevelDataList.Count <= 0)
			{
				return null;
			}
			return LevelDataList[LevelDataList.Count - 1];
		}
		if (num != 0)
		{
			return LevelDataList[num - 1];
		}
		return LevelDataList[0];
	}

	public bool RedDotLevelReachOpenTime()
	{
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)88) as ServerStorageSet;
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			if (!serverStorageSet.Has(levelData.Id) && levelData.IsReachOpenTimeIgnoreZero())
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLevelReachOpenTimeRedDotState(TrapDefenseLevelData data)
	{
		if (!GetLevelReachOpenTimeRedDotState(data))
		{
			return false;
		}
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)88) as ServerStorageSet).Add(data.Id);
		EventSystem.Instance.Emit(GetLevelReachOpenTimeRedDotEventName(), data.Id);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
		return true;
	}

	public bool GetLevelReachOpenTimeRedDotState(TrapDefenseLevelData data)
	{
		if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)88) as ServerStorageSet).Has(data.Id))
		{
			return data.IsReachOpenTimeIgnoreZero();
		}
		return false;
	}

	protected virtual EEventName GetLevelReachOpenTimeRedDotEventName()
	{
		return EEventName.RedDotUpdateTrapDefenseLevelModeLevelReachOpenTime;
	}
}
