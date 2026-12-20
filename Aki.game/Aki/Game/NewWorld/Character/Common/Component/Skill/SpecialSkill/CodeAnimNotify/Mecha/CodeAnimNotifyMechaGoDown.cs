using System;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeAnimNotify.Mecha;

public class CodeAnimNotifyMechaGoDown : CodeAnimNotifyBase<SpecialSkillMecha>
{
	public const string EventName = "MechaGoDown";

	private const string PAYLOAD_KEY_ROLE_SKILL_ID = "RoleSkillId";

	public CodeAnimNotifyMechaGoDown(SpecialSkillMecha specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnNotify(FKuroCodeFunctionPayload payload)
	{
		Entity ownerEntity = SpecialSkill.GetOwnerEntity();
		CharacterActorComponent component = ownerEntity.GetComponent<CharacterActorComponent>();
		if (component == null || !((EntityComponent)component).Valid || !component.IsAutonomousProxy)
		{
			return;
		}
		CreatureDataComponent component2 = ownerEntity.GetComponent<CreatureDataComponent>();
		if (component2 == null || !component2.IsMecha())
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ownerEntity, "机甲下机帧事件：自身不是机甲类型", default(ReadOnlySpan<(string, object)>));
			return;
		}
		long creatureDataId = component2.GetCreatureDataId();
		long? num = ownerEntity.GetComponent<MechaPerformComponent>()?.GetDriver();
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲下机帧事件:未找到驾驶员信息,尝试寻找队伍中第一个可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)creatureDataId)));
			num = SceneTeamModel.Instance.FindFirstItemCanGoBattle();
		}
		if (!num.HasValue || num.Value == 0L)
		{
			Log.Instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲下机帧事件:未找到驾驶员信息, 队伍中无可用角色", new ReadOnlySpan<(string, object)>(("mecha CreatureId", (object)creatureDataId)));
			return;
		}
		CooperationParams cooperationParams = null;
		cooperationParams = ((!FormationDataController.Instance.GlobalIsInFight) ? new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = true,
			UseGoBattleSkill = false
		} : new CooperationParams
		{
			Source = ECooperationActionSource.MechaCommonSkill,
			ForceInheritTransform = true,
			UseGoBattleSkill = true,
			ShouldAiPossess = true
		});
		CooperationController.Instance.TryCooperate(num.Value, cooperationParams);
		FixDriverLocationToGround(num.Value);
		TryUseRoleSkill(num.Value, payload);
	}

	private static void FixDriverLocationToGround(long driverCreatureId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(driverCreatureId)?.Entity;
		CharacterActorComponent characterActorComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid && characterActorComponent.FixSwitchLocation("机甲下机.地面修正", showLog: true, ignoreHalfHeight: true))
		{
			characterActorComponent.Actor.KuroSetMovementMode(new SetMovementModeInfo
			{
				Mode = (EMovementMode)1,
				CustomMode = 0,
				Context = "[CodeAnimNotifyMechaGoDown.OnNotify]"
			});
		}
	}

	private void TryUseRoleSkill(long driverCreatureId, FKuroCodeFunctionPayload payload)
	{
		int num = default;
		if (payload.IntValues.TryGetValue("RoleSkillId", ref num) && num > 0)
		{
			WorldEntity? worldEntity = CreatureModel.Instance.GetEntity(driverCreatureId)?.Entity;
			BaseSkillComponent baseSkillComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseSkillComponent>() : null);
			if (baseSkillComponent == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("driver CreatureId", driverCreatureId);
				buffer[1] = ("roleSkillId", num);
				instance.Warn((ELogModule)357, (ELogAuthor)114, "机甲下机帧事件:驾驶员技能组件缺失，无法使用下机技能", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				baseSkillComponent.BeginSkill(num, new SkillParam
				{
					Reason = "CodeAnimNotifyMechaGoDown"
				});
			}
		}
	}
}
