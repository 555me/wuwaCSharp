using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;

public class SpecialSkillAogusita(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private readonly EBattleUiChild[] hideBattleUiChildren = new EBattleUiChild[13]
	{
		EBattleUiChild.Common,
		EBattleUiChild.ExitButton,
		EBattleUiChild.HomeButton,
		EBattleUiChild.TopButton,
		EBattleUiChild.MiniMap,
		EBattleUiChild.Mission,
		EBattleUiChild.Chat,
		EBattleUiChild.Formation,
		EBattleUiChild.GamepadFormation,
		EBattleUiChild.InteractionHint,
		EBattleUiChild.SilentAreaView,
		EBattleUiChild.SilentAreaInfoPanel,
		EBattleUiChild.Score
	};

	private const int PASSIVE_SKILL_ID = 1306666;

	private const long JUMP_FORWARD = 100003L;

	private const long JUMP_BACKWARD = 100004L;

	private CharacterActorComponent? ActorComp;

	private CharacterInputComponent? InputComp;

	private BaseSkillComponent? SkillComp;

	private ITagTask? HideUiListener;

	private bool IsInHideUiState;

	private bool IsUiVisible = true;

	public override void OnStart()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		SkillComp = entity.GetComponent<BaseSkillComponent>();
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe)
		{
			InputComp = entity.GetComponent<CharacterInputComponent>();
			HideUiListener = entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1AogusitaMd10011.战斗逻辑.大循环充能X"], OnHideUiStateChanged);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Add<int?>(EEventName.CommonQteStart, OnCommonQteStart);
			EventSystem.Instance.AddWithTarget(entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		}
		EventSystem.Instance.AddWithTarget<int, bool>(entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
	}

	public override void OnEnd()
	{
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe && IsInHideUiState)
		{
			SetUiVisible(visible: true);
		}
		HideUiListener?.EndTask();
		HideUiListener = null;
		if (EventSystem.Instance.Has(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole)))
		{
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
		if (EventSystem.Instance.Has(EEventName.CommonQteStart, (Delegate)new Action<int?>(OnCommonQteStart)))
		{
			EventSystem.Instance.Remove<int?>(EEventName.CommonQteStart, OnCommonQteStart);
		}
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)SpecialSkillComponent).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)SpecialSkillComponent).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		}
		EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)SpecialSkillComponent).Entity, EEventName.CharBeforeSkillWithTarget, OnCharBeforeSkill);
	}

	private void OnHideUiStateChanged(int tagId, bool bTagExists)
	{
		IsInHideUiState = bTagExists;
		if (((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id == ((ObjectBase)(SceneTeamModel.Instance?.GetCurrentEntity?.Entity?)).Id)
		{
			SetUiVisible(!bTagExists);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		int id = ((ObjectBase)((EntityComponent)SpecialSkillComponent).Entity).Id;
		WorldEntity? entity = newEntity.Entity;
		if (entity != null && ((ObjectBase)entity).Id == id)
		{
			if (IsInHideUiState)
			{
				SetUiVisible(visible: false);
			}
		}
		else if (oldEntity != null && ((ObjectBase)(oldEntity.Entity?)).Id == id)
		{
			SetUiVisible(visible: true);
		}
	}

	private void OnRoleDead()
	{
		SetUiVisible(visible: true);
	}

	private void OnCommonQteStart(int? handleId)
	{
		SkillComp.EndSkill(1306666, "触发通用QTE，终止奥古斯塔时停被动技能");
	}

	private void SetUiVisible(bool visible)
	{
		if (IsUiVisible != visible)
		{
			IsUiVisible = visible;
			BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.SpecialSkill, hideBattleUiChildren, visible);
			InputComp?.SetOnlyAllowFightInput(!visible);
		}
	}

	private void OnCharBeforeSkill(int skillId, bool isAutonomousProxy)
	{
		if (WorldConfig.Instance.GetRoleCommonSkillRowNames().Contains(skillId.ToString()) && (long)skillId != 100003 && (long)skillId != 100004)
		{
			SkillComp.EndSkill(1306666, "触发公共技能，终止奥古斯塔时停被动技能");
		}
	}
}
