using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRougeModeData : TrapDefenseLevelModeDataBase, ITrapDefenseLevelModeData<TrapDefenseRougeModeData>
{
	public List<TrapDefenseBdData> BdDataList = new List<TrapDefenseBdData>();

	public List<TrapDefenseBdData> BdDataListIgnoreZero = new List<TrapDefenseBdData>();

	public Dictionary<int, TrapDefenseBdData> BdDataMap = new Dictionary<int, TrapDefenseBdData>();

	public Dictionary<int, TrapDefenseBdBuffData> BdBuffDataMap = new Dictionary<int, TrapDefenseBdBuffData>();

	public List<TrapDefenseBdBuffData> BdBuffDataList = new List<TrapDefenseBdBuffData>();

	public TrapDefenseBdBuffData? LastGetBdBuffData;

	public bool IsCheckBdProgress;

	protected override void Init()
	{
		InitBdData();
	}

	private void InitBdData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrapDefenseBd allBd in TrapDefenseConfig.Instance.GetAllBdList())
		{
			TrapDefenseBdData trapDefenseBdData = TrapDefenseBdData.Create(allBd);
			BdDataList.Add(trapDefenseBdData);
			BdDataMap.Add(trapDefenseBdData.Id, trapDefenseBdData);
			foreach (TrapDefenseBdBuffData bdBuffData in trapDefenseBdData.BdBuffDataList)
			{
				BdBuffDataMap.Add(bdBuffData.Id, bdBuffData);
				BdBuffDataList.Add(bdBuffData);
			}
			if (!trapDefenseBdData.IsZeroBdType())
			{
				BdDataListIgnoreZero.Add(trapDefenseBdData);
			}
		}
		BdDataList.Sort((TrapDefenseBdData a, TrapDefenseBdData b) => a.Id - b.Id);
		BdDataListIgnoreZero.Sort((TrapDefenseBdData a, TrapDefenseBdData b) => a.Id - b.Id);
	}

	public override void InitLocalData()
	{
		base.InitLocalData();
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.TrapDefenseRougeModeOpen, (EClientStorageSystemIdType)89);
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.TrapDefenseRougeModeOpenSub, (EClientStorageSystemIdType)90);
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.TrapDefenseBdBuffUnlock, (EClientStorageSystemIdType)94);
	}

	public void SaveCacheUnlockBdBuffs()
	{
	}

	public List<TrapDefenseBdData> GetBdDataListIsActive()
	{
		List<TrapDefenseBdData> list = new List<TrapDefenseBdData>();
		foreach (TrapDefenseBdData bdData in BdDataList)
		{
			if (bdData.IsActive())
			{
				list.Add(bdData);
			}
		}
		return list;
	}

	public void SetLastGetBdBuffData(TrapDefenseBdBuffData buff)
	{
		LastGetBdBuffData = buff;
	}

	public void SetIsCheckBdProgress(bool isCheck)
	{
		IsCheckBdProgress = isCheck;
	}

	public int GetEndlessPassedMaxWaveTimes()
	{
		int num = 0;
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			if (levelData.IsEndless && levelData.MaxFinishWaveTimes > num)
			{
				num = levelData.MaxFinishWaveTimes;
			}
		}
		return num;
	}

	public double GetUnlockTime()
	{
		double num = double.PositiveInfinity;
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			num = Math.Min(num, levelData.UnlockTime);
		}
		return num;
	}

	public double GetUnlockRemainTime()
	{
		double unlockTime = GetUnlockTime();
		if (unlockTime == 0.0)
		{
			return 0.0;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return Math.Max(0.0, unlockTime - serverTime);
	}

	public bool CanEnterRougeMode()
	{
		if (!ModeIsOpen())
		{
			return false;
		}
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			if (levelData.IsUnlockCondition)
			{
				return true;
			}
		}
		return false;
	}

	public bool ModeIsOpen()
	{
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			if (levelData.IsReachOpenTime())
			{
				return true;
			}
		}
		return false;
	}

	public bool RedDotModeOpen()
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)89) as ServerStorageBoolean;
		bool? flag = serverStorageBoolean.Get();
		if (flag.HasValue)
		{
			return flag.Value;
		}
		if (ModeIsOpen())
		{
			serverStorageBoolean.Set(true);
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)90) as ServerStorageBoolean).Set(true);
			return true;
		}
		return false;
	}

	public bool CheckModeOpenRedDotState()
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)89) as ServerStorageBoolean;
		if (serverStorageBoolean.Get() != true)
		{
			return false;
		}
		serverStorageBoolean.Set(false);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseRougeModeOpen);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
		return true;
	}

	protected override EEventName GetLevelReachOpenTimeRedDotEventName()
	{
		return EEventName.RedDotUpdateTrapDefenseRougeModeLevelReachOpenTime;
	}

	public bool RedDotNewUnlockBdBuff()
	{
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)94) as ServerStorageSet;
		foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
		{
			if (bdBuffData.IsUnlock && !serverStorageSet.Has(bdBuffData.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckBdBuffUnlockRedDotState(TrapDefenseBdBuffData data)
	{
		if (!GetBdBuffNewTagState(data))
		{
			return false;
		}
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)94) as ServerStorageSet).Add(data.Id);
		EventSystem.Instance.Emit(EEventName.RedDotUpdateTrapDefenseBdBuffNewUnlock);
		ActivityTrapDefenseController.Instance?.RefreshActivityRedDot();
		return true;
	}

	public bool GetBdBuffNewTagState(TrapDefenseBdBuffData data)
	{
		if (!data.IsUnlock)
		{
			return false;
		}
		if (TrapDefenseModel.Instance.ViewModelBdSum.IsInstance)
		{
			return false;
		}
		return !(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)94) as ServerStorageSet).Has(data.Id);
	}

	public bool IsShowRougeModeTipsToActivity()
	{
		if ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)89) as ServerStorageBoolean).Get() != true)
		{
			return false;
		}
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)90) as ServerStorageBoolean).Get() == true;
	}

	public bool CheckModeOpenSubState()
	{
		if ((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)89) as ServerStorageBoolean).Get() != true)
		{
			return false;
		}
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)90) as ServerStorageBoolean).Set(false);
		int activityId = TrapDefenseModel.Instance.GetActivityId();
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, activityId);
		return true;
	}

	public int GetUnlockBdBuffSum()
	{
		int num = 0;
		foreach (TrapDefenseBdBuffData bdBuffData in BdBuffDataList)
		{
			if (bdBuffData.IsUnlock)
			{
				num++;
			}
		}
		return num;
	}

	public void CheckBdBuffGetUpdate(int id, int lv)
	{
		if (BdBuffDataMap.TryGetValue(id, out TrapDefenseBdBuffData value))
		{
			value.SetActive(active: true);
			value.SetLevel(lv);
			if (value.IsStrengthenFinish())
			{
				TrapDefenseModel.Instance?.OpenViewBdBuffStrengthen(id);
			}
			else
			{
				TrapDefenseModel.Instance?.OpenViewBdBuffNewGet(id);
			}
		}
	}
}
