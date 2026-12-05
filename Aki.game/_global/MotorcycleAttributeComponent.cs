using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class MotorcycleAttributeComponent : CharacterAttributeComponent
{
	[StaticVariableRuleIgnore]
	private static readonly long[] SpecialEnergyBuffIds = new long[3] { 7100000056L, 7100000057L, 7100000058L };

	[StaticVariableRuleIgnore]
	private static readonly long[] SpecialEnergyBuffIdsUpgraded = new long[3] { 7100000059L, 7100000060L, 7100000061L };

	[StaticVariableRuleIgnore]
	private static float CANNOT_RECOVER_SP_EN_TIMER = 500f;

	private BaseTagComponent? TagComp;

	private bool BeRiddenInternal;

	private TimerHandle? TwoWheelOnGroundTimer;

	private bool TwoWheelOnGroundInternal;

	private bool NeedRecoverSpEnInternal;

	private bool BuffForRecoverSpEnInternal;

	private bool SpEnEmptyInternal;

	protected bool BeRidden
	{
		get
		{
			return BeRiddenInternal;
		}
		set
		{
			if (BeRiddenInternal != value)
			{
				BeRiddenInternal = value;
				RefreshRecoverSpEnBuff();
			}
		}
	}

	protected bool TwoWheelOnGround
	{
		get
		{
			return TwoWheelOnGroundInternal;
		}
		set
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Expected Obj, but got Unknown
			if (value)
			{
				if (TwoWheelOnGroundTimer != null)
				{
					TwoWheelOnGroundTimer.Remove();
					TwoWheelOnGroundTimer = null;
				}
				TwoWheelOnGroundInternal = true;
				RefreshRecoverSpEnBuff();
			}
			else if (TwoWheelOnGroundTimer == null)
			{
				TwoWheelOnGroundTimer = TimerSystem.Instance.Delay((TTimerAction)((float id) =>
				{
					TwoWheelOnGroundTimer = null;
					TwoWheelOnGroundInternal = false;
					RefreshRecoverSpEnBuff();
				}), CANNOT_RECOVER_SP_EN_TIMER, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	protected bool NeedRecoverSpEn
	{
		get
		{
			return NeedRecoverSpEnInternal;
		}
		set
		{
			if (NeedRecoverSpEnInternal != value)
			{
				NeedRecoverSpEnInternal = value;
				RefreshRecoverSpEnBuff();
			}
		}
	}

	protected bool BuffForRecoverSpEn
	{
		get
		{
			return BuffForRecoverSpEnInternal;
		}
		set
		{
			if (BuffForRecoverSpEnInternal == value)
			{
				return;
			}
			BuffForRecoverSpEnInternal = value;
			if (value)
			{
				long[] array = ((TagComp != null && TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点8"])) ? SpecialEnergyBuffIdsUpgraded : SpecialEnergyBuffIds);
				BuffComponent?.AddBuff(array[0], new AddBuffParam
				{
					InstigatorId = BuffComponent.CreatureDataId,
					Reason = "蓄能飞跃体力"
				});
				return;
			}
			long[] array2 = ((TagComp != null && TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.科技树.战斗相关.科技树3节点8"])) ? SpecialEnergyBuffIdsUpgraded : SpecialEnergyBuffIds);
			foreach (long buffId in array2)
			{
				BuffComponent?.RemoveBuff(buffId, -1, "蓄能飞跃体力");
			}
		}
	}

	protected bool SpEnEmpty
	{
		get
		{
			return SpEnEmptyInternal;
		}
		set
		{
			if (SpEnEmptyInternal != value)
			{
				SpEnEmptyInternal = value;
				if (value)
				{
					TagComp?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用蓄力跳.能量耗尽"]);
				}
				else
				{
					TagComp?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用蓄力跳.能量耗尽"]);
				}
			}
		}
	}

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		bool flag = base.OnStart();
		if (!flag)
		{
			return flag;
		}
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		AddMotorListen();
		return true;
	}

	protected override bool OnEnd()
	{
		RemoveMotorListen();
		if (TwoWheelOnGroundTimer != null)
		{
			TwoWheelOnGroundTimer.Remove();
			TwoWheelOnGroundTimer = null;
		}
		return base.OnEnd();
	}

	private void AddMotorListen()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		BeRidden = ((EntityComponent)this).Entity.GetComponent<VehiclePerformComponent>()?.Driver != null;
		EventSystem.Instance.AddWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		Nullable val = ((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>()?.MotorSubState;
		TwoWheelOnGround = val == (Nullable)1 || val == (Nullable)0;
		EventSystem.Instance.AddWithTarget<EMotorSubState, EMotorSubState>(((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, MotorSubStateModeChanged);
		NeedRecoverSpEn = GetCurrentValue((EAttributeType)62) < GetCurrentValue((EAttributeType)61);
		AddListener((EAttributeType)62, OnAttr62Changed);
		TagComp?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁止蓄力能量恢复"], OnBanSpEnRecoverTagChanged);
		RefreshRecoverSpEnBuff();
	}

	private void RemoveMotorListen()
	{
		EventSystem.Instance.RemoveWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		EventSystem.Instance.RemoveWithTarget<EMotorSubState, EMotorSubState>(((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, MotorSubStateModeChanged);
		RemoveListener((EAttributeType)62, OnAttr62Changed);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁止蓄力能量恢复"], OnBanSpEnRecoverTagChanged);
	}

	private void RefreshRecoverSpEnBuff()
	{
		BuffForRecoverSpEn = (TagComp == null || !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁止蓄力能量恢复"])) && BeRidden && NeedRecoverSpEn && TwoWheelOnGround;
	}

	private void OnVehicleDriverChange(Entity? oldDriver, Entity? newDriver)
	{
		BeRidden = newDriver != null;
	}

	private void MotorSubStateModeChanged(EMotorSubState newState, EMotorSubState oldState)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		TwoWheelOnGround = (int)newState == 1 || (int)newState == 0;
	}

	private void OnAttr62Changed(EAttributeType attrId, float newValue, float oldValue)
	{
		NeedRecoverSpEn = newValue < GetCurrentValue((EAttributeType)61);
		SpEnEmpty = newValue < 100f;
	}

	private void OnBanSpEnRecoverTagChanged(int tagId, bool tagExist)
	{
		RefreshRecoverSpEnBuff();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleAttributeComponent motorcycleAttributeComponent = (MotorcycleAttributeComponent)(object)componentTemplate;
		if (motorcycleAttributeComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		BeRiddenInternal = motorcycleAttributeComponent.BeRiddenInternal;
		if (motorcycleAttributeComponent.TwoWheelOnGroundTimer == null)
		{
			TwoWheelOnGroundTimer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TwoWheelOnGroundTimer), "TwoWheelOnGroundTimer"))
		{
			return false;
		}
		TwoWheelOnGroundInternal = motorcycleAttributeComponent.TwoWheelOnGroundInternal;
		NeedRecoverSpEnInternal = motorcycleAttributeComponent.NeedRecoverSpEnInternal;
		BuffForRecoverSpEnInternal = motorcycleAttributeComponent.BuffForRecoverSpEnInternal;
		SpEnEmptyInternal = motorcycleAttributeComponent.SpEnEmptyInternal;
		return true;
	}
}
