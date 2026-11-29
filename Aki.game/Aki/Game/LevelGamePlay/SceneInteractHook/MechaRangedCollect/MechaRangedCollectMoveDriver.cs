using System;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public sealed class MechaRangedCollectMoveDriver(SceneItemActorComponent actor, CreatureDataComponent creatureData, PawnInteractNewComponent? interact, RangedCollectReturnMoveParams moveParams)
{
	private const float NORMALIZE = 0.01f;

	private readonly float CaptureDistanceLimitSquared = moveParams.DistanceLimit * moveParams.DistanceLimit;

	private readonly float CaptureDistanceSquared = moveParams.CaptureDistance * moveParams.CaptureDistance;

	private float CurrentMoveSpeed = moveParams.InitialSpeed;

	private bool? InteractionStateBeforeMove;

	private Action<EMechaRangedCollectMoveResult>? OnMoveFinished;

	private EntityHandle? TargetOwner;

	public bool IsFinished { get; private set; } = true;

	public bool IsMoving { get; private set; }

	public void Tick(float delta)
	{
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMoving)
		{
			return;
		}
		EntityHandle? targetOwner = TargetOwner;
		object obj;
		if (targetOwner == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = targetOwner.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null)
		{
			return;
		}
		Vector actorLocationProxy = characterActorComponent.ActorLocationProxy;
		Vector actorLocationProxy2 = actor.ActorLocationProxy;
		double num = actorLocationProxy.X - actorLocationProxy2.X;
		double num2 = actorLocationProxy.Y - actorLocationProxy2.Y;
		double num3 = actorLocationProxy.Z - actorLocationProxy2.Z;
		double num4 = num * num + num2 * num2 + num3 * num3;
		if (num4 < (double)CaptureDistanceSquared)
		{
			Log.Instance.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 采集物移动到达完成", new ReadOnlySpan<(string, object)>(("DistanceSquared", (object)num4)));
			FinishMove(EMechaRangedCollectMoveResult.Captured);
			return;
		}
		if (num4 > (double)CaptureDistanceLimitSquared)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DistanceSquared", num4);
			buffer[1] = ("DistanceLimitSquared", CaptureDistanceLimitSquared);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 采集物移动超过距离上限,触发保底采集", (ReadOnlySpan<(string, object)>)buffer);
			FinishMove(EMechaRangedCollectMoveResult.ExceededDistanceLimit);
			return;
		}
		if (num4 > 0.009999999776482582)
		{
			double num5 = 1.0 / Math.Sqrt(num4);
			num *= num5;
			num2 *= num5;
			num3 *= num5;
		}
		CurrentMoveSpeed = Math.Min(CurrentMoveSpeed + moveParams.Acceleration * delta * 0.001f, moveParams.MaxSpeed);
		double num6 = Math.Min(CurrentMoveSpeed * delta * 0.001f, Math.Sqrt(num4));
		actor.SetActorLocation(new FVectorDouble(actorLocationProxy2.X + num * num6, actorLocationProxy2.Y + num2 * num6, actorLocationProxy2.Z + num3 * num6));
	}

	public bool Start(EntityHandle targetOwner, Action<EMechaRangedCollectMoveResult>? onFinished)
	{
		if (IsMoving)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MoveFinished", IsFinished);
			buffer[1] = ("Result", false);
			instance.Error((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 采集物移动启动失败,已经在移动中", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		IsFinished = false;
		TargetOwner = targetOwner;
		CurrentMoveSpeed = moveParams.InitialSpeed;
		IsMoving = true;
		InteractionStateBeforeMove = interact?.GetClientCanInteraction();
		interact?.SetInteractionState(canInteraction: false, "机甲远程采集物移动时关闭交互组件");
		OnMoveFinished = onFinished;
		return true;
	}

	public void Stop()
	{
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		IsMoving = false;
		IsFinished = true;
		TargetOwner = null;
		CurrentMoveSpeed = moveParams.InitialSpeed;
		RestoreInteractionState("机甲远程采集物停止移动时恢复交互组件");
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", creatureData.GetPbDataId());
		buffer[1] = ("Location", creatureData.GetPbLocation());
		instance.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] 停止采集物移动并还原位置", (ReadOnlySpan<(string, object)>)buffer);
		actor.SetActorLocation(creatureData.GetPbLocation());
		OnMoveFinished = null;
	}

	private void FinishMove(EMechaRangedCollectMoveResult result)
	{
		IsMoving = false;
		IsFinished = true;
		TargetOwner = null;
		Action<EMechaRangedCollectMoveResult>? onMoveFinished = OnMoveFinished;
		OnMoveFinished = null;
		RestoreInteractionState("机甲远程采集物移动结束时恢复交互组件");
		onMoveFinished?.Invoke(result);
	}

	private void RestoreInteractionState(string reason)
	{
		if (InteractionStateBeforeMove.HasValue)
		{
			interact?.SetInteractionState(InteractionStateBeforeMove.Value, reason);
			InteractionStateBeforeMove = null;
		}
	}
}
