using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public class SplineLandingResolver
{
	private bool HasResolved;

	private Vector? RefLocation;

	private Quat? RefRotation;

	private Rotator? RefRotator;

	private Vector? ResolvedLocation;

	public void Clear()
	{
		HasResolved = false;
	}

	public Vector? GetResolvedLocation()
	{
		if (!HasResolved)
		{
			return null;
		}
		return ResolvedLocation;
	}

	public void TryResolve(USplineComponent? spline, Vector? jumpPointLocation, ISceneInteractSearchParams @params, AActor? referenceActor = null)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		HasResolved = false;
		if (spline == null || jumpPointLocation == null)
		{
			return;
		}
		if (ResolvedLocation == null)
		{
			ResolvedLocation = Vector.Create();
		}
		Vector refLocation = null;
		Quat refRotation = null;
		if (referenceActor != null && ((UnrealObject)referenceActor).IsValid())
		{
			if (RefLocation == null || RefRotator == null || RefRotation == null)
			{
				RefLocation = Vector.Create();
				RefRotator = Rotator.Create();
				RefRotation = Quat.Create(0.0, 0.0, 0.0, 1.0);
			}
			Vector? refLocation2 = RefLocation;
			FVectorDouble val = referenceActor.D_K2_GetActorLocation();
			refLocation2.FromUeVector(ref val);
			Rotator? refRotator = RefRotator;
			FRotator val2 = referenceActor.K2_GetActorRotation();
			refRotator.FromUeRotator(ref val2);
			RefRotator.Quaternion(RefRotation);
			refLocation = RefLocation;
			refRotation = RefRotation;
		}
		HasResolved = SplineLandingSelector.SelectLandingLocation(spline, jumpPointLocation, @params, ResolvedLocation, refLocation, refRotation);
	}
}
