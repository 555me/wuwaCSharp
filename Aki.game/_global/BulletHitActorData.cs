using System.Collections.Generic;
using UnrealEngine;

public class BulletHitActorData
{
	public EBulletHitActorType Type;

	public EntityHandle? EntityHandle;

	public int BulletEntityId;

	public List<UPrimitiveComponent>? Components;

	public AActor? Actor;

	public bool IsValidHit;

	public bool IsContinueHit;

	public bool FromObstaclesCollision;

	public int Priority;

	public int ValidProcessIndex;

	public BulletHitResult? HitResult;

	public BulletConditionResult? ConditionResult;

	public Entity? Entity => (Entity?)(object)EntityHandle?.Entity;

	public void AddComponent(UPrimitiveComponent comp)
	{
		if (Components == null)
		{
			Components = new List<UPrimitiveComponent>();
		}
		Components.Add(comp);
	}

	public void AddHitResult(UKuroHitResult? hitResult, int index)
	{
		if (HitResult == null)
		{
			HitResult = new BulletHitResult();
		}
		HitResult.AppendHitResult(hitResult, index);
	}

	public void AddHitTempResult(BulletHitTempResult hitTempResult, string boneName)
	{
		if (HitResult == null)
		{
			HitResult = new BulletHitResult();
		}
		HitResult.AppendHitTempResult(hitTempResult, boneName);
	}

	public bool HasComponent(UPrimitiveComponent comp)
	{
		return Components?.Contains(comp) ?? false;
	}

	public void Clear()
	{
		Type = EBulletHitActorType.Ignore;
		EntityHandle = null;
		Components?.Clear();
		Components = null;
		Actor = null;
		IsValidHit = false;
		IsContinueHit = false;
		FromObstaclesCollision = false;
		Priority = 0;
		ValidProcessIndex = 0;
		HitResult = null;
		ConditionResult = null;
	}
}
