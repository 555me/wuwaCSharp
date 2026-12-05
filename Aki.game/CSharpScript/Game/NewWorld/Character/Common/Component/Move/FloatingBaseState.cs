using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

internal class FloatingBaseState : StateBase<CharacterFloatingComponent, EFloatingMovementType>
{
	protected bool? IsMoved;

	public FloatingBaseState(CharacterFloatingComponent owner, EFloatingMovementType state, StateMachine<CharacterFloatingComponent, EFloatingMovementType>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EFloatingMovementType? lastState)
	{
		base.OnEnter(lastState);
		OnEnterInternal();
	}

	protected override void OnReEnter()
	{
		base.OnReEnter();
		OnEnterInternal();
	}

	public override bool CanReEnter()
	{
		return true;
	}

	protected virtual bool CanContinueState()
	{
		return !base.Owner.TagComp.HasAnyTag(GetBannedStateConfigTagList());
	}

	public override bool CanChangeFrom(EFloatingMovementType fromState)
	{
		if (!base.CanChangeFrom(fromState))
		{
			return false;
		}
		return CanContinueState();
	}

	protected virtual void OnEnterInternal()
	{
		base.Owner.FloatingMoveType = base.State;
		SetMoveState();
		AddTagList();
		_ = CharacterFloatingComponent.Debug;
	}

	protected virtual void SetMoveState()
	{
		base.Owner.StateComp.SetMoveState(GetMoveState());
	}

	protected virtual ECharMoveState GetMoveState()
	{
		return ECharMoveState.Other;
	}

	protected override void OnUpdate(float deltaSeconds)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		base.OnUpdate(deltaSeconds);
		if (base.Owner.AnimComp.GetAnimInstance().HasKuroRootMotionAnim())
		{
			CharacterFloatingComponent owner = base.Owner;
			FVector val = base.Owner.ActorComp.ActorVelocity;
			owner.SpeedInternal = val.Size();
			base.Owner.FloatingMoveMixInternal = 0f;
			Vector moveDelta = base.Owner.MoveDelta;
			val = base.Owner.MoveComp.CharacterMovement.AnimRootMotionVelocity;
			FVectorDouble val2 = FVectorDouble.op_Implicit(ref val);
			moveDelta.DeepCopy(ref val2);
			base.Owner.MoveDelta.MultiplyEqual((double)deltaSeconds);
			base.Owner.CloseToGround(deltaSeconds);
			if (!base.Owner.MoveDelta.IsNearlyZero(9.999999747378752E-05))
			{
				base.Owner.MoveComp.MoveCharacter(base.Owner.MoveDelta, deltaSeconds, "CharacterFloatingComponent.Move");
			}
			UpdateMovementTagList(!base.Owner.MoveDelta.IsNearlyZero(9.999999747378752E-05));
			base.Owner.DetectFloor();
			base.Owner.CheckGround();
			base.Owner.ClearCacheInputDirect();
		}
		else if (base.Owner.TagComp.HasAnyTag(base.Owner.Config.ForbidRotationTagList))
		{
			base.Owner.SpeedInternal = 0f;
			base.Owner.FloatingMoveMixInternal = 0f;
			UpdateMovementTagList(isMove: false);
			base.Owner.DetectFloor();
			base.Owner.CheckGround();
			base.Owner.ClearCacheInputDirect();
		}
		else
		{
			base.Owner.UpdateSpeed(deltaSeconds);
			UpdateActorRotation(deltaSeconds);
			UpdateActorLocation(deltaSeconds);
			UpdateMovementTagList(!base.Owner.MoveDelta.IsNearlyZero(9.999999747378752E-05));
			base.Owner.DetectFloor();
			base.Owner.CheckGround();
			PostUpdate();
		}
	}

	protected virtual void PostUpdate()
	{
	}

	protected override void OnExit(EFloatingMovementType nextState)
	{
		base.OnExit(nextState);
		OnExitInternal();
	}

	protected void OnExitInternal()
	{
		RemoveTagList();
		RemoveMovementTagList();
	}

	protected virtual List<int> GetInStateConfigTagList()
	{
		return CharacterFloatingComponent.EmptyArray;
	}

	protected virtual List<int> GetBannedStateConfigTagList()
	{
		return CharacterFloatingComponent.EmptyArray;
	}

	protected virtual List<int> GetMoveConfigTagList()
	{
		return CharacterFloatingComponent.EmptyArray;
	}

	protected virtual List<int> GetStandConfigTagList()
	{
		return CharacterFloatingComponent.EmptyArray;
	}

	protected void UpdateActorRotation(float deltaSeconds)
	{
	}

	protected virtual void UpdateActorLocation(float deltaSeconds)
	{
		base.Owner.UpdateMove(deltaSeconds, base.Owner.MoveDelta);
		base.Owner.CloseToGround(deltaSeconds);
		if (!base.Owner.MoveDelta.IsNearlyZero(9.999999747378752E-05))
		{
			base.Owner.MoveComp.MoveCharacter(base.Owner.MoveDelta, deltaSeconds * 1000f, "CharacterFloatingComponent.Move");
		}
	}

	protected void AddTagList()
	{
		List<int> inStateConfigTagList = GetInStateConfigTagList();
		if (inStateConfigTagList.Count <= 0)
		{
			return;
		}
		foreach (int item in inStateConfigTagList)
		{
			base.Owner.TagComp.AddTag(item);
		}
	}

	protected void RemoveTagList()
	{
		List<int> inStateConfigTagList = GetInStateConfigTagList();
		if (inStateConfigTagList.Count <= 0)
		{
			return;
		}
		foreach (int item in inStateConfigTagList)
		{
			base.Owner.TagComp.RemoveTag(item);
		}
	}

	private void UpdateMovementTagList(bool isMove)
	{
		if (base.Owner.TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]))
		{
			RemoveMovementTagList();
		}
		else if (IsMoved != isMove)
		{
			IsMoved = isMove;
			UpdateMoveTagList(isMove);
			UpdateStandTagList(!isMove);
		}
	}

	private void RemoveMovementTagList()
	{
		UpdateMoveTagList(isAdd: false);
		UpdateStandTagList(isAdd: false);
		IsMoved = null;
	}

	private void UpdateMoveTagList(bool isAdd)
	{
		List<int> moveConfigTagList = GetMoveConfigTagList();
		if (moveConfigTagList.Count <= 0)
		{
			return;
		}
		foreach (int item in moveConfigTagList)
		{
			if (isAdd)
			{
				base.Owner.TagComp.AddTag(item);
			}
			else
			{
				base.Owner.TagComp.RemoveTag(item);
			}
		}
	}

	private void UpdateStandTagList(bool isAdd)
	{
		List<int> standConfigTagList = GetStandConfigTagList();
		if (standConfigTagList.Count <= 0)
		{
			return;
		}
		foreach (int item in standConfigTagList)
		{
			if (isAdd)
			{
				base.Owner.TagComp.AddTag(item);
			}
			else
			{
				base.Owner.TagComp.RemoveTag(item);
			}
		}
	}
}
