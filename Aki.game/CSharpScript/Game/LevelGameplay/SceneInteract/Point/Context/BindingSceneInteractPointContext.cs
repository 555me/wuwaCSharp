using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public abstract class BindingSceneInteractPointContext : SceneInteractPointContext
{
	protected EntityBinding? EntityBindingSlot;

	protected ActorBinding? ActorBindingSlot;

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
