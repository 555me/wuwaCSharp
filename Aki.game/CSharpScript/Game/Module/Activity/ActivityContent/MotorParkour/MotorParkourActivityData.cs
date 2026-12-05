using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourActivityData : ActivityBaseData
{
	private readonly Dictionary<int, MotorParkourLevelData> MotorParkourLevelMap = new Dictionary<int, MotorParkourLevelData>();

	private readonly List<MotorParkourLevelData> LevelDataList = new List<MotorParkourLevelData>();

	protected override void OnInit(ActivityData data)
	{
		InitMotorParkourLevel();
	}

	protected override void PhraseEx(ActivityData data)
	{
		MotorParkourActivityInfo motorParkourActivityInfo = data.MotorParkourActivityInfo;
		if (motorParkourActivityInfo != null)
		{
			UpdateMotorParkourLevelList((IReadOnlyList<MotorParkourLevelInfo>)motorParkourActivityInfo.MotorParkourLevelInfos);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		foreach (MotorParkourLevelData levelData in LevelDataList)
		{
			if (levelData.HasLevelRedDot || levelData.HasRewardRedDot)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (MotorParkourLevelData levelData in LevelDataList)
		{
			if (!levelData.IsFinished)
			{
				return false;
			}
		}
		return true;
	}

	private void InitMotorParkourLevel()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorParkour item in MotorParkourConfig.Instance.GetMotorParkourLevelByActivityId(Id))
		{
			MotorParkour current = item;
			MotorParkourLevelData motorParkourLevelData = new MotorParkourLevelData(current);
			MotorParkourLevelMap.Add(current.Id, motorParkourLevelData);
			LevelDataList.Add(motorParkourLevelData);
		}
		LevelDataList.Sort((MotorParkourLevelData a, MotorParkourLevelData b) => a.Id - b.Id);
		for (int num = 1; num < LevelDataList.Count; num++)
		{
			LevelDataList[num].PreMotorParkourLevelData = LevelDataList[num - 1];
		}
	}

	public void UpdateMotorParkourLevelList(IReadOnlyList<MotorParkourLevelInfo> infoList)
	{
		foreach (MotorParkourLevelInfo info in infoList)
		{
			int motorParkourId = info.MotorParkourId;
			if (!MotorParkourLevelMap.TryGetValue(motorParkourId, out MotorParkourLevelData value))
			{
				return;
			}
			value.UpdateTaskStatus((IReadOnlyList<MotorParkourRewardState>)info.RewardStates);
			value.UnlockTime = info.UnlockTime;
			value.BestRecordTime = info.BestPassTime;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool UpdateMotorParkourLevelBestRecordTime(int levelId, int time)
	{
		MotorParkourLevelData levelDataById = GetLevelDataById(levelId);
		if (time <= levelDataById.BestRecordTime || levelDataById.BestRecordTime == 0)
		{
			levelDataById.BestRecordTime = time;
			return true;
		}
		return false;
	}

	public MotorParkourLevelData GetSelectedLevelData()
	{
		int num = -1;
		int num2 = -1;
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			MotorParkourLevelData motorParkourLevelData = LevelDataList[i];
			if (motorParkourLevelData.HasRewardRedDot)
			{
				return motorParkourLevelData;
			}
			if (motorParkourLevelData.IsUnLock && !motorParkourLevelData.IsPass && num == -1)
			{
				num = i;
			}
			if (!motorParkourLevelData.IsUnLock && num2 == -1)
			{
				num2 = i;
			}
		}
		if (num != -1)
		{
			return LevelDataList[num];
		}
		if (num2 > 0)
		{
			return LevelDataList[num2 - 1];
		}
		return LevelDataList[LevelDataList.Count - 1];
	}

	public MotorParkourLevelData GetSelectedLevelDataInRewardView()
	{
		int num = -1;
		for (int i = 0; i < LevelDataList.Count; i++)
		{
			MotorParkourLevelData motorParkourLevelData = LevelDataList[i];
			if (motorParkourLevelData.HasRewardRedDot)
			{
				return motorParkourLevelData;
			}
			if (num == -1 && !motorParkourLevelData.IsFinished)
			{
				num = i;
			}
		}
		if (num != -1)
		{
			return LevelDataList[num];
		}
		return LevelDataList[0];
	}

	public bool RewardHasRedDot()
	{
		foreach (MotorParkourLevelData levelData in LevelDataList)
		{
			if (levelData.HasRewardRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public List<MotorParkourLevelData> GetLevelDataList()
	{
		return LevelDataList;
	}

	public MotorParkourLevelData GetLevelDataById(int levelId)
	{
		MotorParkourLevelMap.TryGetValue(levelId, out MotorParkourLevelData value);
		return value;
	}

	public int GetAllTaskNum()
	{
		int num = 0;
		foreach (MotorParkourLevelData levelData in LevelDataList)
		{
			num += levelData.AllTaskNum;
		}
		return num;
	}

	public int GetFinishedTaskNum()
	{
		int num = 0;
		foreach (MotorParkourLevelData levelData in LevelDataList)
		{
			num += levelData.FinishedTaskNum;
		}
		return num;
	}
}
