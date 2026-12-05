using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

internal class FloatingState : FloatingBaseState
{
	public FloatingState(CharacterFloatingComponent owner, EFloatingMovementType state, StateMachine<CharacterFloatingComponent, EFloatingMovementType>? stateMachine = null)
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
		return ECharMoveState.Floating;
	}

	protected override List<int> GetInStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.FloatingMoveModeConfig.MovementTagList;
	}

	protected override List<int> GetBannedStateConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.FloatingMoveModeConfig.BannedMovementTagList;
	}

	protected override List<int> GetMoveConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.FloatingMoveModeConfig.MoveTagList;
	}

	protected override List<int> GetStandConfigTagList()
	{
		return ((StateBase<CharacterFloatingComponent, EFloatingMovementType>)(object)this).Owner.Config.FloatingMoveModeConfig.StandTagList;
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
