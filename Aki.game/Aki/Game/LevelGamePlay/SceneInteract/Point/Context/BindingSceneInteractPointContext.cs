using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point.Context;

public abstract class BindingSceneInteractPointContext : SceneInteractPointContext
{
	protected ActorBinding? ActorBindingSlot;

	protected EntityBinding? EntityBindingSlot;

	protected LocationBinding? LocationBindingSlot;

	protected RangeGateBinding? RangeGateBindingSlot;

	protected SplineLandingBinding? SplineLandingBindingSlot;

	public virtual EntityHandle? GetEntityHandle()
	{
		return EntityBindingSlot?.Handle;
	}

	public virtual AActor? GetOwnerActor()
	{
		return ActorBindingSlot?.Actor;
	}

	public virtual Vector? GetLocation()
	{
		return LocationBindingSlot?.Location;
	}

	public USplineComponent? TryGetLandingSpline()
	{
		return SplineLandingBindingSlot?.TryGetSplineComponent();
	}

	public override bool IsValid()
	{
		if (EntityBindingSlot != null && !EntityBindingSlot.IsValid())
		{
			return false;
		}
		if (ActorBindingSlot != null && !ActorBindingSlot.IsValid())
		{
			return false;
		}
		return true;
	}

	public override void Dispose()
	{
		RangeGateBindingSlot?.Dispose();
		SplineLandingBindingSlot?.Dispose();
	}
}
