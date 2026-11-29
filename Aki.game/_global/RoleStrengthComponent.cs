using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class RoleStrengthComponent : EntityComponent, IStaticVariableResetter
{
	public const float STRENGTH_TOLERANCE = 0.01f;

	public static float ForbidStrengthRecoveryTimeExtra;

	private CharacterActorComponent? ActorComp;

	private CharacterBuffComponent? BuffComp;

	private BaseTagComponent? TagComponent;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private CreatureDataComponent? CreatureDataComponent;

	private int StrengthDecreaseGe;

	private int StrengthForbiddenGe;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	static RoleStrengthComponent()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		BuffComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterBuffComponent>();
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterUnifiedStateComponent>();
		CreatureDataComponent = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>();
		StrengthForbiddenGe = -1;
		InitStartingGameplayEffect();
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, MoveStateChangeHandler);
		EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, PositionStateChangeHandler);
		EventSystem.Instance.AddWithTarget<long>(((EntityComponent)this).Entity, EEventName.CharSwimStrengthChanged, SwimStrengthChangeHandler);
		FormationAttributeController.Instance.AddThresholdListener(EFormationAttributeId.Strength, StrengthEmptyCallback, 0f, 0f, "Strength.RoleStrengthComponent");
		FormationAttributeController.Instance.AddThresholdListener(EFormationAttributeId.SoarStrength, SoarStrengthEmptyCallback, 0f, 0f, "Strength.RoleStrengthComponent");
		TagComponent?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.钩锁"], CheckDrowning);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, MoveStateChangeHandler);
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, PositionStateChangeHandler);
		FormationAttributeController.Instance.RemoveThresholdListener(EFormationAttributeId.Strength, StrengthEmptyCallback);
		FormationAttributeController.Instance.RemoveThresholdListener(EFormationAttributeId.SoarStrength, SoarStrengthEmptyCallback);
		TagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.钩锁"], CheckDrowning);
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, StateInheritHandle);
		EventSystem.Instance.RemoveWithTarget<long>(((EntityComponent)this).Entity, EEventName.CharSwimStrengthChanged, SwimStrengthChangeHandler);
		return true;
	}

	private void InitStartingGameplayEffect()
	{
	}

	private void StrengthEmptyCallback(EFormationAttributeId attrId, bool inInterval, float currentRatio)
	{
		if (CreatureDataComponent?.GetPlayerId() != CreatureModel.Instance.GetPlayerId() || !inInterval)
		{
			return;
		}
		switch (UnifiedStateComponent.PositionState)
		{
		case ECharPositionState.Ground:
			if (UnifiedStateComponent.MoveState == ECharMoveState.Sprint)
			{
				UnifiedStateComponent.SetMoveState(ECharMoveState.Run);
			}
			EmptyStrengthPunish();
			break;
		case ECharPositionState.Climb:
		case ECharPositionState.Floating:
			EmptyStrengthPunish();
			break;
		case ECharPositionState.Air:
			if (UnifiedStateComponent.MoveState == ECharMoveState.Glide)
			{
				CharacterGlideComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>();
				if (((EntityComponent)component).Valid)
				{
					component.ExitGlideState("Strength");
				}
			}
			EmptyStrengthPunish();
			break;
		case ECharPositionState.Water:
			CheckDrowning();
			break;
		case ECharPositionState.MechAllTerrain:
			EmptyStrengthPunish();
			break;
		case ECharPositionState.Ski:
		case ECharPositionState.Ride:
		case ECharPositionState.RailSlide:
			break;
		}
	}

	private void CheckDrowning()
	{
		if (UnifiedStateComponent.PositionState == ECharPositionState.Water)
		{
			BaseTagComponent? tagComponent = TagComponent;
			if ((tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.钩锁"])) && SceneTeamModel.Instance?.GetCurrentEntity?.Id == ((ObjectBase)((EntityComponent)this).Entity).Id && FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) < 0.01f)
			{
				((EntityComponent)this).Entity.CheckGetComponent<RoleDeathComponent>()?.Drowning();
			}
		}
	}

	private void CheckDrowning(int tagId, bool tagExist)
	{
		CheckDrowning();
	}

	private void SoarStrengthEmptyCallback(EFormationAttributeId attrId, bool inInterval, float currentRatio)
	{
		if (CreatureDataComponent?.GetPlayerId() == CreatureModel.Instance.GetPlayerId() && inInterval)
		{
			CharacterUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent != null && unifiedStateComponent.MoveState == ECharMoveState.Soar)
			{
				((EntityComponent)this).Entity.GetComponent<CharacterGlideComponent>()?.ExitSoarState((EMovementMode)3, "Strength");
			}
		}
	}

	private void MoveStateChangeHandler(ECharMoveState oldState, ECharMoveState newState)
	{
		if (UnifiedStateComponent.PositionState != ECharPositionState.Water && ActorComp.IsMoveAutonomousProxy)
		{
			NewMoveStateStrengthDecrease(newState);
		}
	}

	private void SwimStrengthChangeHandler(long newBuff)
	{
		BuffComp.RemoveBuffByHandle(StrengthDecreaseGe);
		if (newBuff != 0L)
		{
			UpdateStrengthDecrease(newBuff);
		}
	}

	private void PositionStateChangeHandler(ECharPositionState oldState, ECharPositionState newState)
	{
		float value = FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength);
		if (oldState == ECharPositionState.Water)
		{
			BuffComp.RemoveBuffByHandle(StrengthDecreaseGe);
		}
		if (newState == ECharPositionState.Water && value < 0.01f)
		{
			CheckDrowning();
		}
		ClearStrengthForbiddenGe();
		switch (newState)
		{
		case ECharPositionState.Air:
		{
			CharacterBuffComponent? buffComp = BuffComp;
			if (buffComp != null && buffComp.HasBuffAuthority())
			{
				BuffComp.AddBuff(3009L, new AddBuffParam
				{
					InstigatorId = BuffComp.CreatureDataId,
					Reason = "进入空中状态"
				});
			}
			AddStrengthForbiddenGe(3010L);
			break;
		}
		case ECharPositionState.Water:
			AddStrengthForbiddenGe(3011L);
			break;
		case ECharPositionState.Climb:
			AddStrengthForbiddenGe(3011L);
			break;
		case ECharPositionState.Ground:
			ClearStrengthForbiddenGe();
			break;
		}
	}

	private void StateInheritHandle(Entity oldEntity, bool notInheritMoveAndAnim)
	{
	}

	public void EmptyStrengthPunish()
	{
		if (BuffComp.HasBuffAuthority() && BuffComp.GetBuffTotalStackById(3023L) < 1)
		{
			BuffComp.AddBuff(3023L, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = "体力耗尽"
			});
		}
		TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冲刺保持"]);
	}

	public void UpdateStrengthDecrease(long decreaseBuffId)
	{
		StrengthDecreaseGe = BuffComp.AddBuffLocal(decreaseBuffId, new AddBuffParam
		{
			InstigatorId = BuffComp.CreatureDataId,
			Reason = "RoleStrengthComponent.UpdateStrengthDecrease"
		});
	}

	private void AddStrengthForbiddenGe(long buffId)
	{
		StrengthForbiddenGe = BuffComp.AddBuffLocal(buffId, new AddBuffParam
		{
			InstigatorId = BuffComp.CreatureDataId,
			Reason = "RoleStrengthComponent.ToggleStrengthForbiddenGe"
		});
	}

	private void ClearStrengthForbiddenGe()
	{
		BuffComp.RemoveBuffByHandle(StrengthForbiddenGe);
	}

	public void NewMoveStateStrengthDecrease(ECharMoveState newState)
	{
		BuffComp.RemoveBuffByHandle(StrengthDecreaseGe);
		switch (newState)
		{
		case ECharMoveState.Sprint:
			UpdateStrengthDecrease(1201L);
			break;
		case ECharMoveState.FastClimb:
			UpdateStrengthDecrease(1205L);
			break;
		case ECharMoveState.Glide:
			BuffComp.AddBuff(1212L, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = "进入滑翔状态"
			});
			UpdateStrengthDecrease(1206L);
			break;
		}
	}

	public static void CreateStaticDefaultValue()
	{
		ForbidStrengthRecoveryTimeExtra = 0.5f;
	}

	public static void ResetStaticDefaultValue()
	{
		ForbidStrengthRecoveryTimeExtra = 0.5f;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		RoleStrengthComponent roleStrengthComponent = (RoleStrengthComponent)(object)componentTemplate;
		if (roleStrengthComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (roleStrengthComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (roleStrengthComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (roleStrengthComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (roleStrengthComponent.CreatureDataComponent == null)
		{
			CreatureDataComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComponent), "CreatureDataComponent"))
		{
			return false;
		}
		StrengthDecreaseGe = roleStrengthComponent.StrengthDecreaseGe;
		StrengthForbiddenGe = roleStrengthComponent.StrengthForbiddenGe;
		return true;
	}
}
