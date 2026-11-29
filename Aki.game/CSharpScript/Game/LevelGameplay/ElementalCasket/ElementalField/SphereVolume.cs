using System;
using CSharpScript.Core.Container;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class SphereVolume : IElementalFieldVolume
{
	private readonly Vector Center = Vector.Create();

	private readonly double Radius;

	private readonly double RadiusSq;

	public SphereVolume(double centerX, double centerY, double centerZ, double radius)
	{
		Center.Set(centerX, centerY, centerZ);
		Radius = radius;
		RadiusSq = radius * radius;
	}

	public bool ContainsPoint(Vector point)
	{
		return Vector.DistSquared(point, Center) <= RadiusSq;
	}

	public bool IntersectsSegment(Vector a, Vector b)
	{
		return GraphDefine.vector3Space.DistSquaredPointToSegment(Center, a, b) <= RadiusSq;
	}

	public void DebugDraw()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, Center.ToUeVector(false), (float)Radius, 16, (Nullable)ElementalCasketDefine.activeVolumeDebugDrawColor, 0.2f, 1f);
	}
}
