using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point;
using CSharpScript.Game.LevelGamePlay.SceneInteract.Point.Context;
using CSharpScript.Game.LevelGamePlay.SceneInteractExplore;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class PlacedExploreInteractSkillPointContext : ExploreSkillInteractPointContextBase
{
	private readonly Vector? RaycastDestLocation;

	public PlacedExploreInteractSkillPointContext(IExploreSkillInteract config, EntityHandle entityHandle, AActor ownerActor, Vector location, int enableRangeId, int disableRangeId, Vector? raycastDestLocation = null, int landingSplineEntityId = 0)
		: base(config, entityHandle)
	{
		RaycastDestLocation = raycastDestLocation;
		ActorBindingSlot = new ActorBinding(ownerActor);
		LocationBindingSlot = new LocationBinding(location);
		RangeGateBindingSlot = new RangeGateBinding(enableRangeId, disableRangeId);
		if (landingSplineEntityId != 0)
		{
			SplineLandingBindingSlot = new SplineLandingBinding(landingSplineEntityId, entityHandle.PbDataId);
		}
	}

	public override ESceneInteractPointType GetInteractPointType()
	{
		return ESceneInteractPointType.PlacedExploreInteractPoint;
	}

	public override AActor GetOwnerActor()
	{
		return ActorBindingSlot.Actor;
	}

	public override Vector GetLocation()
	{
		return LocationBindingSlot.Location;
	}

	public int GetEnableRangeId()
	{
		return RangeGateBindingSlot.EnableRangeId;
	}

	public int GetDisableRangeId()
	{
		return RangeGateBindingSlot.DisableRangeId;
	}

	public Vector? GetRaycastDestLocation()
	{
		return RaycastDestLocation;
	}
}
