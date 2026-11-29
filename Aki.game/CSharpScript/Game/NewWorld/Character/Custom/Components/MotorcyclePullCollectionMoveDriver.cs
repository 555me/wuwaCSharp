using System;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Custom.Components;

public sealed class MotorcyclePullCollectionMoveDriver(SceneItemActorComponent actor, CreatureDataComponent creatureData, PawnInteractNewComponent? interact, Func<bool> withProgressGetter, MotorcyclePullCollectionMoveParams moveParams)
{
	private const float NORMALIZE = 0.01f;

	private readonly float CaptureDistanceSquared = moveParams.CaptureDistance * moveParams.CaptureDistance;

	private readonly float CaptureDistanceLimitSquared = moveParams.CaptureDistanceLimit * moveParams.CaptureDistanceLimit;

	private float CurrentMoveSpeed = moveParams.MoveSpeed;

	private bool MoveEnabled;

	private float MovePassedTime;

	private bool MoveFinished = true;

	private Action? OnMoveFinished;

	public bool IsFinished => MoveFinished;

	public void Tick(float delta)
	{
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		if (!MoveEnabled)
		{
			return;
		}
		if (!withProgressGetter())
		{
			MovePassedTime += delta;
			if (MovePassedTime > moveParams.NoProgressMoveDuration)
			{
				MoveEnabled = false;
				MoveFinished = true;
				MovePassedTime = 0f;
			}
			return;
		}
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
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
		if (num4 < (double)CaptureDistanceSquared || num4 > (double)CaptureDistanceLimitSquared)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("DistanceSquared", num4);
			buffer[1] = ("ExceededDistanceLimit", num4 > (double)CaptureDistanceLimitSquared);
			instance.Info((ELogModule)76, (ELogAuthor)80, "摩托车拉取采集物被捕获", (ReadOnlySpan<(string, object)>)buffer);
			MoveEnabled = false;
			MoveFinished = true;
			OnMoveFinished?.Invoke();
			OnMoveFinished = null;
			LevelGeneralCommons.ChangeToDestroyState(creatureData.GetPbDataId());
		}
		else
		{
			if (num4 > 0.009999999776482582)
			{
				double num5 = 1.0 / Math.Sqrt(num4);
				num *= num5;
				num2 *= num5;
				num3 *= num5;
			}
			CurrentMoveSpeed = Math.Min(CurrentMoveSpeed + moveParams.MoveAcceleration, moveParams.MoveMaxSpeed);
			float num6 = CurrentMoveSpeed * delta * 0.001f;
			actor.SetActorLocation(new FVectorDouble(actorLocationProxy2.X + num * (double)num6, actorLocationProxy2.Y + num2 * (double)num6, actorLocationProxy2.Z + num3 * (double)num6));
		}
	}

	public bool Start(Action? onFinished)
	{
		if (MoveEnabled)
		{
			Log.Instance.Error((ELogModule)76, (ELogAuthor)80, "钩锁点已经在拉取中或已拉取完成", new ReadOnlySpan<(string, object)>(("MoveFinished", (object)MoveFinished)));
			return false;
		}
		MoveFinished = false;
		MovePassedTime = 0f;
		CurrentMoveSpeed = moveParams.MoveSpeed;
		MoveEnabled = true;
		interact?.SetInteractionState(canInteraction: false, "摩托车采集物移动时关闭交互组件");
		OnMoveFinished = onFinished;
		return true;
	}

	public void Stop()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		MoveEnabled = false;
		MoveFinished = true;
		MovePassedTime = 0f;
		CurrentMoveSpeed = moveParams.MoveSpeed;
		interact?.SetInteractionState(canInteraction: true, "摩托车采集物停止移动打开交互组件");
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("EntityConfigId", creatureData.GetPbDataId());
		buffer[1] = ("Location", creatureData.GetPbLocation());
		instance.Info((ELogModule)76, (ELogAuthor)80, "停止拉取采集物并还原位置", (ReadOnlySpan<(string, object)>)buffer);
		actor.SetActorLocation(creatureData.GetPbLocation());
		OnMoveFinished = null;
	}
}
