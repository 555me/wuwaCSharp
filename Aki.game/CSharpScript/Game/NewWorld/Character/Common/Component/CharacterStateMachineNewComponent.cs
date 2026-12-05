using System;
using Aki.Protocol;
using CSharpScript.Game.AI.StateMachine;
using CSharpScript.Game.Utils.CombatStateMachine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterStateMachineNewComponent : EntityComponent, IStaticVariableResetter
{
	public string StateMachineName = "";

	public CombatStateMachineDefine.Fsm.StateMachineGroup? StateMachineJsonObject;

	public AiStateMachineGroup? StateMachineGroup;

	public static bool EventDrivenOn;

	public override bool NeedInitInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	static CharacterStateMachineNewComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override void OnTick(float delta)
	{
		StateMachineGroup.OnTick(delta);
	}

	protected override bool OnInit()
	{
		StateMachineGroup = new AiStateMachineGroup(this);
		return true;
	}

	protected override void OnActivate()
	{
		StateMachineGroup.OnActivate();
	}

	protected override bool OnEnd()
	{
		StateMachineGroup?.Clear();
		StateMachineGroup = null;
		return true;
	}

	public void OnControl()
	{
		StateMachineGroup.OnControl();
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ChangeStateNotify(Entity? entity, ChangeStateNotify data, CombatCommon? combatCommon = null)
	{
		long messageId = combatCommon.MessageId;
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.HandleSwitch(data.FsmId, data.FromState, data.ToState, messageId);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void ChangeStateConfirmNotify(Entity? entity, ChangeStateConfirmNotify data, CombatCommon? combatCommon = null)
	{
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.HandleChangeStateConfirm(data.FsmId, data.State);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void FsmResetNotify(Entity? entity, FsmResetNotify data, CombatCommon? combatCommon = null)
	{
		long messageId = combatCommon.MessageId;
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.ResetStateMachine(data.EntityFsmComponentPb, messageId);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void FsmBlackboardNotify(Entity? entity, FsmBlackboardNotify data, CombatCommon? combatCommon = null)
	{
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.HandleBlackboard(data);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void FsmCustomBlackboardNotify(Entity? entity, FsmCustomBlackboardNotify data, CombatCommon? combatCommon = null)
	{
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.HandleCustomBlackboard(data);
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void FsmMontageDurationNotify(Entity? entity, FsmMontageDurationNotify data, CombatCommon? combatCommon = null)
	{
		((entity != null) ? entity.GetComponent<CharacterStateMachineNewComponent>() : null)?.StateMachineGroup.SetMontagePredictEndParams(data.MontageHashCode, data.DurationTime);
	}

	public static void CreateStaticDefaultValue()
	{
		EventDrivenOn = true;
	}

	public static void ResetStaticDefaultValue()
	{
		EventDrivenOn = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterStateMachineNewComponent characterStateMachineNewComponent = (CharacterStateMachineNewComponent)(object)componentTemplate;
		StateMachineName = characterStateMachineNewComponent.StateMachineName;
		if (characterStateMachineNewComponent.StateMachineJsonObject == null)
		{
			StateMachineJsonObject = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateMachineJsonObject), "StateMachineJsonObject"))
		{
			return false;
		}
		if (characterStateMachineNewComponent.StateMachineGroup == null)
		{
			StateMachineGroup = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateMachineGroup), "StateMachineGroup"))
		{
			return false;
		}
		return true;
	}
}
