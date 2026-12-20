using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward;

public class ActivityMainLineRewardData : ActivityBaseData
{
	private RepeatedField<ConditionTask>? ConditionTasks;

	protected override void PhraseEx(ActivityData data)
	{
		MainlineRewardActivityInfo mainlineRewardActivityInfo = data.MainlineRewardActivityInfo;
		RefreshConditionTasks((mainlineRewardActivityInfo != null) ? mainlineRewardActivityInfo.ConditionTasks : null);
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (ConditionTasks == null)
		{
			return false;
		}
		foreach (ConditionTask conditionTask in ConditionTasks)
		{
			if ((int)conditionTask.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		if (ConditionTasks == null)
		{
			return true;
		}
		foreach (ConditionTask conditionTask in ConditionTasks)
		{
			if ((int)conditionTask.Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public RepeatedField<ConditionTask>? GetConditionTasks()
	{
		return ConditionTasks;
	}

	public void RefreshConditionTasks(RepeatedField<ConditionTask>? newConditionTasks)
	{
		ConditionTasks = newConditionTasks;
		EventSystem.Instance.Emit(EEventName.OnMainLineRewardActivityDataUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}
}
