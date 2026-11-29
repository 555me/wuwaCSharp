using System;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using CSharpScript.Game.Common.Event;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.Mecha;

public class CodeSkill_Mecha_PreInteractTransform : CodeSkillBase
{
	private const float TRANSFORM_TIMEOUT_MS = 5000f;

	private static readonly int NotHideRoleTagId = GameplayTagDefine.EGameplayTagId["角色.Common.切人不隐藏"];

	private global::Skill? ActiveSkill;

	private bool HandoffAccepted;

	private int ReadyMechaEntityId;

	private TimerHandle? ResolveTimer;

	private long SessionToken;

	private bool Subscribed;

	private bool TagAdded;

	private TimerHandle? TransformTimeoutTimer;

	public CodeSkill_Mecha_PreInteractTransform(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(global::Skill skill)
	{
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected Obj, but got Unknown
		TagAdded = false;
		Subscribed = false;
		HandoffAccepted = false;
		ReadyMechaEntityId = 0;
		ClearTimers();
		ActiveSkill = skill;
		SessionToken = 0L;
		if (!SceneInteractHookFacade.TryGetPreInteractTransformToken(((ObjectBase)Entity).Id, out SessionToken))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲前置变身: 没有有效的 Session Token", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		if (!SceneInteractHookFacade.IsPreInteractTransformPending(SessionToken, ((ObjectBase)Entity).Id))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleEntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("SessionToken", SessionToken);
			instance.Warn((ELogModule)29, (ELogAuthor)80, "[CodeSkill_Mecha_PreInteractTransform] 待交接目标已失效,放弃变身", (ReadOnlySpan<(string, object)>)buffer);
			EndSelf(skill);
			return;
		}
		CreatureDataComponent component = Entity.GetComponent<CreatureDataComponent>();
		if (component == null || component.IsMecha())
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲前置变身: 自身已是机甲或缺少实体数据组件", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		EntityHandle? playerMecha = CharacterUtils.GetPlayerMecha();
		long num = playerMecha?.CreatureDataId ?? 0;
		if (playerMecha == null || !playerMecha.Valid || num == 0L)
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲前置变身: 玩家没有可用机甲", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		Entity.GetComponent<BaseTagComponent>()?.TagContainer.UpdateExactTag(ETagChannel.Common, NotHideRoleTagId, 1);
		TagAdded = true;
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		Subscribed = true;
		TransformTimeoutTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			OnTransformTimeout();
		}), 5000f, (Stat)null, (string)null, true, 1f);
		CooperationController.Instance.TryCooperate(num, new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = true,
			UseGoBattleSkill = false
		});
		if (ActiveSkill == skill && skill.Active && ReadyMechaEntityId == 0 && !SceneTeamModel.Instance.ChangingRole)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("RoleEntityId", ((ObjectBase)Entity).Id);
			buffer2[1] = ("SessionToken", SessionToken);
			instance2.Warn((ELogModule)29, (ELogAuthor)80, "[CodeSkill_Mecha_PreInteractTransform] 请求机甲上场未生效,变身失败", (ReadOnlySpan<(string, object)>)buffer2);
			ScheduleResolve();
		}
	}

	public override void OnEnd(global::Skill skill)
	{
		ClearTimers();
		if (Subscribed)
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			Subscribed = false;
		}
		if (TagAdded)
		{
			Entity.GetComponent<BaseTagComponent>()?.TagContainer.UpdateExactTag(ETagChannel.Common, NotHideRoleTagId, -1);
			TagAdded = false;
		}
		if (!HandoffAccepted && SessionToken != 0L)
		{
			SceneInteractHookFacade.NotifyPreInteractTransformAborted(SessionToken, ((ObjectBase)Entity).Id);
		}
		ActiveSkill = null;
		SessionToken = 0L;
		HandoffAccepted = false;
		ReadyMechaEntityId = 0;
	}

	private void OnChangeRole(EntityHandle newRole, EntityHandle? oldRole)
	{
		global::Skill activeSkill = ActiveSkill;
		if (activeSkill != null && activeSkill.Active && ReadyMechaEntityId == 0 && oldRole?.Id == ((ObjectBase)Entity).Id && SceneInteractHookFacade.IsPreInteractTransformPending(SessionToken, ((ObjectBase)Entity).Id))
		{
			WorldEntity? entity = newRole.Entity;
			if (entity != null && ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha() == true)
			{
				ReadyMechaEntityId = newRole.Id;
				ScheduleResolve();
			}
		}
	}

	private void ScheduleResolve()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		if (ResolveTimer == null)
		{
			ResolveTimer = TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				OnResolveNextFrame();
			}), (Stat)null, (string)null);
		}
	}

	private void OnResolveNextFrame()
	{
		ResolveTimer = null;
		global::Skill activeSkill = ActiveSkill;
		if (activeSkill == null || !activeSkill.Active || !SceneInteractHookFacade.IsPreInteractTransformPending(SessionToken, ((ObjectBase)Entity).Id))
		{
			return;
		}
		if (ReadyMechaEntityId != 0)
		{
			EMechaPreInteractHandoffResult eMechaPreInteractHandoffResult = SceneInteractHookFacade.NotifyMechaReadyForInteractHandoff(SessionToken, ((ObjectBase)Entity).Id, ReadyMechaEntityId);
			HandoffAccepted = eMechaPreInteractHandoffResult == EMechaPreInteractHandoffResult.Accepted;
			if (!HandoffAccepted)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("RoleEntityId", ((ObjectBase)Entity).Id);
				buffer[1] = ("MechaEntityId", ReadyMechaEntityId);
				buffer[2] = ("SessionToken", SessionToken);
				buffer[3] = ("Result", eMechaPreInteractHandoffResult);
				instance.Warn((ELogModule)29, (ELogAuthor)80, "[CodeSkill_Mecha_PreInteractTransform] 机甲就绪通知未被接受", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		EndSelf(activeSkill);
	}

	private void OnTransformTimeout()
	{
		TransformTimeoutTimer = null;
		global::Skill activeSkill = ActiveSkill;
		if (activeSkill != null && activeSkill.Active && !HandoffAccepted && ReadyMechaEntityId == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("RoleEntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("SessionToken", SessionToken);
			instance.Warn((ELogModule)29, (ELogAuthor)80, "[CodeSkill_Mecha_PreInteractTransform] 等待换角超时,变身失败", (ReadOnlySpan<(string, object)>)buffer);
			EndSelf(activeSkill);
		}
	}

	private void ClearTimers()
	{
		if (TransformTimeoutTimer != null)
		{
			TimerSystem.Instance.Remove(TransformTimeoutTimer);
			TransformTimeoutTimer = null;
		}
		if (ResolveTimer != null)
		{
			TimerSystem.Instance.Remove(ResolveTimer);
			ResolveTimer = null;
		}
	}
}
