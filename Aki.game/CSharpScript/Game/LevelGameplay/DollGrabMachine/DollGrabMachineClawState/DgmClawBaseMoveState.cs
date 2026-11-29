using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineClawState;

public class DgmClawBaseMoveState
{
	protected bool IsFirstEnter;

	protected SceneItemDollGrabMachineComponent? Owner;

	protected Vector OwnerLocation = Vector.Create();

	protected Vector OwnerScale = Vector.Create();

	protected Rotator OwnerRotation = Rotator.Create();

	protected AActor? ClawActor;

	protected AActor? ClawRootActor;

	protected EDollGrabMachineClawState StateInternal;

	protected Dictionary<EDollGrabMachineClawState, Func<bool>?> NextStateMap = new Dictionary<EDollGrabMachineClawState, Func<bool>>();

	public EDollGrabMachineClawState ClawState => StateInternal;

	public EDollGrabMachineClawState? TargetState
	{
		get
		{
			foreach (KeyValuePair<EDollGrabMachineClawState, Func<bool>> item in NextStateMap)
			{
				if (item.Value == null)
				{
					return item.Key;
				}
				if (item.Value())
				{
					return item.Key;
				}
			}
			return null;
		}
	}

	public DgmClawBaseMoveState(SceneItemDollGrabMachineComponent owner, AActor clawActor, AActor clawRootActor, FTransformDouble ownerActorTransform)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Owner = owner;
		ClawActor = clawActor;
		ClawRootActor = clawRootActor;
		Vector ownerLocation = OwnerLocation;
		FVectorDouble location = ownerActorTransform.GetLocation();
		ownerLocation.FromUeVector(ref location);
		Vector ownerScale = OwnerScale;
		FVector scale3D = ownerActorTransform.GetScale3D();
		ownerScale.FromUeVector(ref scale3D);
		Rotator ownerRotation = OwnerRotation;
		FQuat rotation = ownerActorTransform.GetRotation();
		FRotator val = rotation.Rotator();
		ownerRotation.FromUeRotator(ref val);
	}

	public virtual void Enter()
	{
	}

	protected virtual void End()
	{
		EventSystem.Instance.EmitWithTarget(((EntityComponent)Owner).Entity, EEventName.OnDollGrabMachineClawStateEnd);
	}

	public virtual void Exit()
	{
	}

	public virtual void Update(float delta)
	{
	}

	public virtual void Pause()
	{
	}

	public virtual void Resume()
	{
	}
}
