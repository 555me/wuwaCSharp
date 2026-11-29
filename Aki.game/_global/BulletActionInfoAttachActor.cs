using System;
using UnrealEngine;

public class BulletActionInfoAttachActor : BulletActionInfoBase
{
	public bool IsParentActor;

	public AActor? Actor;

	public Nullable SocketName;

	public Nullable LocationRule;

	public Nullable RotationRule;

	public Nullable ScaleRule;

	public bool WeldSimulatedBodies;

	public Nullable RelativeLocation;

	public Nullable RelativeRotation;

	public BulletActionInfoAttachActor(EBulletAction type)
		: base(type)
	{
	}

	public override void Clear()
	{
		IsParentActor = false;
		Actor = null;
		SocketName = null;
		LocationRule = null;
		RotationRule = null;
		ScaleRule = null;
		WeldSimulatedBodies = false;
		RelativeLocation = null;
		RelativeRotation = null;
	}
}
