using System;
using Aki.Config;
using AkiClient.Game.Aki.Character.MobilityKit.Mech.Common;
using AkiClient.Game.Aki.Data.Camera;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using CSharpScript.Game.Camera;
using UnrealEngine;

public class MechaMoveComponent : CharacterMoveComponent
{
	private static readonly int SprintTagId = GameplayTagDefine.EGameplayTagId["行为状态.动作状态.机甲喷射飞行.冲刺状态"];

	private const string COMMON_BUFF_CONFIG_ID = "MechaCommonBuff";

	private const float MAX_FALLING_HORIZONTAL_SPEED = 700f;

	private BP_Mech_CommonBuff_C? CommonBuffInternal;

	private BaseBuffComponent? BuffComp;

	private CharacterJetFlightComponent? JetFlightComp;

	private bool ResidentApplied;

	private long CurrentFlightPitchBuffInternal;

	private TArray<long>? AppliedHoverMoveBuffs;

	private BP_Mech_CommonBuff_C? CommonBuff
	{
		get
		{
			return CommonBuffInternal;
		}
		set
		{
			if (CommonBuffInternal != value)
			{
				ClearAllBuffs();
				CommonBuffInternal = value;
				RefreshTagDrivenBuffs();
			}
		}
	}

	private bool IsFlightMode
	{
		get
		{
			BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
			if (unifiedStateComponent == null)
			{
				return false;
			}
			return unifiedStateComponent.MoveState == ECharMoveState.MechJetFlight;
		}
	}

	private bool IsHoverMode
	{
		get
		{
			switch (UnifiedStateComponent?.MoveState)
			{
			case ECharMoveState.MechHover:
			case ECharMoveState.MechHoverMoving:
			case ECharMoveState.MechHoverMoveStop:
				return true;
			default:
				return false;
			}
		}
	}

	private bool InWater => TagComponent?.HasTag(MechaWaterComponent.WaterTagId) ?? false;

	private bool LowAltitude => TagComponent?.HasTag(CharacterHoverComponentConstant.LOW_ALTITUDE_TAG_ID) ?? false;

	private bool ForbidJumpInterruptSkill => TagComponent?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.禁止跳跃打断技能"]) ?? false;

	private long CurrentFlightPitchBuff
	{
		get
		{
			return CurrentFlightPitchBuffInternal;
		}
		set
		{
			if (CurrentFlightPitchBuffInternal != value)
			{
				if (CurrentFlightPitchBuffInternal > 0)
				{
					RemoveBuff(CurrentFlightPitchBuffInternal, "机甲飞行Pitch移动buff");
				}
				CurrentFlightPitchBuffInternal = value;
				if (CurrentFlightPitchBuffInternal > 0)
				{
					AddBuff(CurrentFlightPitchBuffInternal, "机甲飞行Pitch移动buff");
				}
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool CanJumpPress()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || unifiedStateComponent.PositionState != ECharPositionState.MechAllTerrain)
		{
			return base.CanJumpPress();
		}
		if (ForbidJumpInterruptSkill)
		{
			return true;
		}
		CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			return component.CheckJumpCanInterrupt();
		}
		return true;
	}

	public override void JumpPress()
	{
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent == null || unifiedStateComponent.PositionState != ECharPositionState.MechAllTerrain)
		{
			base.JumpPress();
		}
		else if (!CheckInHit() && CanJumpPress() && !ForbidJumpInterruptSkill)
		{
			TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]);
			CharacterSkillComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterSkillComponent>();
			if (component != null && ((EntityComponent)component).Valid && component.CurrentSkill != null)
			{
				component.StopGroup1Skill("机甲全天候跳跃打断技能");
			}
		}
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		BuffComp = ((EntityComponent)this).Entity.GetComponent<BaseBuffComponent>();
		JetFlightComp = ((EntityComponent)this).Entity.GetComponent<CharacterJetFlightComponent>();
		ResidentApplied = false;
		CurrentFlightPitchBuffInternal = 0L;
		AppliedHoverMoveBuffs = null;
		DefaultFallingHorizontalMaxSpeed = 700f;
		ClearFallingHorizontalMaxSpeed();
		TagComponent?.AddTagAddOrRemoveListener(MechaWaterComponent.WaterTagId, OnWaterTagChanged);
		TagComponent?.AddTagAddOrRemoveListener(CharacterHoverComponentConstant.LOW_ALTITUDE_TAG_ID, OnLowAltitudeTagChanged);
		LoadCommonBuff();
		return true;
	}

	private void LoadCommonBuff()
	{
		string stringConfig = ConfigCommonParamById.GetStringConfig("MechaCommonBuff");
		if (string.IsNullOrEmpty(stringConfig))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "[机甲移动组件]机甲通用Buff配置路径为空", new ReadOnlySpan<(string, object)>(("configId", (object)"MechaCommonBuff")));
			return;
		}
		CommonBuff = ResourceSystem.Instance.Load<BP_Mech_CommonBuff_C>(stringConfig, "js_undefined");
		if (CommonBuff == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "[机甲移动组件]加载机甲通用Buff配置失败", new ReadOnlySpan<(string, object)>(("path", (object)stringConfig)));
		}
	}

	protected override bool OnEnd()
	{
		TagComponent?.RemoveTagAddOrRemoveListener(MechaWaterComponent.WaterTagId, OnWaterTagChanged);
		TagComponent?.RemoveTagAddOrRemoveListener(CharacterHoverComponentConstant.LOW_ALTITUDE_TAG_ID, OnLowAltitudeTagChanged);
		ClearAllBuffs();
		BuffComp = null;
		JetFlightComp = null;
		CommonBuffInternal = null;
		return base.OnEnd();
	}

	protected override void OnEnable()
	{
		((EntityComponent)this).OnEnable();
		RefreshTagDrivenBuffs();
	}

	protected override void OnDisable(string reason)
	{
		base.OnDisable(reason);
		ClearAllBuffs();
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsMoveAutonomousProxy)
		{
			UpdateFlightPitchBuff();
			UpdateHoverMoveBuff();
		}
	}

	public override void StopToIdleMovement(string context)
	{
		CharacterJetFlightComponent? jetFlightComp = JetFlightComp;
		if (jetFlightComp != null && jetFlightComp.IsOwnMode())
		{
			Log.Instance.Info((ELogModule)85, (ELogAuthor)75, "[机甲移动组件]停止喷射飞行回到悬浮", new ReadOnlySpan<(string, object)>(("context", (object)context)));
			((EntityComponent)this).Entity.GetComponent<CharacterHoverComponent>()?.TryEnterHoverState(context);
		}
	}

	private void OnWaterTagChanged(int tag, bool tagExist)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Active)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsMoveAutonomousProxy || CommonBuff == null)
		{
			return;
		}
		RefreshResidentWaterBuffs();
		if (tagExist)
		{
			PlayWaterForceFeedback(CommonBuff.入水震动);
			if (IsFlightMode)
			{
				AddBuffList(CommonBuff.飞行入水Buffs, "机甲飞行入水buff");
			}
			else if (IsHoverMode)
			{
				AddBuffList(CommonBuff.悬浮入水Buffs, "机甲悬浮入水buff");
			}
		}
		else
		{
			PlayWaterForceFeedback(CommonBuff.出水震动);
			if (IsFlightMode)
			{
				AddBuffList(CommonBuff.飞行出水Buffs, "机甲飞行出水buff");
			}
			else if (IsHoverMode)
			{
				AddBuffList(CommonBuff.悬浮出水Buffs, "机甲悬浮出水buff");
			}
		}
	}

	private void PlayWaterForceFeedback(TSubclassOf<BP_CameraShakeAndForceFeedback_C> shakeClass)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		if (shakeClass.IsValid())
		{
			CameraController.Instance.PlayForceFeedbackFromCameraShake(shakeClass.As<UCameraShakeBase>());
		}
	}

	private void RefreshTagDrivenBuffs()
	{
		RefreshResidentWaterBuffs();
	}

	private void RefreshResidentWaterBuffs()
	{
		if (CommonBuff == null)
		{
			return;
		}
		bool inWater = InWater;
		if (inWater != ResidentApplied)
		{
			if (inWater)
			{
				AddBuffList(CommonBuff.水中_常驻Buffs, "机甲水中常驻buff");
				ResidentApplied = true;
			}
			else
			{
				RemoveBuffList(CommonBuff.水中_常驻Buffs, "机甲水中常驻buff");
				ResidentApplied = false;
			}
		}
	}

	private void OnLowAltitudeTagChanged(int tag, bool tagExist)
	{
		if (((EntityComponent)this).Active)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp != null && actorComp.IsMoveAutonomousProxy)
			{
				UpdateHoverMoveBuff();
			}
		}
	}

	private void UpdateFlightPitchBuff()
	{
		if (!IsFlightMode || CommonBuff == null || JetFlightComp == null)
		{
			CurrentFlightPitchBuff = 0L;
			return;
		}
		bool flag = TagComponent?.HasTag(SprintTagId) ?? false;
		TArray<SFloatThresholdAndBuff> val;
		if (InWater)
		{
			val = (flag ? CommonBuff.水中_冲刺飞行Pitch角度对应Buffs : CommonBuff.水中_飞行Pitch角度对应Buffs);
		}
		else
		{
			val = (flag ? CommonBuff.空中_冲刺飞行Pitch角度对应Buffs : CommonBuff.空中_飞行Pitch角度对应Buffs);
		}
		float currentPitch = JetFlightComp.CurrentPitch;
		long currentFlightPitchBuff = 0L;
		long num = val.Num();
		for (int i = 0; i < num; i++)
		{
			SFloatThresholdAndBuff sFloatThresholdAndBuff = val.Get(i);
			if (currentPitch < sFloatThresholdAndBuff.Threshold)
			{
				currentFlightPitchBuff = sFloatThresholdAndBuff.BuffId;
				break;
			}
		}
		CurrentFlightPitchBuff = currentFlightPitchBuff;
	}

	private void UpdateHoverMoveBuff()
	{
		TArray<long> hoverMoveBuffs = null;
		BaseUnifiedStateComponent? unifiedStateComponent = UnifiedStateComponent;
		if (unifiedStateComponent != null && unifiedStateComponent.MoveState == ECharMoveState.MechHoverMoving && CommonBuff != null)
		{
			bool flag = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorVelocityProxy) > 0.0;
			if (InWater)
			{
				hoverMoveBuffs = (flag ? CommonBuff.水中_抬升期间Buffs : CommonBuff.水中_非抬升移动Buffs);
			}
			else if (LowAltitude)
			{
				hoverMoveBuffs = CommonBuff.空中_低空期间Buffs;
			}
			else
			{
				hoverMoveBuffs = (flag ? CommonBuff.空中_高空抬升期间Buffs : CommonBuff.空中_高空非抬升移动Buffs);
			}
		}
		SetHoverMoveBuffs(hoverMoveBuffs);
	}

	private void SetHoverMoveBuffs(TArray<long>? buffs)
	{
		if (AppliedHoverMoveBuffs != buffs)
		{
			if (AppliedHoverMoveBuffs != null)
			{
				RemoveBuffList(AppliedHoverMoveBuffs, "机甲悬浮移动buff");
			}
			AppliedHoverMoveBuffs = buffs;
			if (AppliedHoverMoveBuffs != null)
			{
				AddBuffList(AppliedHoverMoveBuffs, "机甲悬浮移动buff");
			}
		}
	}

	private void ClearAllBuffs()
	{
		CurrentFlightPitchBuff = 0L;
		SetHoverMoveBuffs(null);
		if (ResidentApplied && CommonBuff != null)
		{
			RemoveBuffList(CommonBuff.水中_常驻Buffs, "机甲水中常驻buff");
		}
		ResidentApplied = false;
	}

	private void AddBuff(long buffId, string reason)
	{
		if (buffId > 0 && BuffComp != null)
		{
			BuffComp.AddBuff(buffId, new AddBuffParam
			{
				InstigatorId = BuffComp.CreatureDataId,
				Reason = reason
			});
		}
	}

	private void RemoveBuff(long buffId, string reason)
	{
		if (buffId > 0)
		{
			BuffComp?.RemoveBuff(buffId, -1, reason);
		}
	}

	private void AddBuffList(TArray<long> buffs, string reason)
	{
		long num = buffs.Num();
		for (int i = 0; i < num; i++)
		{
			AddBuff(buffs.Get(i), reason);
		}
	}

	private void RemoveBuffList(TArray<long> buffs, string reason)
	{
		long num = buffs.Num();
		for (int i = 0; i < num; i++)
		{
			RemoveBuff(buffs.Get(i), reason);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaMoveComponent mechaMoveComponent = (MechaMoveComponent)(object)componentTemplate;
		if (mechaMoveComponent.CommonBuffInternal == null)
		{
			CommonBuffInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommonBuffInternal), "CommonBuffInternal"))
		{
			return false;
		}
		if (mechaMoveComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (mechaMoveComponent.JetFlightComp == null)
		{
			JetFlightComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)JetFlightComp), "JetFlightComp"))
		{
			return false;
		}
		ResidentApplied = mechaMoveComponent.ResidentApplied;
		CurrentFlightPitchBuffInternal = mechaMoveComponent.CurrentFlightPitchBuffInternal;
		if (mechaMoveComponent.AppliedHoverMoveBuffs == null)
		{
			AppliedHoverMoveBuffs = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AppliedHoverMoveBuffs), "AppliedHoverMoveBuffs"))
		{
			return false;
		}
		return true;
	}
}
