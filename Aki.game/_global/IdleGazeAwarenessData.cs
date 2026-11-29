using System;
using System.Diagnostics;
using UnrealEngine;

internal sealed class IdleGazeAwarenessData
{
	public int EntityId;

	public float AwarenessAngle;

	public float AwarenessDistance;

	public float AwarenessHeight;

	public float PlayerGazeAngle;

	public bool EnableDebugDraw;

	public float TotalPlayerGazeTime;

	public Vector TempVector1 = Vector.Create();

	public Vector TempVector2 = Vector.Create();

	public Vector TempVector3 = Vector.Create();

	public IdleGazeAwarenessData(int entityId, float awarenessAngle, float awarenessDistance, float awarenessHeight, float playerGazeAngle, bool enableDebugDraw)
	{
		EntityId = entityId;
		AwarenessAngle = awarenessAngle;
		AwarenessDistance = awarenessDistance;
		AwarenessHeight = awarenessHeight;
		PlayerGazeAngle = playerGazeAngle;
		EnableDebugDraw = enableDebugDraw;
		TotalPlayerGazeTime = 0f;
	}

	public void Reset()
	{
		TotalPlayerGazeTime = 0f;
	}

	public bool GazeAwarenessCheck()
	{
		Entity val = EntitySystem.Instance.Get(EntityId);
		BaseActorComponent baseActorComponent = ((val != null) ? val.GetComponent<BaseActorComponent>() : null);
		if (baseActorComponent == null || !((EntityComponent)baseActorComponent).Valid)
		{
			return false;
		}
		WorldEntity? worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		CharacterActorComponent characterActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		TempVector1.DeepCopy(baseActorComponent.ActorLocationProxy);
		TempVector2.DeepCopy(characterActorComponent.ActorLocationProxy);
		TempVector1.Subtraction(TempVector2, TempVector3);
		if (TempVector3.SizeSquared2D() > (double)(AwarenessDistance * AwarenessDistance))
		{
			return false;
		}
		if (Math.Abs(TempVector3.Z) > (double)AwarenessHeight)
		{
			return false;
		}
		TempVector1.DeepCopy(baseActorComponent.ActorForwardProxy);
		if (Math.Abs(GetYawAngleDelta(TempVector1, TempVector3)) > AwarenessAngle * 0.5f)
		{
			return false;
		}
		TempVector2.DeepCopy(characterActorComponent.ActorForwardProxy);
		if (Math.Abs(GetYawAngleDelta(TempVector2, TempVector3)) > PlayerGazeAngle * 0.5f)
		{
			return false;
		}
		return true;
	}

	[Conditional("DEBUG")]
	public void DebugDraw()
	{
	}

	[Conditional("DEBUG")]
	private void DrawDebugFan(Vector origin, Vector direction, float length, float angle, FLinearColor color)
	{
	}

	public float GetYawAngleDelta(Vector forward, Vector target)
	{
		double num = Math.Atan2(forward.Y, forward.X);
		double num2 = Math.Atan2(target.Y, target.X) - num;
		if (num2 > Math.PI)
		{
			num2 -= Math.PI * 2.0;
		}
		else if (num2 < -Math.PI)
		{
			num2 += Math.PI * 2.0;
		}
		return (float)(num2 * 57.295780181884766);
	}

	public bool CheckPlayerGazeTime(float time)
	{
		return TotalPlayerGazeTime >= time;
	}

	public void Tick(float delta)
	{
		_ = EnableDebugDraw;
		if (GazeAwarenessCheck())
		{
			TotalPlayerGazeTime += delta;
		}
		else
		{
			TotalPlayerGazeTime = 0f;
		}
	}
}
