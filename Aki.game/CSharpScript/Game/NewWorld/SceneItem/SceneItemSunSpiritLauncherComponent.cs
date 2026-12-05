using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay.SunSpirit;
using CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritState;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemSunSpiritLauncherComponent : EntityComponent
{
	private SunSpiritLauncherComponent? LauncherConfig;

	private SceneItemActorComponent? ActorComp;

	public override bool NeedInitInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CreateEntityData p = args.GetP1<CreateEntityData>();
		object? param = p.GetParam<SceneItemSunSpiritLauncherComponent>();
		LauncherConfig = (SunSpiritLauncherComponent?)((param is SunSpiritLauncherComponent) ? param : null);
		return true;
	}

	protected override bool OnInit()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		return true;
	}

	public bool GetHintViewLocation(Vector outVec)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (ActorComp == null)
		{
			return false;
		}
		AActor referenceActor = ActorComp.GetReferenceActor("HintViewAnchor");
		if (referenceActor != null)
		{
			FVectorDouble val = referenceActor.D_K2_GetActorLocation();
			outVec.FromUeVector(ref val);
		}
		else
		{
			outVec.DeepCopy(ActorComp.ActorLocationProxy);
		}
		return true;
	}

	public bool GetCanBeWatchSelect()
	{
		if (ActorComp != null)
		{
			SceneItemActorComponent? actorComp = ActorComp;
			if (actorComp == null || !actorComp.GetIsSceneInteractionLoadCompleted())
			{
				return false;
			}
		}
		if (GetTargetGear() == null)
		{
			return false;
		}
		return true;
	}

	public int GetNumOfNeededSunSpirit()
	{
		SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
		if (launcherConfig == null)
		{
			return 0;
		}
		return launcherConfig.NeedsCount;
	}

	public SceneItemSunSpiritGearComponent? GetTargetGear()
	{
		SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
		int? num = ((launcherConfig != null) ? new int?(launcherConfig.SunSpiritGearId) : ((int?)null));
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(LauncherConfig.SunSpiritGearId);
		if (entityHandle == null || !entityHandle.Valid)
		{
			return null;
		}
		WorldEntity? entity = entityHandle.Entity;
		if (entity == null)
		{
			return null;
		}
		return ((Entity)entity).GetComponent<SceneItemSunSpiritGearComponent>();
	}

	public bool CheckIsSunSpiritOccupiedByTargetGear(SunSpiritData sunSpiritData)
	{
		if (sunSpiritData.GetSunSpiritState() is SunSpiritOccupiedByGearState { GearConfigId: var gearConfigId })
		{
			SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
			if (gearConfigId == ((launcherConfig != null) ? new int?(launcherConfig.SunSpiritGearId) : ((int?)null)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsSunSpiritFlyingFromPlayerToTargetGear(SunSpiritData sunSpiritData)
	{
		if (sunSpiritData.GetSunSpiritState() is SunSpiritFlyingToGearState { GearConfigId: var gearConfigId })
		{
			SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
			if (gearConfigId == ((launcherConfig != null) ? new int?(launcherConfig.SunSpiritGearId) : ((int?)null)))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIsSunSpiritOccupiedByPlayer(SunSpiritData sunSpiritData)
	{
		if (sunSpiritData.GetSunSpiritState() is SunSpiritOccupiedByPlayerState)
		{
			return true;
		}
		return false;
	}

	public bool CheckIsSunSpiritFlyingFromTargetGearToPlayer(SunSpiritData sunSpiritData)
	{
		if (sunSpiritData.GetSunSpiritState() is SunSpiritFlyingToPlayerState { GearConfigId: var gearConfigId })
		{
			SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
			if (gearConfigId == ((launcherConfig != null) ? new int?(launcherConfig.SunSpiritGearId) : ((int?)null)))
			{
				return true;
			}
		}
		return false;
	}

	public int GetNumOfSunSpiritRelatedToLauncher(bool bIncludeSunSpiritOccupiedByTargetGear, bool bIncludeSunSpiritOccupiedByPlayer, bool bIncludeSunSpiritFlyingFromPlayerToTargetGear, bool bIncludeSunSpiritFlyingFromTargetGearToPlayer)
	{
		SunSpiritModel instance = SunSpiritModel.Instance;
		int playerId = CreatureModel.Instance.GetPlayerId();
		SunSpiritLauncherComponent? launcherConfig = LauncherConfig;
		return instance.GetSunSpiritNumByPlayerIdAndAreaId(playerId, (launcherConfig != null) ? launcherConfig.AreaId : 0, bIncludeParentAreas: true, (SunSpiritData sunSpiritData) => (bIncludeSunSpiritOccupiedByTargetGear && CheckIsSunSpiritOccupiedByTargetGear(sunSpiritData)) || (bIncludeSunSpiritOccupiedByPlayer && CheckIsSunSpiritOccupiedByPlayer(sunSpiritData)) || (bIncludeSunSpiritFlyingFromPlayerToTargetGear && CheckIsSunSpiritFlyingFromPlayerToTargetGear(sunSpiritData)) || (bIncludeSunSpiritFlyingFromTargetGearToPlayer && CheckIsSunSpiritFlyingFromTargetGearToPlayer(sunSpiritData)));
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemSunSpiritLauncherComponent sceneItemSunSpiritLauncherComponent = (SceneItemSunSpiritLauncherComponent)(object)componentTemplate;
		if (sceneItemSunSpiritLauncherComponent.LauncherConfig == null)
		{
			LauncherConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LauncherConfig), "LauncherConfig"))
		{
			return false;
		}
		if (sceneItemSunSpiritLauncherComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		return true;
	}
}
