using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public abstract class WuWaGoBaseUnit : IStaticVariableResetter
{
	private static int _unitIndex;

	public readonly int Id;

	public abstract bool Actionable { get; }

	public abstract bool MoveAbility { get; }

	public Vector Coordinate { get; }

	public Rotator Rotator { get; }

	static WuWaGoBaseUnit()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_unitIndex = 0;
	}

	protected WuWaGoBaseUnit(Vector coordinateInner, Rotator rotatorInner)
	{
		Coordinate = coordinateInner;
		Rotator = rotatorInner;
		Id = ++_unitIndex;
	}

	public void SetCoordinate(Vector target)
	{
		MarkRollbackDirty();
		Coordinate.DeepCopy(target);
	}

	public void SetRotator(Rotator target)
	{
		MarkRollbackDirty();
		Rotator.DeepCopy(target);
	}

	protected void MarkRollbackDirty()
	{
		WuWaGoRollbackPreStates.MarkDirty(this);
	}

	public virtual IRollbackCapture? CaptureRollback()
	{
		return null;
	}

	protected abstract AActor? GetActorRaw();

	public bool IsActorValid()
	{
		AActor? actorRaw = GetActorRaw();
		if (actorRaw == null)
		{
			return false;
		}
		return ((UnrealObject)actorRaw).IsValid();
	}

	public string GetActorName()
	{
		AActor? actorRaw = GetActorRaw();
		return ((actorRaw != null) ? ((UnrealUObject)actorRaw).GetName() : null) ?? "";
	}

	public Nullable GetWorldLocation()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw == null || !((UnrealObject)actorRaw).IsValid())
		{
			return null;
		}
		return actorRaw.D_K2_GetActorLocation();
	}

	public Nullable GetWorldRotation()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw == null || !((UnrealObject)actorRaw).IsValid())
		{
			return null;
		}
		return actorRaw.K2_GetActorRotation();
	}

	public UObject? GetActorAsObject()
	{
		return (UObject?)(object)GetActorRaw();
	}

	public void SetHiddenInGame(bool hidden)
	{
		AActor actorRaw = GetActorRaw();
		if (actorRaw != null && ((UnrealObject)actorRaw).IsValid())
		{
			actorRaw.SetActorHiddenInGame(hidden);
		}
	}

	public void MarkActorWorldTransformDirty()
	{
		if (IsActorValid())
		{
			MarkRollbackDirty();
		}
	}

	public void SetActorWorldLocation(Vector worldLocation, bool sweep = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw != null && ((UnrealObject)actorRaw).IsValid())
		{
			MarkRollbackDirty();
			actorRaw.D_K2_SetActorLocation(worldLocation.ToUeVector(false), sweep, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public void SetActorWorldRotation(Rotator worldRotation)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw != null && ((UnrealObject)actorRaw).IsValid())
		{
			MarkRollbackDirty();
			actorRaw.K2_SetActorRotation(worldRotation.ToUeRotator(), false);
		}
	}

	public void SetActorWorldTransform(Vector worldLocation, Rotator worldRotation, bool teleport = false)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		AActor actorRaw = GetActorRaw();
		if (actorRaw != null && ((UnrealObject)actorRaw).IsValid())
		{
			MarkRollbackDirty();
			actorRaw.D_K2_SetActorLocationAndRotation(worldLocation.ToUeVector(false), worldRotation.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, teleport);
		}
	}
}
