using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.States;

public class RbIdleState : RbBaseMoveState
{
	public RbBlockIdlePbState? Info;

	public RbIdleState(RbBlockComponent owner)
		: base(owner)
	{
	}

	public override void Enter(OneOf<RbBlockIdlePbState, RbJumpMovement, RbRollMovement> info)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if (!RollBlockDefind.isRbBlockIdleState(info))
		{
			Log.Instance.Error((ELogModule)304, (ELogAuthor)32, "RbIdleState Enter without IdleState info", default(ReadOnlySpan<(string, object)>));
			return;
		}
		StateName = ERollBlockMoveState.Idle;
		Info = info.AsT1;
		Owner.AvailableInputDirs = new List<RbGridDirection>();
		Vector val = Vector.Create();
		val.FromConfigVector((IVector)(object)Info.Position);
		Rotator rotation = Rotator.Create(Info.Rotation.Y, Info.Rotation.Z, Info.Rotation.X);
		Owner.SetActorLocationAndRotation(val, rotation);
		IsFinishedInternal = true;
	}
}
