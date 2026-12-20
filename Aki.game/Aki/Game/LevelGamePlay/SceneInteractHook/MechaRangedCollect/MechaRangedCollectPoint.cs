using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;

namespace Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

public class MechaRangedCollectPoint(MechaRangedCollectPointContext pointContext) : EntitySceneInteractPointBase, ISceneInteractTag, ISceneInteractHookSelectable, IEntitySceneInteractPoint, ISceneInteractPoint, ISelfManagedScenePointInteractState, IScenePointInteractState
{
	private readonly MechaRangedCollectExecutor Executor = new MechaRangedCollectExecutor();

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
		Executor.Clear();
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
		if (!pointContext.Config.SharedConfig.DisableAtCreateStage || sceneItemStateComponent == null || !sceneItemStateComponent.IsInState(SceneItemStateComponent.ESceneItemState.Born))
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
		if (pointContext.Config.SharedConfig.UseRangeComponent)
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
		float? maxRadius = pointContext.Config.SharedConfig.GetMaxRadius(EHookInteractorForm.Mecha);
		bool flag = ((!maxRadius.HasValue || maxRadius.GetValueOrDefault() <= 0f) ? true : false);
		if (flag || num > (double)(maxRadius.Value * maxRadius.Value))
		{
			return false;
		}
		float? nonInteractiveInnerRadius = pointContext.Config.SharedConfig.GetNonInteractiveInnerRadius(EHookInteractorForm.Mecha);
		if ((!nonInteractiveInnerRadius.HasValue || nonInteractiveInnerRadius.GetValueOrDefault() <= 0f) ? true : false)
		{
			return true;
		}
		float value = nonInteractiveInnerRadius.Value;
		return Vector.DistSquared(location, roleLocation) >= (double)(value * value);
	}

	public bool IsInSectorAngle(Vector roleLocation)
	{
		return HookSectorAngleCheck.Passes(pointContext.Config.SharedConfig, pointContext.Capability.RequiredForm, GetCompatibilityBackend(), roleLocation);
	}

	public int GetInteractTagId()
	{
		return GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.机甲.远程采集.可用"];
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

	private void ApplyHookPointState(EHookPointState state)
	{
		pointContext.RuntimeState.ApplyVisualState(this, state);
	}

	public bool ActivateSession(int skillId)
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("TargetEntityId", GetEntityHandle().Id);
			buffer[1] = ("TargetEntityConfigId", compatibilityBackend?.EntityConfigId);
			buffer[2] = ("SkillId", skillId);
			buffer[3] = ("Result", false);
			instance.Warn((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] Point Activate 失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		compatibilityBackend.BeHooked(skillId);
		pointContext.ExecuteClientActions(FixHookClientLevelEventExecutor.EHookPointStage.ClientHook);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("TargetEntityId", GetEntityHandle().Id);
		buffer2[1] = ("TargetEntityConfigId", compatibilityBackend.EntityConfigId);
		buffer2[2] = ("SkillId", skillId);
		buffer2[3] = ("Result", true);
		instance2.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] Point Activate 成功", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public bool TryExecuteRangedCollect(SceneInteractCommitContext commitContext, MechaRangedCollectNetGateway net, Func<bool> tryAcceptCollectSucceeded, Func<bool> canHandleCollectFailed, Action onCollectFailed)
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		WorldEntity entity = commitContext.CurrentRoleHandle.Entity;
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid || entity == null)
		{
			return false;
		}
		bool flag = Executor.Execute((Entity)(object)entity, compatibilityBackend, net, GetEntityHandle().Id, tryAcceptCollectSucceeded, canHandleCollectFailed, onCollectFailed);
		if (flag)
		{
			RoleSceneInteractController.SendPullCollectionPush((Entity)(object)entity, compatibilityBackend);
		}
		return flag;
	}

	public void EndSession(bool interrupted, long serverEntityId, MechaRangedCollectNetGateway net)
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", compatibilityBackend?.EntityConfigId);
		buffer[2] = ("ServerEntityId", serverEntityId);
		buffer[3] = ("Reason", interrupted ? "Interrupted" : "Completed");
		instance.Info((ELogModule)76, (ELogAuthor)80, "[机甲远程采集] Point End", (ReadOnlySpan<(string, object)>)buffer);
		if (interrupted && compatibilityBackend != null && ((EntityComponent)compatibilityBackend).Valid)
		{
			compatibilityBackend.StopRangedCollectMove();
		}
		if (compatibilityBackend == null || !((EntityComponent)compatibilityBackend).Valid)
		{
			if (serverEntityId != 0L)
			{
				net.SendHookExit(serverEntityId, interrupted);
			}
			pointContext.RuntimeState.ClearVisualState(this);
			return;
		}
		pointContext.ExecuteClientActions(interrupted ? FixHookClientLevelEventExecutor.EHookPointStage.ClientMidway : FixHookClientLevelEventExecutor.EHookPointStage.ClientEndpoint);
		if (serverEntityId != 0L)
		{
			net.SendHookExit(serverEntityId, interrupted);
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
				net.SendHookFinish(serverEntityId);
			}
		}
		else if (compatibilityBackend.WillBeHideAfterHook)
		{
			CreatureController.Instance.SetEntityEnable(((EntityComponent)compatibilityBackend).Entity, enable: false, "MechaRangedCollect completed", sync: true);
		}
	}

	public void RollbackCollectFailure()
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		if (compatibilityBackend != null && ((EntityComponent)compatibilityBackend).Valid && compatibilityBackend.RangedCollectWithProgress)
		{
			LevelGeneralCommons.RollbackDestroyState(compatibilityBackend.EntityConfigId, GameplayTagDefine.EGameplayTagId["关卡.Common.状态.常态"]);
		}
	}

	public void ApplyCollectSuccess()
	{
		GrapplingHookPointComponent compatibilityBackend = pointContext.GetCompatibilityBackend();
		if (compatibilityBackend != null && ((EntityComponent)compatibilityBackend).Valid && compatibilityBackend.RangedCollectWithProgress)
		{
			LevelGeneralCommons.ChangeToDestroyState(compatibilityBackend.EntityConfigId);
		}
	}
}
