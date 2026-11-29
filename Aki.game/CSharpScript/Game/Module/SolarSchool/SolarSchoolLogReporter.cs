using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolLogReporter
{
	public void ReportFavorLevelUp(int roleId, int newLevel)
	{
		SolarSchoolFavorLevelUpLogData logData = new SolarSchoolFavorLevelUpLogData
		{
			i_activity_type = 117,
			i_role_id = roleId,
			i_new_level = newLevel
		};
		Report(logData);
	}

	public void ReportItemGet(int itemId, int count, int itemType)
	{
		SolarSchoolItemGetLogData logData = new SolarSchoolItemGetLogData
		{
			i_activity_type = 117,
			i_item_id = itemId,
			i_count = count,
			i_type = itemType
		};
		Report(logData);
	}

	public void ReportInfluenceJoin(ESolarSchoolInfluence influence)
	{
		SolarSchoolInfluenceJoinLogData logData = new SolarSchoolInfluenceJoinLogData
		{
			i_activity_type = 117,
			i_status = (int)influence
		};
		Report(logData);
	}

	public void ReportImportantAttrSelect(IEnumerable<ESolarSchoolSecondAttr> attrs)
	{
		SolarSchoolImportantAttrSelectLogData solarSchoolImportantAttrSelectLogData = new SolarSchoolImportantAttrSelectLogData
		{
			i_activity_type = 117
		};
		foreach (ESolarSchoolSecondAttr attr in attrs)
		{
			solarSchoolImportantAttrSelectLogData.o_option_ids.Add((int)attr);
		}
		Report(solarSchoolImportantAttrSelectLogData);
	}

	public void ReportStageSettle(ESolarSchoolStageSettleType settleType)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolStageSettleLogData solarSchoolStageSettleLogData = new SolarSchoolStageSettleLogData
		{
			i_activity_type = 117,
			i_type = (int)settleType,
			s_tag = ((settleType == ESolarSchoolStageSettleType.CycleFinish) ? string.Join(",", instance.SelectedEndingIds) : ""),
			s_roles = string.Join(",", instance.FriendData.GetMaxFavorRoleIds()),
			o_attr_info = CreateAttrInfo(),
			i_count = instance.PlayerData.GetFinishedSpecialCount()
		};
		foreach (SolarSchoolExamResult value in instance.PlayerData.GetExamResults().Values)
		{
			solarSchoolStageSettleLogData.o_exam_result.Add(new SolarSchoolExamResultLogData
			{
				i_exam_id = value.ExamId,
				i_score = value.Score
			});
		}
		Report(solarSchoolStageSettleLogData);
	}

	public void ReportQuest(int questId, ESolarSchoolQuestLogResultType resultType)
	{
		SolarSchoolQuestLogData logData = new SolarSchoolQuestLogData
		{
			i_quest_id = questId,
			i_result = (int)resultType
		};
		Report(logData);
	}

	public void ReportQuestNode(int nodeId)
	{
		SolarSchoolQuestNodeLogData logData = new SolarSchoolQuestNodeLogData
		{
			i_node_id = nodeId
		};
		Report(logData);
	}

	public void ReportSkipClick(int flowId)
	{
		SolarSchoolSkipClickLogData logData = new SolarSchoolSkipClickLogData
		{
			i_flow_id = flowId
		};
		Report(logData);
	}

	private SolarSchoolAttrInfoLogData CreateAttrInfo()
	{
		SolarSchoolPlayerData playerData = SolarSchoolGamePlayModel.Instance.PlayerData;
		return new SolarSchoolAttrInfoLogData
		{
			i_heat = playerData.GetAttr(ESolarSchoolSecondAttr.Popularity),
			i_know_score = playerData.GetAttr(ESolarSchoolSecondAttr.Knowledge),
			i_know_level = GetAttrRankTier(ESolarSchoolSecondAttr.Knowledge),
			i_wise_score = playerData.GetAttr(ESolarSchoolSecondAttr.Thinking),
			i_wise_level = GetAttrRankTier(ESolarSchoolSecondAttr.Thinking),
			i_art_score = playerData.GetAttr(ESolarSchoolSecondAttr.Art),
			i_art_level = GetAttrRankTier(ESolarSchoolSecondAttr.Art),
			i_health_score = playerData.GetAttr(ESolarSchoolSecondAttr.Physique),
			i_health_level = GetAttrRankTier(ESolarSchoolSecondAttr.Physique),
			i_emo_score = playerData.GetAttr(ESolarSchoolSecondAttr.Emotion),
			i_emo_level = GetAttrRankTier(ESolarSchoolSecondAttr.Emotion),
			i_money = playerData.GetAttr(ESolarSchoolSecondAttr.Money),
			i_level_a = playerData.GetInfluenceLevel(ESolarSchoolInfluence.StudentCouncil),
			i_level_b = playerData.GetInfluenceLevel(ESolarSchoolInfluence.LeagueOfSocieties)
		};
	}

	private int GetAttrRankTier(ESolarSchoolSecondAttr attr)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Nullable attrConfig = instance.GetAttrConfig(attr);
		if (attrConfig.HasValue)
		{
			return SolarSchoolUtils.CalcAttrRankTier(attrConfig.Value, instance.PlayerData.GetAttr(attr));
		}
		return 0;
	}

	private void Report(SolarSchoolLogData logData)
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.IsInGamePlay)
		{
			logData.i_activity_id = instance.ActivityId;
			logData.i_trace_id = instance.TraceId;
			logData.i_round = instance.CycleCount;
			logData.i_wave = instance.TimeData.DayIndex;
			LogReportController.Instance.LogReport(logData);
		}
	}
}
