namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class CharacterGaitComponent : EntityComponent
{
	private const int STOP_SPEED = 5;

	private CharacterActorComponent? ActorComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		if (ActorComp != null && MoveComp != null)
		{
			return UnifiedStateComponent != null;
		}
		return false;
	}

	protected override void OnTick(float delta)
	{
		if (ActorComp.IsAutonomousProxy)
		{
			ECharMoveState moveState = UnifiedStateComponent.MoveState;
			ECharPositionState positionState = UnifiedStateComponent.PositionState;
			if (!MoveComp.HasMoveInput)
			{
				UpdateMoveReleasing(positionState, moveState);
			}
		}
	}

	protected void UpdateMoveReleasing(ECharPositionState positionState, ECharMoveState moveState)
	{
		if (positionState != ECharPositionState.Ground)
		{
			return;
		}
		switch (moveState)
		{
		case ECharMoveState.WalkStop:
		case ECharMoveState.RunStop:
		case ECharMoveState.SprintStop:
			if (MoveComp.Speed < 5f)
			{
				UnifiedStateComponent.SetMoveState(ECharMoveState.Other);
			}
			break;
		default:
			if (MoveComp.Speed > 5f)
			{
				SetRunStop();
			}
			break;
		}
	}

	protected void SetRunStop()
	{
		switch (UnifiedStateComponent.MoveState)
		{
		case ECharMoveState.Walk:
			UnifiedStateComponent.SetMoveState(ECharMoveState.WalkStop);
			break;
		case ECharMoveState.Run:
		case ECharMoveState.Sprint:
		case ECharMoveState.Dodge:
		case ECharMoveState.LandRoll:
			if (MoveComp.Speed < MoveComp.MovementData.FaceDirection.Standing.SprintSpeed - 150f)
			{
				UnifiedStateComponent.SetMoveState(ECharMoveState.RunStop);
			}
			else
			{
				UnifiedStateComponent.SetMoveState(ECharMoveState.SprintStop);
			}
			break;
		case ECharMoveState.WalkStop:
		case ECharMoveState.RunStop:
		case ECharMoveState.SprintStop:
			break;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterGaitComponent characterGaitComponent = (CharacterGaitComponent)(object)componentTemplate;
		if (characterGaitComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterGaitComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterGaitComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		return true;
	}
}
