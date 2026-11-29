using System;
using System.Text;
using Aki.Config;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateAiHateConfig : AiStateMachineState
{
	private int ConfigId;

	private int? LastConfigId;

	public AiStateMachineStateAiHateConfig(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state)
		: base(stateMachineNode, state)
	{
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		ConfigId = state.BindAiHateConfig.ConfigId;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		AiHateList aiHateList = Node.AiController.AiHateList;
		int? lastConfigId;
		if (aiHateList == null)
		{
			lastConfigId = null;
		}
		else
		{
			Nullable aiHate = aiHateList.AiHate;
			if (!aiHate.HasValue)
			{
				lastConfigId = null;
			}
			else
			{
				AiHate valueOrDefault = aiHate.GetValueOrDefault();
				lastConfigId = valueOrDefault.Id;
			}
		}
		LastConfigId = lastConfigId;
		if (ConfigId != 0)
		{
			Node.AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHate(ConfigId);
		}
		else
		{
			Node.AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHateByController(Node.AiController, null);
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		if (LastConfigId.HasValue)
		{
			Node.AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHate(LastConfigId.Value);
		}
		else
		{
			Node.AiController.AiHateList.AiHate = AiConfig.Instance.LoadAiHateByController(Node.AiController, null);
		}
		LastConfigId = null;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
