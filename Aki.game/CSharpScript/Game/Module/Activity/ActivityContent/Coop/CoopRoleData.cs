using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopRoleData
{
	public int RoleId;

	public string IconPath = "";

	public int CurRoleLevel;

	public int CurRewardLevel;

	public long MaxLevelTimeStamp;

	public Dictionary<int, CoopLevelData> CoopLevelDataDict = new Dictionary<int, CoopLevelData>();

	public bool IsUnLock
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Invalid comparison between Unknown and I4
			Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(RoleId);
			if (!coopRoleConfigByRoleId.HasValue)
			{
				return false;
			}
			QuestNewModel instance = QuestNewModel.Instance;
			if (instance == null)
			{
				return true;
			}
			CoopRole value = coopRoleConfigByRoleId.Value;
			return (int)instance.GetQuestState(value.UnlockQuestId) > 0;
		}
	}

	public bool IsMaxLevel => CurRoleLevel >= MaxCoopLevel;

	public int MaxCoopLevel => CoopLevelDataDict.Count;

	public ECoopLvUpShowType LevelUpViewShowType
	{
		get
		{
			if (MaxCoopLevel == 1)
			{
				return ECoopLvUpShowType.OneLevel;
			}
			return ECoopLvUpShowType.FiveLevel;
		}
	}

	public CoopRoleData(int roleId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		RoleId = roleId;
		Nullable coopRoleConfigByRoleId = CoopConfig.Instance.GetCoopRoleConfigByRoleId(roleId);
		CoopRole value = coopRoleConfigByRoleId.Value;
		IconPath = value.RoleHeadIcon;
	}

	public bool IsAllCoopLevelFinish()
	{
		foreach (CoopLevelData value in CoopLevelDataDict.Values)
		{
			if (value.State != ECoopLevelStatus.Done)
			{
				return false;
			}
		}
		return true;
	}

	public List<CoopLevelData> GetCoopLevelDataList()
	{
		return new List<CoopLevelData>(CoopLevelDataDict.Values);
	}

	public void UpdateCurLevel(int coopLevel, int rewardLevel)
	{
		CurRoleLevel = coopLevel;
		CurRewardLevel = rewardLevel;
		UpdateAllCoopLevelDataState();
	}

	public void SetMaxLevelTimeStamp(long timeStamp)
	{
		MaxLevelTimeStamp = timeStamp;
	}

	public void UpdateAllCoopLevelDataState()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		foreach (CoopLevelData value2 in CoopLevelDataDict.Values)
		{
			if (value2.Level == CurRoleLevel + 1)
			{
				CoopRoleLevel value = CoopConfig.Instance.GetCoopConfigById(value2.LevelId).Value;
				int activityId = value.ActivityId;
				if (!(ActivityModel.Instance?.GetActivityById(activityId) is CoopActivityData coopActivityData))
				{
					value2.State = ECoopLevelStatus.Lock;
				}
				else
				{
					value2.State = ((coopActivityData != null && coopActivityData.IsLevelPreComplete(value2.LevelId)) ? ECoopLevelStatus.Doing : ECoopLevelStatus.Lock);
				}
			}
			else if (value2.Level > CurRoleLevel)
			{
				value2.State = ECoopLevelStatus.Lock;
			}
			else if (value2.Level <= CurRoleLevel && value2.Level > CurRewardLevel)
			{
				value2.State = ECoopLevelStatus.Reward;
			}
			else if (value2.Level <= CurRoleLevel && value2.Level <= CurRewardLevel)
			{
				value2.State = ECoopLevelStatus.Done;
			}
			else
			{
				value2.State = ECoopLevelStatus.Lock;
			}
		}
	}
}
