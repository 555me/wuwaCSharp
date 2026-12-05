using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;

public class SplineLandingBinding
{
	private USplineComponent? SplineComp;

	private bool SplineLoaded;

	private bool Disposed;

	public readonly int SplineEntityId;

	private readonly int BorrowerPbDataId;

	public SplineLandingBinding(int SplineEntityId, int BorrowerPbDataId)
	{
		this.SplineEntityId = SplineEntityId;
		this.BorrowerPbDataId = BorrowerPbDataId;
	}

	public USplineComponent? TryGetSplineComponent()
	{
		if (Disposed)
		{
			return null;
		}
		if (SplineLoaded)
		{
			USplineComponent? splineComp = SplineComp;
			if (splineComp == null || !((UnrealObject)splineComp).IsValid())
			{
				return null;
			}
			return SplineComp;
		}
		SplineLoaded = true;
		if (SplineEntityId == 0)
		{
			return null;
		}
		SplineComp = GameSplineModel.Instance.LoadAndGetSplineComponent(SplineEntityId, BorrowerPbDataId);
		USplineComponent? splineComp2 = SplineComp;
		if (splineComp2 == null || !((UnrealObject)splineComp2).IsValid())
		{
			return null;
		}
		return SplineComp;
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			Disposed = true;
			if (SplineLoaded && SplineEntityId != 0)
			{
				GameSplineModel.Instance?.ReleaseSpline(SplineEntityId, BorrowerPbDataId);
			}
			SplineComp = null;
			SplineLoaded = false;
		}
	}
}
