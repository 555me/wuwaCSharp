using System;
using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateBoneVisible : AiStateMachineState
{
	private Nullable BoneName;

	private bool Visible;

	public AiStateMachineStateBoneVisible(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		BoneName = new FName(state.BindBoneVisible.BoneName);
		Visible = state.BindBoneVisible.Visible;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Node.AnimationComponent.HideBone(BoneName.Value, !Visible, sync: false);
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!Node.TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			Node.AnimationComponent.HideBone(BoneName.Value, Visible, sync: false);
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
