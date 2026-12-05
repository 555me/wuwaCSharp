using System;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.States;

[OverrideFunctionRoot]
public class RbBaseMoveState
{
	protected RbBlockComponent? Owner;

	public readonly bool NeedUpdate;

	public ERollBlockMoveState StateName = ERollBlockMoveState.Idle;

	protected bool IsFinishedInternal;

	public virtual bool NeedUpdateInternal => false;

	public RbBaseMoveState(RbBlockComponent owner)
	{
		Owner = owner;
		NeedUpdate = NeedUpdateInternal;
		IsFinishedInternal = false;
	}

	public virtual void Enter(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> info)
	{
	}

	public virtual void Exit()
	{
	}

	[OverrideFunction]
	public virtual void Update(float delta)
	{
	}

	public bool IsFinished()
	{
		return IsFinishedInternal;
	}

	protected void NotifyServerMovementFinish()
	{
		RollBlockMovementFinishRequest val = RollBlockMovementFinishRequest.Create();
		val.IncId = Owner.IncId.Value;
		val.EntityId = Owner.CreatureDataId;
		Net.Instance.Call((ERequestMessageId)25774, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
	}
}
