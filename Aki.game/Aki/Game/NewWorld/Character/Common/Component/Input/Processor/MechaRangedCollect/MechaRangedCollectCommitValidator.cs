using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.LevelGamePlay.SceneInteractHook.MechaRangedCollect;

namespace Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;

internal static class MechaRangedCollectCommitValidator
{
	public static bool CanCommit(MechaRangedCollectPoint point, int pointId, EntityHandle currentRole, Vector roleLocation, int skillId)
	{
		WorldEntity entity = point.GetEntityHandle().Entity;
		WorldEntity entity2 = currentRole.Entity;
		CharacterActorComponent characterActorComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
		if (SceneInteractPointManager.Instance.GetPoint(pointId) != point || SceneInteractPointManager.Instance.GetPointId(point) != pointId)
		{
			return LogRejected(point, currentRole, "交互点未注册或Id不一致");
		}
		if (!point.GetEntityHandle().Valid || entity == null || !((ObjectBase)entity).Valid)
		{
			return LogRejected(point, currentRole, "交互点实体无效");
		}
		CreatureDataComponent component = ((Entity)entity).GetComponent<CreatureDataComponent>();
		if (component != null && component.GetRemoveState())
		{
			return LogRejected(point, currentRole, "交互点实体正在移除");
		}
		if (point.IsDisabled())
		{
			return LogRejected(point, currentRole, "服务端禁用");
		}
		if (point.IsInCooldown())
		{
			return LogRejected(point, currentRole, "交互点冷却中");
		}
		if (point.IsInInvalidSceneItemState())
		{
			return LogRejected(point, currentRole, "场景物状态不可交互");
		}
		if (!point.CheckCondition())
		{
			return LogRejected(point, currentRole, "配置条件不满足");
		}
		if (!point.CheckRoleMatch(currentRole))
		{
			return LogRejected(point, currentRole, "角色不匹配");
		}
		if (!SceneInteractHookSearchStrategyBase.PassesRecentlyRenderedCheck(point))
		{
			return LogRejected(point, currentRole, "目标最近未渲染");
		}
		if (!SceneInteractScreenCheckUtils.IsLocationInScreen(point.GetLocation()))
		{
			return LogRejected(point, currentRole, "目标不在屏幕内");
		}
		if (!point.IsInRange(roleLocation))
		{
			return LogRejected(point, currentRole, "目标不在交互距离内");
		}
		if (!point.IsInSectorAngle(roleLocation))
		{
			return LogRejected(point, currentRole, "目标不在交互角度内");
		}
		if (characterActorComponent == null || !characterActorComponent.IsAutonomousProxy)
		{
			return LogRejected(point, currentRole, "当前角色不是主控端");
		}
		if (entity2 == null || ((Entity)entity2).GetComponent<CharacterSkillComponent>()?.IsCanUseSkill(skillId) != true)
		{
			return LogRejected(point, currentRole, "技能不可用");
		}
		if (!((MechaRangedCollectSearchStrategy)SceneInteractSearchStrategyRegistry.Instance.GetStrategyByType(ESceneInteractSearchStrategyType.MechaRangedCollect)).IsTraceClear(point, currentRole, roleLocation))
		{
			return LogRejected(point, currentRole, "提交前射线检测被阻挡");
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray6<(string, object)> buffer = default;
		buffer[0] = ("PointId", pointId);
		buffer[1] = ("TargetEntityId", point.GetEntityHandle().Id);
		buffer[2] = ("TargetEntityConfigId", point.GetCompatibilityBackend()?.EntityConfigId);
		buffer[3] = ("RoleEntityId", currentRole.Id);
		buffer[4] = ("SkillId", skillId);
		buffer[5] = ("Result", true);
		instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 提交门禁全部通过", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	private static bool LogRejected(MechaRangedCollectPoint point, EntityHandle currentRole, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("TargetEntityId", point.GetEntityHandle().Id);
		buffer[1] = ("TargetEntityConfigId", point.GetCompatibilityBackend()?.EntityConfigId);
		buffer[2] = ("RoleEntityId", currentRole.Id);
		buffer[3] = ("Reason", reason);
		instance.Warn((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 提交门禁失败", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}
}
