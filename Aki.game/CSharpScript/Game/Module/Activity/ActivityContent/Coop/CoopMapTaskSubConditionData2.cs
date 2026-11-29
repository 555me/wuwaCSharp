using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopMapTaskSubConditionData2 : CoopSubConditionDataBase
{
	public bool IsTask4Done;

	public CoopMapTaskSubConditionData2(int id, ECoopSubConditionType taskType)
		: base(id, taskType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(id);
		if (coopTaskConfigById.HasValue)
		{
			CoopTaskConfig value = coopTaskConfigById.Value;
			Title = value.TaskTitle4 ?? "";
		}
	}

	public override bool IsShowJumpBtn()
	{
		return true;
	}

	public override bool IsTaskDone()
	{
		return IsTask4Done;
	}

	public override void RefreshData(CoopTaskCompleteInfo data)
	{
		IsTask4Done = data.LevelPlay2Done;
	}

	public override void OnJumpClick()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable coopTaskConfigById = CoopConfig.Instance.GetCoopTaskConfigById(Id);
		if (!coopTaskConfigById.HasValue)
		{
			return;
		}
		CoopTaskConfig value = coopTaskConfigById.Value;
		if (value.LevelId2 != 0)
		{
			value = coopTaskConfigById.Value;
			if (value.TraceMarkId4 != 0)
			{
				value = coopTaskConfigById.Value;
				int levelId = value.LevelId2;
				value = coopTaskConfigById.Value;
				JumpMapMark(levelId, value.TraceMarkId4);
			}
		}
	}
}
