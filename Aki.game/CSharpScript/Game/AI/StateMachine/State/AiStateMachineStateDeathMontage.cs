using System.Text;
using AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateDeathMontage(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	public EMonsterDeathType DeathType;

	public string MontageName = "";

	public int Handle = -1;

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		BaseDeathComponent deathComponent = Node.DeathComponent;
		if (deathComponent != null)
		{
			switch (DeathType)
			{
			case EMonsterDeathType.水中死亡:
				Handle = deathComponent.ReplaceDeathMontage(ECharacterDeathMontageType.DieInWater, MontageName);
				break;
			case EMonsterDeathType.空中死亡:
				Handle = deathComponent.ReplaceDeathMontage(ECharacterDeathMontageType.DieInAir, MontageName);
				break;
			default:
				Handle = deathComponent.ReplaceDeathMontage(ECharacterDeathMontageType.Die, MontageName);
				break;
			}
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		Node.DeathComponent?.ResetDeathMontage(Handle);
		Handle = -1;
	}

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		DeathType = (EMonsterDeathType)state.BindDeathMontage.DeathType;
		MontageName = state.BindDeathMontage.MontageName;
		return true;
	}

	public override void ToString(StringBuilder outBuilder, int depth = 0)
	{
		AiStateMachineHelper.AppendDepthSpace(outBuilder, depth);
	}
}
