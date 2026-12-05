using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.GamePlay.Portal;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using UnrealEngine;

public class GameplayCueFixHook : GameplayCueBase
{
	private GameplayCueHookCommonItem? HookItem;

	private BP_KuroPortalCapture_C? EnterPortal;

	private bool IsMovableHookPoint;

	private static readonly HashSet<EHookInteractType> MovableHookPointTypes;

	static GameplayCueFixHook()
	{
		MovableHookPointTypes = new HashSet<EHookInteractType> { (EHookInteractType)3 };
	}

	protected override void OnInit()
	{
	}

	protected override void OnTick(float delta)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMovableHookPoint && HookItem != null)
		{
			FVectorDouble targetPosition = GetTargetPosition();
			HookItem.Tick(targetPosition);
		}
	}

	protected override void OnAfterTick(float delta)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (IsMovableHookPoint && HookItem != null)
		{
			FVectorDouble targetPosition = GetTargetPosition(realtime: true);
			HookItem.Tick(targetPosition);
		}
	}

	protected override void OnCreate()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		GrapplingHookPointComponent grapplingHookPointComponent = GetSceneInteractComponent()?.GetCurrentTarget();
		if (grapplingHookPointComponent == null || !((EntityComponent)grapplingHookPointComponent).Valid)
		{
			return;
		}
		Nullable hookInteractType = grapplingHookPointComponent.GetHookInteractType();
		IsMovableHookPoint = hookInteractType.HasValue && MovableHookPointTypes.Contains(hookInteractType.Value);
		WorldEntity? entity = EntityHandle.Entity;
		bool? flag = ((entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<BaseActorComponent>()?.IsAutonomousProxy);
		FVectorDouble targetPosition = ((flag == true) ? GetCurrentPathwayEndLocation() : GetTargetPosition());
		HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, targetPosition, CueConfig.Resources());
		if (flag == true && !GetIsInLastPathway())
		{
			EnterPortal = GetTargetEnterPortalCapture();
			if (EnterPortal != null)
			{
				EnterPortal.RoleTeleport.Add(OnRoleTeleport);
			}
		}
	}

	protected override void OnDestroy()
	{
		if (HookItem != null)
		{
			HookItem.Destroy();
			HookItem = null;
		}
		EnterPortal?.RoleTeleport.Remove(OnRoleTeleport);
		EnterPortal = null;
	}

	private FVectorDouble GetTargetPosition(bool realtime = false)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		BaseSceneInteractComponent sceneInteractComponent = GetSceneInteractComponent();
		if (realtime)
		{
			sceneInteractComponent.GetCurrentTarget()?.ActorComp?.ResetLocationCachedTime();
		}
		return sceneInteractComponent.GetCurrentTargetLocation().ToUeVector(false);
	}

	private FVectorDouble GetCurrentPathwayEndLocation()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return GetSceneInteractComponent().GetCurrentPathwayEndLocation().ToUeVector(false);
	}

	private bool GetIsInLastPathway()
	{
		return GetSceneInteractComponent().GetIsInLastPathway();
	}

	private BP_KuroPortalCapture_C? GetTargetEnterPortalCapture()
	{
		return GetSceneInteractComponent().GetCurrentTargetEnterPortalCapture();
	}

	private void OnRoleTeleport(FVector vector)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (IsActive && EnterPortal != null)
		{
			if (HookItem != null)
			{
				HookItem.Destroy();
				HookItem = null;
			}
			FVectorDouble currentPathwayEndLocation = GetCurrentPathwayEndLocation();
			HookItem = GameplayCueHookCommonItem.Spawn(ActorInternal, FNameUtil.GetDynamicFName(CueConfig.Socket).Value, currentPathwayEndLocation, CueConfig.Resources());
		}
	}

	private BaseSceneInteractComponent? GetSceneInteractComponent()
	{
		BaseSceneInteractComponent component = ((Entity)EntityHandle.Entity).GetComponent<BaseSceneInteractComponent>();
		if (component != null)
		{
			return component;
		}
		VehiclePerformComponent component2 = ((Entity)EntityHandle.Entity).GetComponent<VehiclePerformComponent>();
		if (component2 == null)
		{
			return null;
		}
		Entity? driver = component2.Driver;
		if (driver == null)
		{
			return null;
		}
		return driver.GetComponent<BaseSceneInteractComponent>();
	}
}
