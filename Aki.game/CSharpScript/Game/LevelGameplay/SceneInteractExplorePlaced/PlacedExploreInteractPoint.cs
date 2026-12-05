using CSharpScript.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class PlacedExploreInteractPoint : EntitySceneInteractPointBase, ISceneInteractTag, ISceneInteractDebugPoint
{
	private readonly PlacedExploreInteractSkillPointContext Context;

	private readonly int InteractTagId;

	private readonly SplineLandingResolver LandingResolver = new SplineLandingResolver();

	public PlacedExploreInteractPoint(PlacedExploreInteractSkillPointContext Context)
	{
		this.Context = Context;
		InteractTagId = Context.GetInteractTagId().GetValueOrDefault();
	}

	public override ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return ESceneInteractSearchStrategyType.PlacedExploreInteractPoint;
	}

	public override ESceneInteractType GetInteractType()
	{
		return Context.GetInteractType();
	}

	public override void Clear()
	{
		Context.Dispose();
		base.Clear();
	}

	public override EntityHandle GetEntityHandle()
	{
		return Context.GetEntityHandle();
	}

	public override AActor? GetOwnerActor()
	{
		return Context.GetOwnerActor();
	}

	public override Vector? GetLocation()
	{
		return LandingResolver.GetResolvedLocation() ?? Context.GetLocation();
	}

	public string BuildLockWeightDebugText(Vector charLoc)
	{
		return Context.BuildLockWeightDebugText(GetLocation(), charLoc);
	}

	public bool CheckEntityCondition()
	{
		return Context.CheckEntityCondition(GetOwnerActor());
	}

	public double GetLockWeight(Vector charLoc)
	{
		return Context.GetLockWeight(GetLocation(), charLoc);
	}

	public bool UseTwoPhaseBlockCheck()
	{
		return Context.UseTwoPhaseBlockCheck();
	}

	public int GetInteractTagId()
	{
		return InteractTagId;
	}

	public int GetEnableRangeId()
	{
		return Context.GetEnableRangeId();
	}

	public int GetDisableRangeId()
	{
		return Context.GetDisableRangeId();
	}

	public bool CheckPointCondition()
	{
		AActor? ownerActor = GetOwnerActor();
		if (ownerActor == null || !((UnrealObject)ownerActor).IsValid())
		{
			return false;
		}
		return true;
	}

	public Vector? GetRaycastDestLocation()
	{
		return Context.GetRaycastDestLocation() ?? GetLocation();
	}

	public void ClearResolvedSplineLanding()
	{
		LandingResolver.Clear();
	}

	public void TryResolveSplineLanding(ISceneInteractSearchParams @params)
	{
		LandingResolver.TryResolve(Context.TryGetLandingSpline(), Context.GetLocation(), @params, Context.GetOwnerActor());
	}
}
