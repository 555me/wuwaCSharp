using System;

namespace CSharpScript.Game.Module.WuwaGo.Model;

public abstract class ActorWorldRollbackCapture<TUnit> : IRollbackCapture where TUnit : WuWaGoBaseUnit
{
	private readonly Vector WorldLocation;

	private readonly Rotator WorldRotation;

	private readonly bool HasActorTransform;

	protected readonly TUnit Unit;

	protected ActorWorldRollbackCapture(TUnit unit)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Unit = unit;
		WorldLocation = Vector.Create();
		WorldRotation = Rotator.Create();
		Nullable worldLocation = Unit.GetWorldLocation();
		Nullable worldRotation = Unit.GetWorldRotation();
		if (worldLocation.HasValue && worldRotation.HasValue)
		{
			WorldLocation.Set(worldLocation.Value.X, worldLocation.Value.Y, worldLocation.Value.Z);
			WorldRotation.Set(worldRotation.Value.Pitch, worldRotation.Value.Yaw, worldRotation.Value.Roll);
			HasActorTransform = true;
		}
	}

	public abstract void Restore();

	protected bool RestoreActorWorldTransform()
	{
		if (!HasActorTransform)
		{
			return false;
		}
		Unit.SetActorWorldTransform(WorldLocation, WorldRotation);
		return true;
	}
}
