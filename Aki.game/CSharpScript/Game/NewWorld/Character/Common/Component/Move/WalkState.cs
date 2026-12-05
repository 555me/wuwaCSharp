using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

internal class WalkState : FloatingBaseState
{
	public WalkState(CharacterFloatingComponent owner, EFloatingMovementType state, StateMachine<CharacterFloatingComponent, EFloatingMovementType>? stateMachine = null)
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
		return ECharMoveState.FloatingGround;
	}

	protected override List<int> GetInStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.WalkMoveModeConfig.MovementTagList;
	}

	protected override List<int> GetBannedStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.WalkMoveModeConfig.BannedMovementTagList;
	}

	protected override List<int> GetMoveConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.WalkMoveModeConfig.MoveTagList;
	}

	protected override List<int> GetStandConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.WalkMoveModeConfig.StandTagList;
	}

	protected override void OnUpdate(float deltaSeconds)
	{
		if (!CanContinueState())
		{
			_ = CharacterFloatingComponent.Debug;
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Floating);
		}
		else
		{
			base.OnUpdate(deltaSeconds);
		}
	}

	protected override void PostUpdate()
	{
		CharacterFloatingComponent owner = ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner;
		if (owner != null && !owner.IsOnGround && !owner.IsOnWater)
		{
			_ = CharacterFloatingComponent.Debug;
			((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).StateMachine.Switch(EFloatingMovementType.Drop);
		}
	}
}
