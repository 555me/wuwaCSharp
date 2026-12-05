using System;
using System.Text;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateDeathMontageByTag(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	public int[] MontageTagIds = Array.Empty<int>();

	public string[] MontageTagNames = Array.Empty<string>();

	public string[] TagMontageNames = Array.Empty<string>();

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		MontageTagIds = state.BindDeathMontageByTag.MontageTagIds ?? Array.Empty<int>();
		MontageTagNames = state.BindDeathMontageByTag.MontageTagNames ?? Array.Empty<string>();
		TagMontageNames = state.BindDeathMontageByTag.TagMontageNames ?? Array.Empty<string>();
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		BaseDeathComponent deathComponent = Node.DeathComponent;
		if (deathComponent == null)
		{
			return;
		}
		if (MontageTagIds.Length != MontageTagNames.Length || MontageTagIds.Length != TagMontageNames.Length)
		{
			CombatLog instance = CombatLog.Instance;
			Entity? entity = Node.Entity;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("MontageTagIds长度", MontageTagIds.Length);
			buffer[1] = ("MontageTagNames长度", MontageTagNames.Length);
			buffer[2] = ("TagMontageNames长度", TagMontageNames.Length);
			instance.Error(CombatLog.EDebugModule.StateMachineNew, entity, "[AiStateMachineStateDeathMontageByTag]死亡动画_标签中配置数组长度不一致", buffer);
		}
		else if (MontageTagIds.Length != 0)
		{
			for (int i = 0; i < MontageTagIds.Length; i++)
			{
				deathComponent.RegisterTagDeathMontage(MontageTagIds[i], MontageTagNames[i], TagMontageNames[i]);
			}
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		if (MontageTagIds.Length != 0)
		{
			for (int i = 0; i < MontageTagIds.Length; i++)
			{
				Node.DeathComponent?.UnregisterTagDeathMontage(MontageTagIds[i], TagMontageNames[i]);
			}
		}
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
