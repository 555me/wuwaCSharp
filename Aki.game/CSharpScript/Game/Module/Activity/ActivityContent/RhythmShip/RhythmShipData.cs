using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

public class RhythmShipData : ActivityBaseData
{
	public int CurrentRole;

	public List<int> RoleUnlockList = new List<int>();

	public Dictionary<int, ConditionTask> TaskInfoMap = new Dictionary<int, ConditionTask>();

	public Dictionary<int, ConditionTask> LimitTaskInfoMap = new Dictionary<int, ConditionTask>();

	public Dictionary<int, RhythmSubLevelPb> SubLevelInfoMap = new Dictionary<int, RhythmSubLevelPb>();

	public Dictionary<int, long> PlanetOpenTime = new Dictionary<int, long>();

	public RhythmRedDotPb? RedDotInfo;

	public List<RhythmPlayerRankingInfo>? FriendLevelRatingInfoList;

	public List<RhythmPlayerRankingSubLevelInfo>? SelfLevelRatingInfoList;

	public List<int> TaskTabList = new List<int>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Invalid comparison between Unknown and I4
		RhythmActivityPb rhythmActivityPb = data.RhythmActivityPb;
		CurrentRole = ((rhythmActivityPb != null) ? rhythmActivityPb.RhythmRoleId : 0);
		RhythmActivityPb rhythmActivityPb2 = data.RhythmActivityPb;
		RepeatedField<RhythmShipPlanetPb> val = ((rhythmActivityPb2 != null) ? rhythmActivityPb2.RhythmShipPlanetPb : null);
		if (val != null)
		{
			foreach (RhythmShipPlanetPb item in val)
			{
				InitPlanetInfo(item);
			}
		}
		List<int> rhythmShipPlanetIdListByType = RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType(1, Id);
		List<int> rhythmShipPlanetIdListByType2 = RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType(3, Id);
		List<int> list = new List<int>(rhythmShipPlanetIdListByType);
		list.AddRange(rhythmShipPlanetIdListByType2);
		foreach (int item2 in list)
		{
			foreach (int item3 in RhythmShipConfig.Instance.GetRhythmShipLevelIdListByPlanet(item2))
			{
				List<int> value = RhythmShipConfig.Instance.GetRhythmShipSubLevelIdByLevelId(item3) ?? new List<int>();
				RhythmShipModel.Instance.LevelSubLevelInfoMap[item3] = value;
			}
		}
		RhythmActivityPb rhythmActivityPb3 = data.RhythmActivityPb;
		RepeatedField<RhythmTaskPb> val2 = ((rhythmActivityPb3 != null) ? rhythmActivityPb3.RhythmTask : null);
		if (val2 != null)
		{
			foreach (RhythmTaskPb item4 in val2)
			{
				if ((int)item4.TaskType == 0)
				{
					foreach (ConditionTask item5 in item4.Task)
					{
						TaskInfoMap[item5.Id] = item5;
					}
				}
				if ((int)item4.TaskType != 1)
				{
					continue;
				}
				foreach (ConditionTask item6 in item4.Task)
				{
					LimitTaskInfoMap[item6.Id] = item6;
				}
			}
		}
		RhythmActivityPb rhythmActivityPb4 = data.RhythmActivityPb;
		RoleUnlockList = new List<int>((IEnumerable<int>)(((rhythmActivityPb4 != null) ? rhythmActivityPb4.UnlockedRole : null) ?? new RepeatedField<int>()));
		RhythmActivityPb rhythmActivityPb5 = data.RhythmActivityPb;
		RedDotInfo = ((rhythmActivityPb5 != null) ? rhythmActivityPb5.RedDot : null) ?? RhythmRedDotPb.Create();
		InitTaskTabList();
	}

	private void InitPlanetInfo(RhythmShipPlanetPb planetInfo)
	{
		foreach (RhythmShipLevelPb item in planetInfo.RhythmShipLevelPb)
		{
			foreach (RhythmSubLevelPb item2 in item.RhythmSubLevelPb)
			{
				SubLevelInfoMap[item2.SubLevelId] = item2;
			}
		}
		PlanetOpenTime[planetInfo.PlanetId] = planetInfo.OpenTime;
	}

	private void InitTaskTabList()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		TaskTabList = new List<int>();
		foreach (int item in RhythmShipConfig.Instance.GetRhythmShipTaskIdByTypeAndActivityId(0, RhythmShipModel.Instance.ActivityId))
		{
			Nullable rhythmShipTaskById = RhythmShipConfig.Instance.GetRhythmShipTaskById(item);
			int? num;
			if (!rhythmShipTaskById.HasValue)
			{
				num = null;
			}
			else
			{
				RhythmTask valueOrDefault = rhythmShipTaskById.GetValueOrDefault();
				num = valueOrDefault.TaskTab;
			}
			int? num2 = num;
			if (num2.HasValue && !TaskTabList.Contains(num2.Value))
			{
				TaskTabList.Add(num2.Value);
			}
		}
	}

	public bool GetCanTaskGetReward(int type)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, ConditionTask> item in (type == 0) ? TaskInfoMap : LimitTaskInfoMap)
		{
			if ((int)item.Value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetGotoRhythmShipBtnRedDotActive()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnLock())
		{
			return false;
		}
		foreach (KeyValuePair<int, List<int>> item in RhythmShipModel.Instance.LevelSubLevelInfoMap)
		{
			int key = item.Key;
			List<int> value = item.Value;
			Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(key);
			RhythmShipConfig instance = RhythmShipConfig.Instance;
			RhythmShipLevel value2 = rhythmShipLevelById.Value;
			RhythmShipPlanet value3 = instance.GetRhythmShipPlanetById(value2.Planet).Value;
			if (value3.Type == 2)
			{
				continue;
			}
			foreach (int item2 in value)
			{
				if (RhythmShipModel.Instance.GetSubLevelRedDotActive(item2))
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetGotoRhythmShipBtnRedDotActive() && !GetCanTaskGetReward(0))
		{
			return GetCanTaskGetReward(1);
		}
		return true;
	}

	public int GetRecommendQuestId()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipActivity = RhythmShipConfig.Instance.GetRhythmShipActivity(Id);
		int? num;
		if (!rhythmShipActivity.HasValue)
		{
			num = null;
		}
		else
		{
			RhythmActivity valueOrDefault = rhythmShipActivity.GetValueOrDefault();
			num = valueOrDefault.RecommendQuestId;
		}
		int? num2 = num;
		if (!num2.HasValue || num2.Value == 0)
		{
			return 0;
		}
		return num2.Value;
	}

	public bool IsRecommendQuestFinish()
	{
		int recommendQuestId = GetRecommendQuestId();
		if (recommendQuestId == 0)
		{
			return true;
		}
		return QuestNewModel.Instance.CheckQuestFinished(recommendQuestId);
	}

	public string GetRecommendQuestIdTips()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipActivity = RhythmShipConfig.Instance.GetRhythmShipActivity(Id);
		object obj;
		if (!rhythmShipActivity.HasValue)
		{
			obj = null;
		}
		else
		{
			RhythmActivity valueOrDefault = rhythmShipActivity.GetValueOrDefault();
			obj = valueOrDefault.RecommendQuestTips;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Invalid comparison between Unknown and I4
		if (CheckIfInLimitTime())
		{
			foreach (KeyValuePair<int, ConditionTask> item in LimitTaskInfoMap)
			{
				if ((int)item.Value.Status != 2)
				{
					return false;
				}
			}
		}
		foreach (KeyValuePair<int, ConditionTask> item2 in TaskInfoMap)
		{
			if ((int)item2.Value.Status != 2)
			{
				return false;
			}
		}
		return true;
	}
}
