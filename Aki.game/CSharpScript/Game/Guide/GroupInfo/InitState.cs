using CSharpScript.Core.Common;
using CSharpScript.Game.Guide.StepInfo;

namespace CSharpScript.Game.Guide.GroupInfo;

public class InitState : StateBase<GuideGroupInfo, EGuideGroupState>
{
	public InitState(GuideGroupInfo owner, EGuideGroupState state, StateMachine<GuideGroupInfo, EGuideGroupState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnStart()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		base.Owner.BreakExcludeStepIdSet = GuideConfig.Instance.GetBreakExcludeStepIdSetOfGroup(base.Owner.Id);
		base.Owner.StepInfoList.Clear();
		int[] orderedStepIdsOfGroup = GuideConfig.Instance.GetOrderedStepIdsOfGroup(base.Owner.Id, Info.Instance.InputControllerMainType);
		foreach (int stepId in orderedStepIdsOfGroup)
		{
			base.Owner.StepInfoList.Add(new GuideStepInfo(stepId, base.Owner));
		}
		base.Owner.CurrentStepIndex = -1;
		base.Owner.IsFake = false;
		if (base.Owner.FinishPromise != null)
		{
			base.Owner.FinishPromise.SetResult();
			base.Owner.FinishPromise = null;
		}
	}

	protected override void OnEnter(EGuideGroupState? lastState)
	{
		base.Owner.CurrentStepIndex = -1;
		base.Owner.IsFake = false;
	}
}
