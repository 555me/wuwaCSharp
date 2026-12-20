using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.NewWorld.Character.Role.Mecha.Stunt;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

public class FixedHookPoint(FixedHookPointContext pointContext) : EntitySceneInteractPointBase, ISceneInteractTag, ISceneInteractHookSelectable, IEntitySceneInteractPoint, ISceneInteractPoint, ISelfManagedScenePointInteractState, IScenePointInteractState
{
	private readonly ISceneInteractHookClientBehavior ClientBehavior = pointContext.CreateClientBehavior();

	public override ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return pointContext.Capability.SearchStrategyType;
	}

	public override ESceneInteractType GetInteractType()
	{
		return pointContext.GetInteractType();
	}

	public override EntityHandle GetEntityHandle()
	{
		return pointContext.GetEntityHandle();
	}

	public override Vector? GetLocation()
	{
		return pointContext.GetLocation();
	}

	public GrapplingHookPointComponent? GetCompatibilityBackend()
	{
		return pointContext.GetCompatibilityBackend();
	}

	public HookInteractionRuntimeState? GetRuntimeState()
	{
		return pointContext.RuntimeState;
	}

	public override void Clear()
	{
		ClearInteractState();
		pointContext.Dispose();
		base.Clear();
	}

	public bool CheckCondition()
	{
		return pointContext.CheckCondition();
	}

	public bool CheckRoleMatch(EntityHandle role)
	{
		return pointContext.CheckRoleMatch(role);
	}

	public bool IsDisabled()
	{
		return pointContext.GetPointComponent()?.IsHookDisabled() ?? false;
	}

	public bool IsInCooldown()
	{
		return pointContext.GetCompatibilityBackend()?.IsInCd ?? false;
	}

	public bool IsInInvalidSceneItemState()
	{
		WorldEntity? entity = GetEntityHandle().Entity;
		SceneItemStateComponent sceneItemStateComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemStateComponent>() : null);
		if (!pointContext.Config.DisableAtCreateStage || sceneItemStateComponent == null || !sceneItemStateComponent.IsInState(SceneItemStateComponent.ESceneItemState.Born))
		{
			return sceneItemStateComponent?.IsInState(SceneItemStateComponent.ESceneItemState.Destroy) ?? false;
		}
		return true;
	}

	public bool WasRecentlyRenderedOnScreen()
	{
		return pointContext.GetCompatibilityBackend()?.WasRecentlyRenderOnScreen() ?? false;
	}

	public bool IsInRange(Vector roleLocation)
	{
		if (pointContext.Config.UseRangeComponent)
		{
			WorldEntity? entity = GetEntityHandle().Entity;
			if (entity == null)
			{
				return false;
			}
			return ((Entity)entity).GetComponent<RangeComponent>()?.IsOverlappingPlayer() == true;
		}
		Vector triggerLocation = pointContext.GetTriggerLocation();
		Vector location = GetLocation();
		if (triggerLocation == null || location == null)
		{
			return false;
		}
		double num = Vector.DistSquared(triggerLocation, roleLocation);
		EHookInteractorForm requiredForm = pointContext.Capability.RequiredForm;
		float? maxRadius = pointContext.Config.GetMaxRadius(requiredForm);
		bool flag = ((!maxRadius.HasValue || maxRadius.GetValueOrDefault() <= 0f) ? true : false);
		if (flag || num > (double)(maxRadius.Value * maxRadius.Value))
		{
			return false;
		}
		float? nonInteractiveInnerRadius = pointContext.Config.GetNonInteractiveInnerRadius(requiredForm);
		if ((!nonInteractiveInnerRadius.HasValue || nonInteractiveInnerRadius.GetValueOrDefault() <= 0f) ? true : false)
		{
			return true;
		}
		float value = nonInteractiveInnerRadius.Value;
		return Vector.DistSquared(location, roleLocation) >= (double)(value * value);
	}

	public bool IsInSectorAngle(Vector roleLocation)
	{
		return HookSectorAngleCheck.Passes(pointContext.Config, pointContext.Capability.RequiredForm, GetCompatibilityBackend(), roleLocation);
	}

	public int GetInteractTagId()
	{
		if (pointContext.Capability.RequiredForm == EHookInteractorForm.Mecha || GetInteractType() == ESceneInteractType.MechaPreInteractTransform)
		{
			return GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.机甲.定点钩锁.可用"];
		}
		return GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.定点钩索可用"];
	}

	public void SetInteractState(ScenePointInteractStateContext stateContext)
	{
		if (stateContext.IsInteracting)
		{
			ApplyHookPointState(EHookPointState.Interacting);
		}
		else if (stateContext.IsFocusedInteractPoint)
		{
			ApplyHookPointState(stateContext.IsFocusedInteractPointLegal ? EHookPointState.Interactive : EHookPointState.NonInteractive);
		}
		else
		{
			ClearInteractState();
		}
	}

	public int GetInteractStateTag()
	{
		return 0;
	}

	public void ClearInteractState()
	{
		pointContext.RuntimeState.ClearVisualState(this);
	}

	public Vector? GetBurrowTargetPos()
	{
		return pointContext.Config.BurrowTargetPos;
	}

	public MechStuntConfig? GetMechBehaviorConfig()
	{
		return pointContext.Config.MechBehaviorConfig;
	}

	public IMechHookAcceleration? GetMechHookAcceleration()
	{
		return pointContext.Config.MechHookAcceleration;
	}

	public bool ActivateSession(int skillId, EntityHandle currentRole)
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		WorldEntity entity = currentRole.Entity;
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid || entity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("TargetEntityId", GetEntityHandle().Id);
			buffer[1] = ("TargetEntityConfigId", compatibilityBackend?.EntityConfigId);
			buffer[2] = ("RoleEntityId", currentRole.Id);
			buffer[3] = ("SkillId", skillId);
			buffer[4] = ("Result", false);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[定点钩锁] Point Activate 失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		compatibilityBackend.BeHooked(skillId);
		RoleSceneInteractController.SendHookMovePush((Entity)(object)entity, compatibilityBackend);
		ClientBehavior.ExecuteClientHook();
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityId", GetEntityHandle().Id);
		buffer2[1] = ("TargetEntityConfigId", compatibilityBackend.EntityConfigId);
		buffer2[2] = ("RoleEntityId", currentRole.Id);
		buffer2[3] = ("SkillId", skillId);
		buffer2[4] = ("Result", true);
		instance2.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] Point Activate 成功", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public void EndSession(bool interrupted, long serverEntityId, ISceneInteractHookNetGateway net)
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", compatibilityBackend?.EntityConfigId);
		buffer[2] = ("ServerEntityId", serverEntityId);
		buffer[3] = ("Reason", interrupted ? "Interrupted" : "Completed");
		instance.Info((ELogModule)76, (ELogAuthor)80, "[定点钩锁] Point End", (ReadOnlySpan<(string, object)>)buffer);
		if (serverEntityId != 0L)
		{
			net.SendHookExitRequest(serverEntityId, interrupted);
		}
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid)
		{
			pointContext.RuntimeState.ClearVisualState(this);
			return;
		}
		if (interrupted)
		{
			ClientBehavior.ExecuteClientMidway();
		}
		else
		{
			ClientBehavior.ExecuteClientEndpoint();
		}
		ClearInteractState();
		if (interrupted)
		{
			return;
		}
		if (compatibilityBackend.WillBeDestroyedAfterHook)
		{
			if (serverEntityId != 0L)
			{
				net.SendHookFinishRequest(serverEntityId);
			}
		}
		else if (compatibilityBackend.WillBeHideAfterHook)
		{
			CreatureController.Instance.SetEntityEnable(((EntityComponent)compatibilityBackend).Entity, enable: false, "FixedHook completed", sync: true);
		}
	}

	private void ApplyHookPointState(EHookPointState state)
	{
		pointContext.RuntimeState.ApplyVisualState(this, state);
	}
}
