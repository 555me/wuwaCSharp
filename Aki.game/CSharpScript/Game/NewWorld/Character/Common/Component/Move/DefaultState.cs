using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

internal class DefaultState : FloatingBaseState
{
	public DefaultState(CharacterFloatingComponent owner, EFloatingMovementType state, StateMachine<CharacterFloatingComponent, EFloatingMovementType>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnterInternal()
	{
		base.OnEnterInternal();
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.DetectFloor();
		((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.CheckGround();
	}

	protected override void SetMoveState()
	{
		if (Array.IndexOf(CharacterFloatingComponent.BeHitMoveStateList, ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.StateComp.MoveState) < 0)
		{
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.StateComp.SetMoveState(GetMoveState());
		}
	}

	protected override ECharMoveState GetMoveState()
	{
		return ECharMoveState.Other;
	}

	protected override List<int> GetInStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DefaultMoveModeConfig.MovementTagList;
	}

	protected override List<int> GetBannedStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DefaultMoveModeConfig.BannedMovementTagList;
	}

	protected override List<int> GetMoveConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DefaultMoveModeConfig.MoveTagList;
	}

	protected override List<int> GetStandConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.DefaultMoveModeConfig.StandTagList;
	}

	protected override void OnUpdate(float deltaSeconds)
	{
		if (!CanContinueState())
		{
			_ = CharacterFloatingComponent.Debug;
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Drop);
		}
		else
		{
			base.OnUpdate(deltaSeconds);
		}
	}
}
