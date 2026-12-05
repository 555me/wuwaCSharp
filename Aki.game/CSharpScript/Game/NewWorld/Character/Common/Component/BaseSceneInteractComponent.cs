using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Core.World;
using AkiClient.Game.Aki.GamePlay.Portal;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component;

public class BaseSceneInteractComponent : EntityComponent
{
	public BaseActorComponent? ActorComp;

	protected BaseExploreComponent? ExploreComponent;

	protected bool IsHooking;

	protected HookPointInfo? CurrentInteractingTargetWrapper;

	protected HookPointInfo? NextTargetWrapper;

	public EntityHandle? SimulateHookTargetEntity;

	public Vector? SimulateHookTargetLocation;

	protected List<(Vector, Vector)> CurrentPathways = new List<(Vector, Vector)>();

	protected int CurrentPathwayIndex = -1;

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EHookInteractType, EHookInteractTypeBp> InteractTsType2BpType = new Dictionary<EHookInteractType, EHookInteractTypeBp>
	{
		{
			(EHookInteractType)0,
			EHookInteractTypeBp.FixedPointHook
		},
		{
			(EHookInteractType)2,
			EHookInteractTypeBp.SuiGuangHook
		},
		{
			(EHookInteractType)3,
			EHookInteractTypeBp.KiteHook
		},
		{
			(EHookInteractType)4,
			EHookInteractTypeBp.RagDollJumpingPoint
		},
		{
			(EHookInteractType)5,
			EHookInteractTypeBp.RagDollClimbingPoint
		},
		{
			(EHookInteractType)1,
			EHookInteractTypeBp.MovementPointHook
		},
		{
			(EHookInteractType)6,
			EHookInteractTypeBp.SlashHook
		},
		{
			(EHookInteractType)7,
			EHookInteractTypeBp.ChargeSlashHook
		},
		{
			(EHookInteractType)12,
			EHookInteractTypeBp.CableWayHook
		}
	};

	protected HookPointInfo? CurrentInteractingTarget
	{
		get
		{
			BaseExploreComponent? exploreComponent = ExploreComponent;
			if (exploreComponent == null || !((EntityComponent)exploreComponent).Valid)
			{
				return null;
			}
			GrapplingHookPointComponent interactingTarget = ExploreComponent.InteractingTarget;
			if (interactingTarget == null)
			{
				return null;
			}
			if (CurrentInteractingTargetWrapper == null)
			{
				CurrentInteractingTargetWrapper = new HookPointInfo(interactingTarget, 0L);
			}
			else
			{
				CurrentInteractingTargetWrapper.Point = interactingTarget;
			}
			return CurrentInteractingTargetWrapper;
		}
		set
		{
			BaseExploreComponent? exploreComponent = ExploreComponent;
			if (exploreComponent != null && ((EntityComponent)exploreComponent).Valid)
			{
				ExploreComponent.InteractingTarget = value?.Point;
			}
		}
	}

	protected bool NextLegal
	{
		get
		{
			return ExploreComponent.FocusTargetLegal;
		}
		set
		{
			ExploreComponent.FocusTargetLegal = value;
		}
	}

	protected bool NextLegalExceptSkill
	{
		get
		{
			return ExploreComponent.FocusTargetLegalExceptSkill;
		}
		set
		{
			ExploreComponent.FocusTargetLegalExceptSkill = value;
		}
	}

	protected bool SyncEnabled
	{
		get
		{
			return ExploreComponent.SyncEnabled;
		}
		set
		{
			ExploreComponent.SyncEnabled = value;
		}
	}

	protected HookPointInfo? NextTarget
	{
		get
		{
			GrapplingHookPointComponent focusTarget = ExploreComponent.FocusTarget;
			if (focusTarget == null)
			{
				return null;
			}
			if (NextTargetWrapper == null)
			{
				NextTargetWrapper = new HookPointInfo(focusTarget, 0L);
			}
			else
			{
				NextTargetWrapper.Point = focusTarget;
			}
			return NextTargetWrapper;
		}
		set
		{
			ExploreComponent.SetFocusTarget(value?.Point);
		}
	}

	public override bool NeedStartInternal => true;

	public bool GetIsHooking()
	{
		return IsHooking;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		ExploreComponent = ((EntityComponent)this).Entity.GetComponent<BaseExploreComponent>();
		return true;
	}

	public GrapplingHookPointComponent? GetCurrentTarget()
	{
		return CurrentInteractingTarget?.Point;
	}

	public AActor? GetCurrentTargetActor()
	{
		HookPointInfo? currentInteractingTarget = CurrentInteractingTarget;
		if (currentInteractingTarget == null)
		{
			return null;
		}
		return ((EntityComponent)currentInteractingTarget.Point).Entity.GetComponent<BaseActorComponent>()?.Owner;
	}

	public bool GetInheritSpeed()
	{
		return CurrentInteractingTarget.Point.InheritSpeed;
	}

	public bool GetIsClimb()
	{
		return CurrentInteractingTarget.Point.IsClimb;
	}

	public BP_KuroPortalCapture_C? GetCurrentTargetEnterPortalCapture()
	{
		HookPointInfo currentInteractingTarget = CurrentInteractingTarget;
		if (currentInteractingTarget?.Point == null || currentInteractingTarget.PortalPairId == 0L)
		{
			return null;
		}
		CreatureModel instance = CreatureModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entity = instance.GetEntity(currentInteractingTarget.PortalPairId);
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
			}
		}
		SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
		if (sceneItemPortalComponent == null)
		{
			return null;
		}
		BP_KuroPortalCapture_C bP_KuroPortalCapture_C = sceneItemPortalComponent?.PortalCapture;
		if (currentInteractingTarget.PortalA2B)
		{
			return bP_KuroPortalCapture_C;
		}
		BP_KuroPortalCapture_C Target = null;
		bP_KuroPortalCapture_C?.GetPair(ref Target);
		return Target;
	}

	public BP_KuroPortalCapture_C? GetCurrentTargetExitPortalCapture()
	{
		HookPointInfo currentInteractingTarget = CurrentInteractingTarget;
		if (currentInteractingTarget?.Point == null || currentInteractingTarget.PortalPairId == 0L)
		{
			return null;
		}
		CreatureModel instance = CreatureModel.Instance;
		object obj;
		if (instance == null)
		{
			obj = null;
		}
		else
		{
			EntityHandle? entity = instance.GetEntity(currentInteractingTarget.PortalPairId);
			if (entity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entity.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemPortalComponent>() : null);
			}
		}
		SceneItemPortalComponent sceneItemPortalComponent = (SceneItemPortalComponent)obj;
		if (sceneItemPortalComponent == null)
		{
			return null;
		}
		BP_KuroPortalCapture_C bP_KuroPortalCapture_C = sceneItemPortalComponent?.PortalCapture;
		if (currentInteractingTarget.PortalA2B)
		{
			return bP_KuroPortalCapture_C;
		}
		BP_KuroPortalCapture_C Target = null;
		bP_KuroPortalCapture_C?.GetPair(ref Target);
		return Target;
	}

	public void SetIsHookEndByInterrupt(bool isInterrupt)
	{
		ExploreComponent?.SetIsHookEndByInterruptProxy(isInterrupt);
	}

	public FVectorDouble GetNextTargetLocation()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return NextTarget.Point.HookLocation.ToUeVector(false);
	}

	public Vector GetNextTargetVector()
	{
		return NextTarget.Point.HookLocation;
	}

	public bool CheckNextTargetCanInteract()
	{
		GrapplingHookPointComponent focusTarget = ExploreComponent.FocusTarget;
		if (focusTarget == null || !NextLegal)
		{
			return false;
		}
		return focusTarget.OnlineTypeCanInteract;
	}

	public bool GetNextTargetIsIgnorePlayerCollision()
	{
		return ExploreComponent.FocusTarget?.IsIgnorePlayerCollision ?? false;
	}

	public EntityHandle? GetCurrentTargetEntity()
	{
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			return SimulateHookTargetEntity;
		}
		if (CurrentInteractingTarget == null)
		{
			return null;
		}
		return CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)CurrentInteractingTarget.Point).Entity).Id);
	}

	public Vector GetCurrentTargetLocation()
	{
		Vector val = null;
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsAutonomousProxy)
		{
			EntityHandle? simulateHookTargetEntity = SimulateHookTargetEntity;
			object obj;
			if (simulateHookTargetEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = simulateHookTargetEntity.Entity;
				obj = ((entity == null) ? null : ((Entity)entity).GetComponent<GrapplingHookPointComponent>()?.HookLocation);
			}
			if (obj == null)
			{
				obj = SimulateHookTargetLocation;
			}
			val = (Vector)obj;
		}
		else
		{
			val = CurrentInteractingTarget?.Point.HookLocation;
		}
		return val ?? ActorComp.ActorLocationProxy;
	}

	public Vector GetCurrentPathwayEndLocation()
	{
		Vector val = null;
		BaseActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsAutonomousProxy && CurrentPathwayIndex >= 0 && CurrentPathwayIndex < CurrentPathways.Count)
		{
			val = CurrentPathways[CurrentPathwayIndex].Item2;
		}
		return val ?? CurrentInteractingTarget?.Point.HookLocation ?? ActorComp.ActorLocationProxy;
	}

	public List<(Vector, Vector)> GetCurrentPathways()
	{
		return CurrentPathways;
	}

	public bool GetIsInLastPathway()
	{
		if (CurrentPathwayIndex >= 0 && CurrentPathwayIndex < CurrentPathways.Count)
		{
			return CurrentPathwayIndex >= CurrentPathways.Count - 1;
		}
		return true;
	}

	public FVectorDouble GetCurrentTargetForward()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((EntityComponent)CurrentInteractingTarget.Point).Entity.GetComponent<CreatureDataComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			FRotator rotation = component.GetRotation();
			return rotation.RotateVectorDouble(ref Vector.ForwardVectorDouble);
		}
		return ActorComp.ActorForward;
	}

	public bool GetTargetIsSuiGuangType()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		Nullable val = CurrentInteractingTarget?.Point?.GetHookInteractType();
		if (!val.HasValue)
		{
			return false;
		}
		return (int)val.GetValueOrDefault() == 2;
	}

	public EHookInteractTypeBp GetTargetType()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		Nullable val = CurrentInteractingTarget?.Point?.GetHookInteractType();
		if (!val.HasValue)
		{
			return EHookInteractTypeBp.FixedPointHook;
		}
		if ((int)val.GetValueOrDefault() == 6)
		{
			Nullable val2 = CurrentInteractingTarget?.Point.GetSlashHitType();
			if (val2.HasValue)
			{
				ESlashHitType valueOrDefault = val2.GetValueOrDefault();
				if ((int)valueOrDefault == 0)
				{
					return EHookInteractTypeBp.SlashHook;
				}
				if ((int)valueOrDefault == 1)
				{
					return EHookInteractTypeBp.LightSlashHook;
				}
			}
		}
		if (!InteractTsType2BpType.TryGetValue(val.Value, out var value))
		{
			return EHookInteractTypeBp.FixedPointHook;
		}
		return value;
	}

	public bool CanActivateFixHook()
	{
		if (NextLegal && NextTarget != null)
		{
			return CurrentInteractingTarget != NextTarget;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseSceneInteractComponent baseSceneInteractComponent = (BaseSceneInteractComponent)(object)componentTemplate;
		if (baseSceneInteractComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (baseSceneInteractComponent.ExploreComponent == null)
		{
			ExploreComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExploreComponent), "ExploreComponent"))
		{
			return false;
		}
		IsHooking = baseSceneInteractComponent.IsHooking;
		if (baseSceneInteractComponent.CurrentInteractingTargetWrapper == null)
		{
			CurrentInteractingTargetWrapper = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentInteractingTargetWrapper), "CurrentInteractingTargetWrapper"))
		{
			return false;
		}
		if (baseSceneInteractComponent.NextTargetWrapper == null)
		{
			NextTargetWrapper = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NextTargetWrapper), "NextTargetWrapper"))
		{
			return false;
		}
		if (baseSceneInteractComponent.SimulateHookTargetEntity == null)
		{
			SimulateHookTargetEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulateHookTargetEntity), "SimulateHookTargetEntity"))
		{
			return false;
		}
		if (baseSceneInteractComponent.SimulateHookTargetLocation == null)
		{
			SimulateHookTargetLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulateHookTargetLocation), "SimulateHookTargetLocation"))
		{
			return false;
		}
		if (baseSceneInteractComponent.CurrentPathways == null)
		{
			CurrentPathways = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentPathways), "CurrentPathways"))
		{
			return false;
		}
		CurrentPathwayIndex = baseSceneInteractComponent.CurrentPathwayIndex;
		return true;
	}
}
