using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay;

public class ISpawnDestructibleStoneTrackTargetWhileRotate : ILevelEventBlueprintToSpawnType
{
	public Nullable DestructibleStoneBlueprintType;

	public Nullable TrackTargetWhileRotateBlueprintType;

	public FTransformDouble StartTransform;

	public APawn TargetToTrack;

	public IFauxPhysicsRotateParam RotateParam;

	public int DamageAmount;

	public Action? Callback;
}
