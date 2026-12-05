using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopPreTaskSubConditionData : CoopSubConditionDataBase
{
	public int CoopPreQuestId;

	public CoopPreTaskSubConditionData(int id, ECoopSubConditionType taskType)
		: base(id, taskType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(id);
		if (coopTaskConfigById.HasValue)
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			CoopPreQuestId = value.CoopPreQuest;
			Title = "Coop_Role_Condition_Task";
		}
	}

	public override bool IsTaskDone()
	{
		if (CoopPreQuestId == 0)
		{
			return false;
		}
		return QuestNewModel.Instance.CheckQuestFinished(CoopPreQuestId);
	}
}
