using System;
using System.Text;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStatePartPanelVisible : AiStateMachineState
{
	public Nullable PartName;

	public bool Visible;

	public AiStateMachineStatePartPanelVisible(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		PartName = new FName(state.BindPartPanelVisible.PartName);
		Visible = state.BindPartPanelVisible.Visible;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		EventSystem.Instance.Emit(EEventName.OnSetPartStateVisible, ((ObjectBase)Node.Entity).Id, PartName, Visible);
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		if (!Visible)
		{
			BaseDeathComponent component = Node.Entity.GetComponent<BaseDeathComponent>();
			if (component != null && component.IsDead())
			{
				return;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnSetPartStateVisible, ((ObjectBase)Node.Entity).Id, PartName, !Visible);
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
