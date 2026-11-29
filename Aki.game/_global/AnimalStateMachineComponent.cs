using System;
using AkiClient.Game.Aki.Character.NPC.Animal;
using UnrealEngine;

public class AnimalStateMachineComponent : EntityComponent
{
	private int ConfigId;

	private CharacterAnimationComponent? AnimComp;

	private IBPI_AnimalEcological_C? EcologicalInterface;

	private StateMachine<Entity, EAnimalPerformState>? StateMachine;

	private readonly EAnimalPerformState StartState;

	private bool Initialize;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		StateMachine = new StateMachine<Entity, EAnimalPerformState>(((EntityComponent)this).Entity, (Action<EAnimalPerformState, EAnimalPerformState>)OnSwitchState);
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		ConfigId = component.GetPbDataId();
		AnimComp = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		UAnimInstance val = AnimComp?.MainAnimInstance;
		if (!(val is IBPI_AnimalEcological_C ecologicalInterface))
		{
			return true;
		}
		EcologicalInterface = ecologicalInterface;
		if (!UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASEANIMAL) && !UKuroStaticLibrary.IsObjectClassByName((UObject)(object)val, CharacterNameDefines.Instance.ABP_BASERUNANIMAL))
		{
			return true;
		}
		EntityArgs<IBPI_AnimalEcological_C> val2 = new EntityArgs<IBPI_AnimalEcological_C>(EcologicalInterface);
		StateMachine.AddState<AnimalPerformBornState>(EAnimalPerformState.Born, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformStandState>(EAnimalPerformState.Stand, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformIdleState>(EAnimalPerformState.Idle, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformInteractState>(EAnimalPerformState.Interact, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformUnderAttackState>(EAnimalPerformState.UnderAttack, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformAlertState>(EAnimalPerformState.Alert, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformTakeOffState>(EAnimalPerformState.TakeOff, (IEntityArgs)(object)val2);
		StateMachine.AddState<AnimalPerformSystemUiState>(EAnimalPerformState.SystemUi, (IEntityArgs)(object)val2);
		return true;
	}

	protected override void OnActivate()
	{
		StartStateMachine();
	}

	protected override void OnTick(float delta)
	{
		if (Initialize)
		{
			StateMachine.Update(delta);
		}
	}

	protected override bool OnEnd()
	{
		Initialize = false;
		StateMachine.Destroy();
		return true;
	}

	private void OnSwitchState(EAnimalPerformState oldState, EAnimalPerformState newState)
	{
	}

	public void StartStateMachine()
	{
		StateMachine.Start(StartState);
		Initialize = true;
	}

	public EAnimalEcologicalState CurrentState()
	{
		return GetUeState(StateMachine.CurrentState.Value);
	}

	public void SwitchState(EAnimalPerformState state)
	{
		if (Initialize)
		{
			StateMachine.Switch(state);
		}
	}

	public float GetWaitTime()
	{
		return (StateMachine.GetState(StateMachine.CurrentState.Value) as AnimalPerformStateBase)?.GetActionTime() ?? 0f;
	}

	public AnimalPerformStateBase? GetState(EAnimalPerformState state)
	{
		if (!Initialize)
		{
			return null;
		}
		return StateMachine.GetState(state) as AnimalPerformStateBase;
	}

	public AnimalPerformStateBase? GetCurrentState()
	{
		if (!Initialize)
		{
			return null;
		}
		return GetState(StateMachine.CurrentState.Value);
	}

	public static string GetStateName(EAnimalPerformState state)
	{
		return state switch
		{
			EAnimalPerformState.Born => "None", 
			EAnimalPerformState.Stand => "None", 
			EAnimalPerformState.Idle => "空闲", 
			EAnimalPerformState.Interact => "交互", 
			EAnimalPerformState.Alert => "警觉", 
			EAnimalPerformState.UnderAttack => "受击", 
			EAnimalPerformState.TakeOff => "起飞", 
			EAnimalPerformState.SystemUi => "系统UI", 
			_ => "None", 
		};
	}

	public static EAnimalEcologicalState GetUeState(EAnimalPerformState state)
	{
		return state switch
		{
			EAnimalPerformState.Born => EAnimalEcologicalState.None, 
			EAnimalPerformState.Stand => EAnimalEcologicalState.None, 
			EAnimalPerformState.Idle => EAnimalEcologicalState.空闲, 
			EAnimalPerformState.Interact => EAnimalEcologicalState.交互, 
			EAnimalPerformState.Alert => EAnimalEcologicalState.警觉, 
			EAnimalPerformState.UnderAttack => EAnimalEcologicalState.受击, 
			EAnimalPerformState.TakeOff => EAnimalEcologicalState.起飞, 
			EAnimalPerformState.SystemUi => EAnimalEcologicalState.系统UI, 
			_ => EAnimalEcologicalState.None, 
		};
	}

	public static EAnimalPerformState GetTsState(EAnimalEcologicalState state)
	{
		return state switch
		{
			EAnimalEcologicalState.None => EAnimalPerformState.Stand, 
			EAnimalEcologicalState.空闲 => EAnimalPerformState.Idle, 
			EAnimalEcologicalState.警觉 => EAnimalPerformState.Alert, 
			EAnimalEcologicalState.受击 => EAnimalPerformState.UnderAttack, 
			EAnimalEcologicalState.起飞 => EAnimalPerformState.TakeOff, 
			EAnimalEcologicalState.交互 => EAnimalPerformState.Interact, 
			EAnimalEcologicalState.系统UI => EAnimalPerformState.SystemUi, 
			_ => EAnimalPerformState.Stand, 
		};
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		AnimalStateMachineComponent animalStateMachineComponent = (AnimalStateMachineComponent)(object)componentTemplate;
		ConfigId = animalStateMachineComponent.ConfigId;
		if (animalStateMachineComponent.AnimComp == null)
		{
			AnimComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimComp), "AnimComp"))
		{
			return false;
		}
		if (animalStateMachineComponent.EcologicalInterface == null)
		{
			EcologicalInterface = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EcologicalInterface), "EcologicalInterface"))
		{
			return false;
		}
		if (animalStateMachineComponent.StateMachine == null)
		{
			StateMachine = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateMachine), "StateMachine"))
		{
			return false;
		}
		Initialize = animalStateMachineComponent.Initialize;
		return true;
	}
}
