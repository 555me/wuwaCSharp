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

	private int StrengthDecreaseHandle = -1;

	private int StrengthForbiddenHandle = -1;

	private long? StrengthDecreaseBuffId
	{
		get
		{
			return BuffComp?.GetBuffByHandle(StrengthDecreaseHandle)?.Id;
		}
		set
		{
			int strengthDecreaseHandle = StrengthDecreaseHandle;
			StrengthDecreaseHandle = -1;
			if (strengthDecreaseHandle != -1)
			{
				BuffComp.RemoveBuffByHandle(strengthDecreaseHandle);
			}
			if (value.HasValue)
			{
				StrengthDecreaseHandle = BuffComp.AddBuffLocal(value.Value, new AddBuffParam
				{
					InstigatorId = BuffComp.CreatureDataId,
					Reason = "RoleStrengthComponent.StrengthDecreaseBuffId"
				});
			}
		}
	}

	private long? StrengthForbiddenBuffId
	{
		get
		{
			return BuffComp?.GetBuffByHandle(StrengthForbiddenHandle)?.Id;
		}
		set
		{
			int strengthForbiddenHandle = StrengthForbiddenHandle;
			StrengthForbiddenHandle = -1;
			if (strengthForbiddenHandle != -1)
			{
				BuffComp.RemoveBuffByHandle(strengthForbiddenHandle);
			}
			if (value.HasValue)
			{
				StrengthForbiddenHandle = BuffComp.AddBuffLocal(value.Value, new AddBuffParam
				{
					InstigatorId = BuffComp.CreatureDataId,
					Reason = "RoleStrengthComponent.StrengthForbiddenBuffId"
				});
			}
		}
	}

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
		if (UnifiedStateComponent.PositionState == ECharPositionState.Water && !IsDivingMode())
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
		if (!ActorComp.IsMoveAutonomousProxy)
		{
			return;
		}
		if (UnifiedStateComponent.PositionState == ECharPositionState.Water)
		{
			bool flag = oldState == ECharMoveState.Diving;
			bool flag2 = newState == ECharMoveState.Diving;
			if (flag != flag2)
			{
				StrengthForbiddenBuffId = (flag2 ? ((long?)null) : new long?(3011L));
				if (flag)
				{
					CheckDrowning();
				}
			}
			if (!flag2)
			{
				return;
			}
		}
		NewMoveStateStrengthDecrease(newState);
	}

	private void SwimStrengthChangeHandler(long newBuff)
	{
		StrengthDecreaseBuffId = ((newBuff == 0L) ? ((long?)null) : new long?(newBuff));
	}

	private void PositionStateChangeHandler(ECharPositionState oldState, ECharPositionState newState)
	{
		if (oldState == ECharPositionState.Water)
		{
			StrengthDecreaseBuffId = null;
		}
		if (newState == ECharPositionState.Water && FormationAttributeController.Instance.GetValue(EFormationAttributeId.Strength) < 0.01f)
		{
			CheckDrowning();
		}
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
			StrengthForbiddenBuffId = 3010L;
			break;
		}
		case ECharPositionState.Water:
			StrengthForbiddenBuffId = (IsDivingMode() ? ((long?)null) : new long?(3011L));
			break;
		case ECharPositionState.Climb:
			StrengthForbiddenBuffId = 3011L;
			break;
		default:
			StrengthForbiddenBuffId = null;
			break;
		}
	}

	private bool IsDivingMode()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		UCharacterMovementComponent val = ((actorComp != null) ? ((ACharacter)actorComp.Actor).CharacterMovement : null);
		Nullable val2 = ((val != null) ? new Nullable(val.MovementMode) : ((Nullable)null));
		TEnumAsByte<EMovementMode> val3 = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6);
		if (val2.HasValue && val2.GetValueOrDefault() == val3)
		{
			return val.CustomMovementMode == 18;
		}
		return false;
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
		StrengthDecreaseBuffId = decreaseBuffId;
	}

	public void NewMoveStateStrengthDecrease(ECharMoveState newState)
	{
		switch (newState)
		{
		case ECharMoveState.Sprint:
			StrengthDecreaseBuffId = 1201L;
			break;
		case ECharMoveState.FastClimb:
			StrengthDecreaseBuffId = 1205L;
			break;
		case ECharMoveState.Glide:
			BuffComp.AddBuff(1212L, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = "进入滑翔状态"
			});
			StrengthDecreaseBuffId = 1206L;
			break;
		default:
			StrengthDecreaseBuffId = null;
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
		StrengthDecreaseHandle = roleStrengthComponent.StrengthDecreaseHandle;
		StrengthForbiddenHandle = roleStrengthComponent.StrengthForbiddenHandle;
		return true;
	}
}
