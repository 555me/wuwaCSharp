using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.LevelGamePlay.SceneInteractHook.FixedHook;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;

internal static class FixedHookCommitValidator
{
	public static bool CanCommit(FixedHookPoint hook, int pointId, EntityHandle currentRole, Vector roleLocation, int skillId)
	{
		if (!CanCommitPoint(hook, pointId, currentRole, roleLocation))
		{
			return false;
		}
		WorldEntity? entity = currentRole.Entity;
		if (entity == null || ((Entity)entity).GetComponent<CharacterSkillComponent>()?.IsCanUseSkill(skillId) != true)
		{
			return LogRejected(hook, currentRole, "技能不可用");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("PointId", pointId);
		buffer[1] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[2] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
		buffer[3] = ("RoleEntityId", currentRole.Id);
		buffer[4] = ("SkillId", skillId);
		buffer[5] = ("Result", true);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 提交门禁通过", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public static bool CanCommitPoint(FixedHookPoint hook, int pointId, EntityHandle currentRole, Vector roleLocation)
	{
		WorldEntity entity = hook.GetEntityHandle().Entity;
		WorldEntity entity2 = currentRole.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (SceneInteractPointManager.Instance.GetPoint(pointId) != hook || SceneInteractPointManager.Instance.GetPointId(hook) != pointId)
		{
			return LogRejected(hook, currentRole, "交互点未注册或Id不一致");
		}
		if (!hook.GetEntityHandle().Valid || entity == null || !((ObjectBase)entity).Valid)
		{
			return LogRejected(hook, currentRole, "交互点实体无效");
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return LogRejected(hook, currentRole, "交互点实体正在移除");
		}
		if (hook.IsDisabled())
		{
			return LogRejected(hook, currentRole, "服务端禁用");
		}
		if (hook.IsInCooldown())
		{
			return LogRejected(hook, currentRole, "交互点冷却中");
		}
		if (hook.IsInInvalidSceneItemState())
		{
			return LogRejected(hook, currentRole, "场景物状态不可交互");
		}
		if (!hook.CheckCondition())
		{
			return LogRejected(hook, currentRole, "配置条件不满足");
		}
		if (!hook.CheckRoleMatch(currentRole))
		{
			return LogRejected(hook, currentRole, "角色不匹配");
		}
		if (!SceneInteractHookSearchStrategyBase.PassesRecentlyRenderedCheck(hook))
		{
			return LogRejected(hook, currentRole, "目标最近未渲染");
		}
		if (!SceneInteractScreenCheckUtils.IsLocationInScreen(hook.GetLocation()))
		{
			return LogRejected(hook, currentRole, "目标不在屏幕内");
		}
		if (!hook.IsInRange(roleLocation))
		{
			return LogRejected(hook, currentRole, "目标不在交互距离内");
		}
		if (!hook.IsInSectorAngle(roleLocation))
		{
			return LogRejected(hook, currentRole, "目标不在交互角度内");
		}
		if (characterActorComponent == null || !characterActorComponent.IsAutonomousProxy)
		{
			return LogRejected(hook, currentRole, "当前角色不是主控端");
		}
		if (entity2 != null && ((Entity)entity2).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.驾驶载具"]) == true)
		{
			return LogRejected(hook, currentRole, "当前角色正在驾驶载具");
		}
		ESceneInteractSearchStrategyType? pointStrategyType = hook.GetPointStrategyType();
		if (!pointStrategyType.HasValue || !((FixedHookSearchStrategy)SceneInteractSearchStrategyRegistry.Instance.GetStrategyByType(pointStrategyType.Value)).IsTraceClear(hook, currentRole, roleLocation))
		{
			return LogRejected(hook, currentRole, "提交前射线检测被阻挡");
		}
		return true;
	}

	public static bool CanHandoff(FixedHookPoint hook, int pointId, EntityHandle mechaRole)
	{
		WorldEntity entity = hook.GetEntityHandle().Entity;
		if (SceneInteractPointManager.Instance.GetPoint(pointId) != hook || SceneInteractPointManager.Instance.GetPointId(hook) != pointId)
		{
			return LogHandoffRejected(hook, mechaRole, "交互点未注册或Id不一致");
		}
		if (!hook.GetEntityHandle().Valid || entity == null || !((ObjectBase)entity).Valid)
		{
			return LogHandoffRejected(hook, mechaRole, "交互点实体无效");
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return LogHandoffRejected(hook, mechaRole, "交互点实体正在移除");
		}
		if (hook.IsDisabled())
		{
			return LogHandoffRejected(hook, mechaRole, "服务端禁用");
		}
		if (hook.IsInCooldown())
		{
			return LogHandoffRejected(hook, mechaRole, "交互点冷却中");
		}
		if (hook.IsInInvalidSceneItemState())
		{
			return LogHandoffRejected(hook, mechaRole, "场景物状态不可交互");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PointId", pointId);
		buffer[1] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[2] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
		buffer[3] = ("RoleEntityId", mechaRole.Id);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 交接门禁通过", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private static bool LogHandoffRejected(FixedHookPoint hook, EntityHandle mechaRole, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
		buffer[2] = ("RoleEntityId", mechaRole.Id);
		buffer[3] = ("Reason", reason);
		instance.Warn((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 交接门禁失败", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	private static bool LogRejected(FixedHookPoint hook, EntityHandle currentRole, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", hook.GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", hook.GetCompatibilityBackend()?.EntityConfigId);
		buffer[2] = ("RoleEntityId", currentRole.Id);
		buffer[3] = ("Reason", reason);
		instance.Warn((ELogModule)31, (ELogAuthor)80, "[定点钩锁] 提交门禁失败", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}
}
