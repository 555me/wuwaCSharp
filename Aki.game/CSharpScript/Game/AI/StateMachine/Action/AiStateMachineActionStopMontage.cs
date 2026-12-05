using System.Text;
using CSharpScript.Core.Utils.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.Action;

public class AiStateMachineActionStopMontage : AiStateMachineAction
{
	private float BlendOutTime;

	public AiStateMachineActionStopMontage(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.Action action)
		: base(stateMachineNode, action)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.Action action)
	{
		BlendOutTime = action.ActionStopMontage.BlendOutTime / 1000f;
		return true;
	}

	public override void DoAction(long? contextId = null)
	{
		if (Node.SkillComponent?.CurrentSkill != null || ((StateMachineCommon<AiStateMachineGroup, string>)(object)Node).Owner.CheckAnyMontageTaskRunning(Node.RootNode))
		{
			return;
		}
		BaseTagComponent? tagComponent = Node.TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			return;
		}
		BaseTagComponent? tagComponent2 = Node.TagComponent;
		if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			return;
		}
		BaseTagComponent? tagComponent3 = Node.TagComponent;
		if (tagComponent3 == null || !tagComponent3.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.受击.被抓取"]))
		{
			UAnimInstance? mainAnimInstance = Node.AnimationComponent.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.Montage_Stop(BlendOutTime, (UAnimMontage)null);
			}
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
