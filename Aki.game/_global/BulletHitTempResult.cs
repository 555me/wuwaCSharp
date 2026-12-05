using System;
using UnrealEngine;

public class BulletHitTempResult
{
	public int Index;

	public double DistSquared;

	public Vector ImpactPoint = Vector.Create();

	public Nullable Component;

	public AActor? Actor;

	public int HitItem;
}
