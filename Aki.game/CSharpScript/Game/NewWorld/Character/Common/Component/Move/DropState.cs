using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

internal class DropState : FloatingBaseState
{
	public DropState(CharacterFloatingComponent owner, EFloatingMovementType state, StateMachine<CharacterFloatingComponent, EFloatingMovementType>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnterInternal()
	{
		base.OnEnterInternal();
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.DetectFloor();
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.CheckGround();
	}

	protected override ECharMoveState GetMoveState()
	{
		return ECharMoveState.Drop;
	}

	protected override bool CanContinueState()
	{
		if (!base.CanContinueState())
		{
			return false;
		}
		CharacterFloatingComponent owner = ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner;
		if (owner != null && !owner.IsOnGround)
		{
			return !owner.IsOnWater;
		}
		return false;
	}

	protected override List<int> GetInStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DropMoveModeConfig.MovementTagList;
	}

	protected override List<int> GetBannedStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DropMoveModeConfig.BannedMovementTagList;
	}

	protected override List<int> GetMoveConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DropMoveModeConfig.MoveTagList;
	}

	protected override List<int> GetStandConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DropMoveModeConfig.StandTagList;
	}

	protected override void OnUpdate(float deltaSeconds)
	{
		if (!CanContinueState())
		{
			_ = CharacterFloatingComponent.Debug;
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Walk);
		}
		else
		{
			base.OnUpdate(deltaSeconds);
		}
	}

	protected override void UpdateActorLocation(float deltaSeconds)
	{
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.UpdateMove(deltaSeconds, ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveDelta);
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.TempVector2.DeepCopy(((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveComp.GravityDirect);
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.TempVector2.MultiplyEqual((double)(((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DropSpeed * deltaSeconds));
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveDelta.AdditionEqual(((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.TempVector2);
		if (!((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveDelta.IsNearlyZero(9.999999747378752E-05))
		{
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveComp.MoveCharacter(((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.MoveDelta, deltaSeconds * 1000f, "CharacterFloatingComponent.Move");
		}
	}

	protected override void PostUpdate()
	{
		if (((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.IsOnGround || ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.IsOnWater)
		{
			_ = CharacterFloatingComponent.Debug;
			if (!((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Floating))
			{
				_ = CharacterFloatingComponent.Debug;
				((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Walk);
			}
		}
	}
}
