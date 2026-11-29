using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class ActivitySpringManorTaskData
{
	public int Id;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public int Current;

	public int Target;

	public int Sort;

	public void Refresh(ConditionTask taskData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Status = TaskStateResolver.ConditionState[taskData.Status];
		Current = taskData.Current;
		Target = taskData.Target;
		if (Id != taskData.Id)
		{
			Nullable rewardTaskConfigById = SpringManorConfig.Instance.GetRewardTaskConfigById(taskData.Id);
			int sort;
			if (!rewardTaskConfigById.HasValue)
			{
				sort = 1;
			}
			else
			{
				SpringFestivalReward valueOrDefault = rewardTaskConfigById.GetValueOrDefault();
				sort = valueOrDefault.Sort;
			}
			Sort = sort;
		}
		Id = taskData.Id;
	}
}
