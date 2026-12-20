using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.Input.Enum;
using AkiClient.Game.Aki.Character.Input.Structures;
using AkiClient.Game.Aki.Character.Vehicle.Motor.Data;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleInputComponent : VehicleInputComponent
{
	public class AssistedInputInfo
	{
		protected bool LastState;

		protected double CurrentTime;

		private bool StartEnter;

		private bool IgnoreInput;

		protected double Duration = 3.402823466E+38;

		protected readonly List<int> TagList = new List<int>();

		protected readonly List<long> SkillList = new List<long>();

		protected string DebugText = "";

		protected BaseTagComponent? TagComp;

		protected int GameplayTag;

		public AssistedInputInfo(BaseTagComponent tagComp, int gameplayTag)
		{
			GameplayTag = gameplayTag;
			TagComp = tagComp;
		}

		public virtual void InitConfig(BP_MotorAssistInputConfig_C asset)
		{
		}

		public virtual bool UpdateAutoState()
		{
			return false;
		}

		public void SetAutoState(bool value)
		{
			if (value != LastState)
			{
				LastState = value;
				UpdateAutoTag(value);
			}
		}

		public void AddTimeAccumulation(double delta)
		{
			if (!CheckForbiddenTag())
			{
				ClearTimeAccumulation();
			}
			else
			{
				CurrentTime += delta;
			}
		}

		public void ClearTimeAccumulation()
		{
			CurrentTime = 0.0;
		}

		public void ResetAutoState(string? context = null)
		{
			ClearTimeAccumulation();
			SetAutoState(value: false);
		}

		public bool CheckTimeDuration()
		{
			return CurrentTime > Duration;
		}

		public double GetCurrentTime()
		{
			return CurrentTime;
		}

		public double GetDuration()
		{
			return Duration;
		}

		private bool CheckForbiddenTag()
		{
			if (TagList != null && TagList.Count > 0)
			{
				foreach (int tag in TagList)
				{
					BaseTagComponent? tagComp = TagComp;
					if (tagComp != null && tagComp.HasTag(tag))
					{
						return false;
					}
				}
			}
			return true;
		}

		public bool CheckPermitSkill(int skillId)
		{
			return SkillList.Contains(skillId);
		}

		public bool IsStartEnter()
		{
			return StartEnter;
		}

		public void SetStartEnter(bool value)
		{
			StartEnter = value;
		}

		public bool IsIgnoreInput()
		{
			return IgnoreInput;
		}

		public void SetIgnoreInput(bool value)
		{
			IgnoreInput = value;
		}

		protected bool CheckGameplayTag()
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp != null && tagComp.HasTag(GameplayTag))
			{
				return CheckForbiddenTag();
			}
			return false;
		}

		protected void UpdateAutoTag(bool value)
		{
			if (value)
			{
				BaseTagComponent? tagComp = TagComp;
				if (tagComp == null || !tagComp.HasTag(GameplayTag))
				{
					TagComp?.AddTag(GameplayTag);
				}
			}
			if (!value)
			{
				BaseTagComponent? tagComp2 = TagComp;
				if (tagComp2 != null && tagComp2.HasTag(GameplayTag))
				{
					TagComp?.RemoveTag(GameplayTag);
				}
			}
		}
	}

	public class NitroBoostInfo : AssistedInputInfo
	{
		private bool DebugEnable;

		public NitroBoostInfo(BaseTagComponent tagComp, int gameplayTag)
			: base(tagComp, gameplayTag)
		{
			DebugText = "氮气维持";
		}

		public override bool UpdateAutoState()
		{
			bool flag = GetSettingEnable() && CheckGameplayTag();
			if (LastState && !flag)
			{
				ResetAutoState("不满足默认条件");
			}
			return flag;
		}

		public bool GetSettingEnable()
		{
			if (!BattleUiModel.Instance.MotorcycleData.AutoNitrogenSettingEnable)
			{
				return DebugEnable;
			}
			return true;
		}

		public override void InitConfig(BP_MotorAssistInputConfig_C asset)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Duration = asset.NitroBoostTime;
			DebugEnable = asset.DebugNitroBoost;
			for (int i = 0; i < asset.ForbidNitroBoostTag.GameplayTags.Num(); i++)
			{
				TagList.Add(GameplayTagExtensions.TagId(asset.ForbidNitroBoostTag.GameplayTags.Get(i)));
			}
			for (int j = 0; j < asset.NitroBoostSkill.Num(); j++)
			{
				SkillList.Add(asset.NitroBoostSkill.Get(j));
			}
		}
	}

	public class HoldThrottleInfo : AssistedInputInfo
	{
		private bool DebugEnable;

		public HoldThrottleInfo(BaseTagComponent tagComp, int gameplayTag)
			: base(tagComp, gameplayTag)
		{
			DebugText = "油门维持";
		}

		public override bool UpdateAutoState()
		{
			bool flag = GetSettingEnable() && CheckGameplayTag();
			if (LastState && !flag)
			{
				ResetAutoState("不满足默认条件");
			}
			return flag;
		}

		public bool GetSettingEnable()
		{
			if (!BattleUiModel.Instance.MotorcycleData.AutoAcceleratorSettingEnable)
			{
				return DebugEnable;
			}
			return true;
		}

		public override void InitConfig(BP_MotorAssistInputConfig_C asset)
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			Duration = asset.HoldThrottleTime;
			DebugEnable = asset.DebugHoldThrottle;
			for (int i = 0; i < asset.ForbidHoldThrottleTag.GameplayTags.Num(); i++)
			{
				TagList.Add(GameplayTagExtensions.TagId(asset.ForbidHoldThrottleTag.GameplayTags.Get(i)));
			}
			for (int j = 0; j < asset.HoldThrottleSkill.Num(); j++)
			{
				SkillList.Add(asset.HoldThrottleSkill.Get(j));
			}
		}
	}

	private const string ASSIST_INPUT_DATA_ASSET_PATH = "/Game/Aki/Character/Vehicle/Motor/Data/DA/DA_MotorAssistInputConfig.DA_MotorAssistInputConfig";

	private bool IsDriving;

	private readonly Vector PlayerMotorInput = Vector.Create();

	private NitroBoostInfo? NitroBoostInfo1;

	private HoldThrottleInfo? HoldThrottleInfo1;

	protected MotorcycleMoveComponent? MoveComp;

	protected MotorcycleAudioComponent? AudioComp;

	public double LastInputSeconds;

	protected Vector TmpVector1 = Vector.Create();

	protected Vector MotorInputCache = Vector.Create();

	protected bool PressingBackBraking;

	protected bool PressingSprint;

	protected bool InSprintInternal;

	private bool BannedSprint;

	protected bool InBackBrakingInternal;

	private bool BannedBackBraking;

	private double MotorJoyStickAngle1 = 60.0;

	private double MotorJoyStickAngle2 = 120.0;

	private bool PrevIsPositive = true;

	public double AirRotateInput;

	private readonly Dictionary<ECommandType, int> CommandIndexMap = new Dictionary<ECommandType, int>();

	private readonly Dictionary<ECommandType, int> CommandPriorityMap = new Dictionary<ECommandType, int>();

	private readonly Dictionary<ECommandType, AkiClient.Game.Aki.Character.Input.Enum.EInputAction> CommandActionMap = new Dictionary<ECommandType, AkiClient.Game.Aki.Character.Input.Enum.EInputAction>();

	private bool DebugAssistDrift;

	protected bool InSprint
	{
		get
		{
			return InSprintInternal;
		}
		set
		{
			if (InSprintInternal != value)
			{
				InSprintInternal = value;
				BaseTagComponent? tagComp = TagComp;
				int value2 = ((tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"])) ? GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺.玩家输入"] : GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.玩家输入"]);
				if (value)
				{
					TagComp.AddTag(value2);
				}
				else
				{
					TagComp.RemoveTag(value2);
				}
			}
		}
	}

	protected bool InBackBraking
	{
		get
		{
			return InBackBrakingInternal;
		}
		set
		{
			if (InBackBrakingInternal != value)
			{
				InBackBrakingInternal = value;
				MoveComp.BackBraking = value;
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected void BanSprint(int tagId, bool isTagExist)
	{
		BaseVehiclePerformComponent? performComp = PerformComp;
		object obj;
		if (performComp == null)
		{
			obj = null;
		}
		else
		{
			Entity? driver = performComp.Driver;
			obj = ((driver != null) ? driver.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		BannedSprint = (baseTagComponent != null && baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用氮气"])) || (TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用氮气"]) ?? false);
		RefreshSprint();
	}

	protected void RefreshSprint()
	{
		bool flag = CheckNitroBoostPress();
		int num;
		if ((PressingSprint | flag) && !BannedSprint)
		{
			BaseTagComponent? tagComp = TagComp;
			num = (((tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.新版漂移"])) || !InBackBraking) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool flag2 = (byte)num != 0;
		AudioComp?.MotorNitroAccelerationFailure(BannedSprint, flag2, PressingSprint);
		InSprint = flag2;
	}

	protected void BanDrift(int tagId, bool isTagExist)
	{
		BaseVehiclePerformComponent? performComp = PerformComp;
		object obj;
		if (performComp == null)
		{
			obj = null;
		}
		else
		{
			Entity? driver = performComp.Driver;
			obj = ((driver != null) ? driver.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj;
		int bannedBackBraking;
		if (baseTagComponent == null || !baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用漂移"]))
		{
			BaseTagComponent? tagComp = TagComp;
			if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用漂移"]))
			{
				bannedBackBraking = ((TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]) ?? false) ? 1 : 0);
				goto IL_0081;
			}
		}
		bannedBackBraking = 1;
		goto IL_0081;
		IL_0081:
		BannedBackBraking = (byte)bannedBackBraking != 0;
		RefreshBackBraking();
	}

	protected void OnSoarChanged(int tagId, bool tagExist)
	{
		if (InSprint)
		{
			if (tagExist)
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.玩家输入"]);
				TagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺.玩家输入"]);
			}
			else
			{
				TagComp.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺.玩家输入"]);
				TagComp.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺.玩家输入"]);
			}
		}
	}

	protected void RefreshBackBraking()
	{
		InBackBraking = PressingBackBraking && !BannedBackBraking;
		RefreshSprint();
	}

	protected override void OnEnterOrLeaveVehicle(VehiclePassengerInfo info, bool enter)
	{
		base.OnEnterOrLeaveVehicle(info, enter);
		if (info.IsDriver)
		{
			IsDriving = enter;
			if (enter)
			{
				EnterVehicle(info);
			}
			else
			{
				LeaveVehicle(info);
			}
			BanSprint(0, isTagExist: false);
			BanDrift(0, isTagExist: false);
		}
	}

	private void EnterVehicle(VehiclePassengerInfo info)
	{
		Entity? passengerEntity = info.PassengerEntity;
		BaseTagComponent baseTagComponent = ((passengerEntity != null) ? passengerEntity.GetComponent<BaseTagComponent>() : null);
		baseTagComponent?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用氮气"], BanSprint);
		baseTagComponent?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用漂移"], BanDrift);
		EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		if (baseTagComponent != null)
		{
			EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)baseTagComponent).Entity, EEventName.CharUseSkill, OnCharUseSkill);
			EventSystem.Instance.AddWithTarget(((EntityComponent)baseTagComponent).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		}
		EventSystem.Instance.Add<string>(EEventName.ForceReleaseInput, OnForceReleaseInput);
	}

	private void LeaveVehicle(VehiclePassengerInfo info)
	{
		Entity? passengerEntity = info.PassengerEntity;
		BaseTagComponent baseTagComponent = ((passengerEntity != null) ? passengerEntity.GetComponent<BaseTagComponent>() : null);
		PressingBackBraking = false;
		PressingSprint = false;
		InSprint = false;
		InBackBraking = false;
		baseTagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用氮气"], BanSprint);
		baseTagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用漂移"], BanDrift);
		EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnCharUseSkill);
		if (baseTagComponent != null)
		{
			EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)baseTagComponent).Entity, EEventName.CharUseSkill, OnCharUseSkill);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)baseTagComponent).Entity, EEventName.CharOnRoleDeadTargetSelf, OnRoleDead);
		}
		EventSystem.Instance.Remove<string>(EEventName.ForceReleaseInput, OnForceReleaseInput);
	}

	protected override bool OnStart()
	{
		base.OnStart();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<MotorcycleMoveComponent>();
		AudioComp = ((EntityComponent)this).Entity.GetComponent<MotorcycleAudioComponent>();
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用氮气"], BanSprint);
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用漂移"], BanDrift);
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], BanDrift);
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnSoarChanged);
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.油门维持"], HoldThrottleChange);
		TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.氮气维持"], NitroBoostChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnViewShow);
		InitInputAssistConfig();
		InitCommandActionMap();
		MotorJoyStickAngle1 = ((double?)ConfigCommonParamById.GetFloatConfig("MotorJoyStickAngle1")) ?? MotorJoyStickAngle1;
		MotorJoyStickAngle2 = ((double?)ConfigCommonParamById.GetFloatConfig("MotorJoyStickAngle2")) ?? MotorJoyStickAngle2;
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用氮气"], BanSprint);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用漂移"], BanDrift);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], BanDrift);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"], OnSoarChanged);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.油门维持"], HoldThrottleChange);
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.氮气维持"], NitroBoostChange);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnViewShow);
		return true;
	}

	protected override void OnDisable(string reason)
	{
		AirRotateInput = 0.0;
	}

	protected override void OnTick(float delta)
	{
		base.OnTick(delta);
		if (!MoveVectorCache.IsNearlyZero(9.999999747378752E-05) || InSprint || InBackBraking)
		{
			LastInputSeconds = Time.Instance.NowSeconds;
		}
		UpdateAssistedInput(delta);
	}

	protected override void UpdateVehicleInputDirectAndFacing()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Invalid comparison between Unknown and I4
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Invalid comparison between Unknown and I4
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleActorComponent motorcycleActorComponent = ActorComp.Value.Match<VehicleActorComponent>((Func<CharacterActorComponent, VehicleActorComponent>)((CharacterActorComponent t1) => (VehicleActorComponent)null), (Func<VehicleActorComponent, VehicleActorComponent>)((VehicleActorComponent t2) => t2)) as MotorcycleActorComponent;
		if (Info.Instance.IsInTouch())
		{
			GetMoveVector(MotorInputCache);
			InputAdjustedTouch(MotorInputCache);
			motorcycleActorComponent.SetAirRotateInput((IVector)(object)MotorInputCache);
		}
		else
		{
			GetMoveVector(MotorInputCache);
			MotorInputCache.X = MathUtils.Instance.Clamp(MotorInputCache.X, -1.0, 1.0);
			MotorInputCache.Y = MathUtils.Instance.Clamp(MotorInputCache.Y, -1.0, 1.0);
			motorcycleActorComponent.SetAirRotateInput((IVector)(object)MotorInputCache);
		}
		if (Info.Instance.IsPcInputModel() && !Info.Instance.IsInTouch() && !Info.Instance.IsInGamepad() && (int)MoveComp.MotorSubState != 5)
		{
			TmpVector1.DeepCopy(motorcycleActorComponent.AirRotateInputProxy);
			TmpVector1.X = Math.Min(0.0, TmpVector1.X) + AirRotateInput;
			motorcycleActorComponent.SetAirRotateInput((IVector)(object)TmpVector1);
		}
		if ((int)MoveComp.MotorSubState == 5 && GameSettingsManager.Instance.GetCurrentValue(EFunction.MotorFlyControlMode) == 1)
		{
			TmpVector1.DeepCopy(motorcycleActorComponent.AirRotateInputProxy);
			TmpVector1.X = 0.0 - TmpVector1.X;
			motorcycleActorComponent.SetAirRotateInput((IVector)(object)TmpVector1);
		}
		PlayerMotorInput.DeepCopy(MotorInputCache);
		HoldThrottleInfo? holdThrottleInfo = HoldThrottleInfo1;
		if (holdThrottleInfo == null || !holdThrottleInfo.UpdateAutoState())
		{
			NitroBoostInfo? nitroBoostInfo = NitroBoostInfo1;
			if (nitroBoostInfo == null || !nitroBoostInfo.UpdateAutoState())
			{
				goto IL_022a;
			}
		}
		MotorInputCache.X = 1.0;
		goto IL_022a;
		IL_022a:
		if (CheckAssistDrift())
		{
			if (!PressingBackBraking)
			{
				MotorcycleMoveComponent? moveComp = MoveComp;
				if (moveComp == null || !moveComp.DriftingState)
				{
					goto IL_0262;
				}
			}
			MotorInputCache.X = 1.0;
		}
		goto IL_0262;
		IL_0262:
		ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			t1.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(MotorInputCache), clearGravityDirect: false, EInputDirectSpace.Relative);
		}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
		{
			t2.SetInputDirect((IVector)(object)MotorInputCache, clearGravityDirect: false, EInputDirectSpace.Relative);
		}));
		SetInputFacingFromInputDirect();
	}

	protected override void SetInputFacingFromInputDirect(bool clearWhenNoInput = true)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.Value.Switch((Action<CharacterActorComponent>)((CharacterActorComponent t1) =>
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			t1.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)t1.ActorForwardProxy));
		}), (Action<VehicleActorComponent>)((VehicleActorComponent t2) =>
		{
			t2.SetInputFacing(t2.ActorForwardProxy);
		}));
	}

	protected void InputAdjustedTouch(Vector outInputDirect)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		if (BattleUiModel.Instance.MotorcycleData.GetIsRoundJoystick())
		{
			if ((int)MoveComp.MotorSubState != 5)
			{
				PrevIsPositive = ConvertPolarInput(MoveVectorCache, TmpVector1, MotorJoyStickAngle1, MotorJoyStickAngle2, PrevIsPositive);
			}
			else
			{
				ConvertCycleInputToSquared(MotorInputCache, TmpVector1);
			}
		}
		else
		{
			TmpVector1.X = MathUtils.Instance.Clamp(MotorInputCache.X, -1.0, 1.0);
			TmpVector1.Y = MathUtils.Instance.Clamp(MotorInputCache.Y, -1.0, 1.0);
		}
		BaseVehiclePerformComponent? performComp = PerformComp;
		if (performComp != null)
		{
			Entity? driver = performComp.Driver;
			if (((driver == null) ? ((bool?)null) : driver.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.载具驾驶.摩托.功能开关.禁用刹车"])) == true)
			{
				goto IL_013c;
			}
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用刹车"]))
		{
			goto IL_013c;
		}
		goto IL_0160;
		IL_013c:
		TmpVector1.X = Math.Max(0.0, TmpVector1.X);
		goto IL_0160;
		IL_0160:
		outInputDirect.DeepCopy(TmpVector1);
	}

	public override void ExecuteInputCommand(InputCommand inputCommand, string context)
	{
		ExecuteInputCommandInternal(inputCommand.Command, context);
	}

	protected override void ExecuteInputCommandInternal(SInputCommand command, string context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		switch (TEnumAsByte<ECommandType>.op_Implicit(command.CommandType))
		{
		case 4:
			ExecuteSprint(command);
			break;
		case 2:
			ExecuteJump(command);
			break;
		case 1:
			ExecuteSkill(command);
			break;
		case 8:
			ExecuteSwitchWalk(command);
			break;
		}
	}

	protected override void ExecuteSprint(SInputCommand command)
	{
		PressingSprint = command.IntValue != 0;
		RefreshSprint();
	}

	protected override void ExecuteJump(SInputCommand command)
	{
		PressingBackBraking = command.IntValue != 0;
		RefreshBackBraking();
		if (command.IntValue != 0)
		{
			MoveComp?.SwitchAirMode();
		}
	}

	protected override void ExecuteSkill(SInputCommand command)
	{
		LastInputSeconds = Time.Instance.NowSeconds;
		if (command.IntValue == 210012)
		{
			BaseVehiclePerformComponent component = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
			if (component?.Driver != null)
			{
				component.TryLeave(component.Driver);
			}
		}
		else
		{
			BeginSkill(command.IntValue);
		}
	}

	protected void ExecuteSwitchWalk(SInputCommand command)
	{
		AirRotateInput = ((command.IntValue != 0) ? 1 : 0);
	}

	private void BeginSkill(int skillId)
	{
		((EntityComponent)this).Entity.GetComponent<BaseSkillComponent>().BeginSkill(skillId, new SkillParam
		{
			Reason = "MotorInputComponent.ExecuteSkill"
		});
	}

	public void ForceRefreshBraking()
	{
		InBackBraking = !InBackBraking;
		InBackBraking = !InBackBraking;
		RefreshSprint();
	}

	protected void OnAddBlockAction(AkiClient.Game.Aki.Character.Input.Enum.EInputAction inputAction)
	{
		switch (inputAction)
		{
		case AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃:
			if (PressingBackBraking)
			{
				PressingBackBraking = false;
				RefreshBackBraking();
			}
			break;
		case AkiClient.Game.Aki.Character.Input.Enum.EInputAction.闪避:
			if (PressingSprint)
			{
				PressingSprint = false;
				RefreshSprint();
			}
			break;
		}
	}

	protected override bool IsEnableExecuteCommandImmediately()
	{
		return true;
	}

	protected override List<InputCommand>? GetImmediateInputCommands(List<InputCommand> inputCommands)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (inputCommands.Count == 0)
		{
			return null;
		}
		CommandIndexMap.Clear();
		CommandPriorityMap.Clear();
		List<InputCommand> list = new List<InputCommand>();
		int num = -1;
		foreach (InputCommand inputCommand in inputCommands)
		{
			TEnumAsByte<ECommandType> commandType = inputCommand.Command.CommandType;
			if (CommandIndexMap.TryGetValue(TEnumAsByte<ECommandType>.op_Implicit(commandType), out var value))
			{
				int num2 = QueryCommandPriority(inputCommand.Command) ?? (-1);
				if (num2 > (CommandPriorityMap.TryGetValue(TEnumAsByte<ECommandType>.op_Implicit(commandType), out var value2) ? value2 : (-1)))
				{
					list[value] = inputCommand;
					CommandPriorityMap[TEnumAsByte<ECommandType>.op_Implicit(commandType)] = num2;
				}
				continue;
			}
			int num3 = QueryCommandPriority(inputCommand.Command) ?? (-1);
			if (num3 > -1)
			{
				list.Add(inputCommand);
				num = (CommandIndexMap[TEnumAsByte<ECommandType>.op_Implicit(commandType)] = num + 1);
				CommandPriorityMap[TEnumAsByte<ECommandType>.op_Implicit(commandType)] = num3;
			}
		}
		return list;
	}

	protected override int QuerySkillPriority(int skillId)
	{
		return 2;
	}

	protected override int? QueryCommandPriority(SInputCommand command)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		if (CommandActionMap.TryGetValue(TEnumAsByte<ECommandType>.op_Implicit(command.CommandType), out var value))
		{
			string actionNameByInputAction = InputModel.Instance.GetInputData(EInputDataType.NormalWorldMotor).GetActionNameByInputAction(value);
			if (actionNameByInputAction != null)
			{
				bool flag = InputDistributeModel.Instance.IsActionInPress(actionNameByInputAction);
				if ((command.IntValue == 1) & flag)
				{
					return 1;
				}
				if (command.IntValue == 0)
				{
					return 1;
				}
				return -1;
			}
		}
		return null;
	}

	private void InitCommandActionMap()
	{
		CommandActionMap[ECommandType.Jump] = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.跳跃;
		CommandActionMap[ECommandType.Sprint] = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.闪避;
		CommandActionMap[ECommandType.SwitchWalk] = AkiClient.Game.Aki.Character.Input.Enum.EInputAction.走跑切换;
	}

	private void InitInputAssistConfig()
	{
		ResourceSystem.Instance.LoadTypeAsync("BP_MotorAssistInputConfig_C", (Action)(() =>
		{
			ResourceSystem.Instance.LoadAsync<BP_MotorAssistInputConfig_C>("/Game/Aki/Character/Vehicle/Motor/Data/DA/DA_MotorAssistInputConfig.DA_MotorAssistInputConfig", (Action<BP_MotorAssistInputConfig_C, string>)((BP_MotorAssistInputConfig_C? result, string _) =>
			{
				if (result != null && TagComp != null)
				{
					DebugAssistDrift = result.DebugAssistDrift;
					HoldThrottleInfo1 = new HoldThrottleInfo(TagComp, GameplayTagDefine.EGameplayTagId["载具.摩托.移动.油门维持"]);
					HoldThrottleInfo1.InitConfig(result);
					NitroBoostInfo1 = new NitroBoostInfo(TagComp, GameplayTagDefine.EGameplayTagId["载具.摩托.移动.氮气维持"]);
					NitroBoostInfo1.InitConfig(result);
				}
			}), 100, "js_undefined");
		}), "js_undefined");
	}

	private bool CheckAssistDrift()
	{
		if (!BattleUiModel.Instance.MotorcycleData.DriftAcceleratorSettingEnable)
		{
			return DebugAssistDrift;
		}
		return true;
	}

	private void ResetAssistInput(string? context = null, bool nitro = true, bool throttle = true)
	{
		if (nitro)
		{
			NitroBoostInfo? nitroBoostInfo = NitroBoostInfo1;
			if (nitroBoostInfo != null && nitroBoostInfo.UpdateAutoState())
			{
				NitroBoostInfo1?.ResetAutoState(context);
			}
			else
			{
				NitroBoostInfo1?.ClearTimeAccumulation();
			}
		}
		if (throttle)
		{
			HoldThrottleInfo? holdThrottleInfo = HoldThrottleInfo1;
			if (holdThrottleInfo != null && holdThrottleInfo.UpdateAutoState())
			{
				HoldThrottleInfo1?.ResetAutoState(context);
			}
			else
			{
				HoldThrottleInfo1?.ClearTimeAccumulation();
			}
		}
	}

	private void UpdateAssistedInput(double delta)
	{
		if (!IsDriving)
		{
			ResetAssistInput("角色离开载具");
			return;
		}
		UpdateNitroBoost(delta);
		UpdateHoldThrottle(delta);
	}

	private void UpdateNitroBoost(double delta)
	{
		bool? flag = NitroBoostInfo1?.GetSettingEnable();
		bool flag2 = !BannedSprint && !InBackBraking;
		bool flag3 = PlayerMotorInput.X >= 0.0;
		bool flag4 = TagComp?.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]) ?? false;
		bool flag5 = ((flag == true) & flag2) && (flag4 | flag3) && IsDriving;
		if (NitroBoostInfo1?.UpdateAutoState() == true)
		{
			if (!flag5)
			{
				ResetAssistInput("氮气维持，不在冲刺或刹车", nitro: true, throttle: false);
			}
			return;
		}
		bool? flag6 = NitroBoostInfo1?.IsIgnoreInput();
		if ((InSprint & flag5) && flag6 != true)
		{
			NitroBoostInfo1?.AddTimeAccumulation(delta);
			if (NitroBoostInfo1?.CheckTimeDuration() == true)
			{
				NitroBoostInfo1?.SetStartEnter(value: true);
				NitroBoostInfo1?.SetAutoState(value: true);
			}
		}
		else
		{
			if (!PressingSprint && flag6 == true)
			{
				NitroBoostInfo1?.SetIgnoreInput(value: false);
			}
			NitroBoostInfo1?.ClearTimeAccumulation();
		}
	}

	private void UpdateHoldThrottle(double delta)
	{
		bool? flag = HoldThrottleInfo1?.GetSettingEnable();
		bool flag2 = MoveComp.Speed > 0f;
		bool flag3 = PlayerMotorInput.X > 0.0;
		bool flag4 = ((flag == true) & flag2 & flag3) && IsDriving;
		bool isRoundJoystick = BattleUiModel.Instance.MotorcycleData.GetIsRoundJoystick();
		if (HoldThrottleInfo1?.UpdateAutoState() == true)
		{
			bool? flag5 = HoldThrottleInfo1?.IsStartEnter();
			if (PlayerMotorInput.X < 0.0)
			{
				ResetAssistInput("油门维持，不在移动或刹车");
			}
			else if (PlayerMotorInput.X == 0.0 && flag5 == true)
			{
				HoldThrottleInfo1?.SetStartEnter(value: false);
			}
			else if (((flag5 != true) & flag3) && !isRoundJoystick)
			{
				ResetAssistInput("给了新的油门，退出油门维持");
				HoldThrottleInfo1?.SetIgnoreInput(value: true);
			}
			return;
		}
		bool? flag6 = HoldThrottleInfo1?.IsIgnoreInput();
		if (flag4 && flag6 != true)
		{
			HoldThrottleInfo1?.AddTimeAccumulation(delta);
			if (HoldThrottleInfo1?.CheckTimeDuration() == true)
			{
				HoldThrottleInfo1?.SetStartEnter(value: true);
				HoldThrottleInfo1?.SetAutoState(value: true);
			}
		}
		else
		{
			if (!flag3 && flag6 == true)
			{
				HoldThrottleInfo1?.SetIgnoreInput(value: false);
			}
			HoldThrottleInfo1?.ClearTimeAccumulation();
		}
	}

	private bool CheckNitroBoostPress()
	{
		bool flag = NitroBoostInfo1?.UpdateAutoState() ?? false;
		if (flag)
		{
			if (PressingSprint)
			{
				NitroBoostInfo? nitroBoostInfo = NitroBoostInfo1;
				if (nitroBoostInfo == null || !nitroBoostInfo.IsStartEnter())
				{
					ResetAssistInput("氮气维持被新输入打断", nitro: true, throttle: false);
					NitroBoostInfo1?.SetIgnoreInput(value: true);
					return false;
				}
			}
			if (!PressingSprint)
			{
				NitroBoostInfo1?.SetStartEnter(value: false);
			}
		}
		return flag;
	}

	private void HoldThrottleChange(int tagId, bool tagExist)
	{
	}

	protected void NitroBoostChange(int tagId, bool tagExist)
	{
		RefreshSprint();
	}

	private void OnCharUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		NitroBoostInfo? nitroBoostInfo = NitroBoostInfo1;
		if (nitroBoostInfo == null || !nitroBoostInfo.CheckPermitSkill(skillId))
		{
			ResetAssistInput("氮气维持，使用了技能" + skillId, nitro: true, throttle: false);
		}
		HoldThrottleInfo? holdThrottleInfo = HoldThrottleInfo1;
		if (holdThrottleInfo == null || !holdThrottleInfo.CheckPermitSkill(skillId))
		{
			ResetAssistInput("油门维持，使用了技能" + skillId, nitro: false);
		}
	}

	private void OnRoleDead()
	{
		ResetAssistInput("角色死亡");
	}

	private void OnForceReleaseInput(string reason)
	{
		if (PressingSprint)
		{
			string text = (CommandActionMap.TryGetValue(ECommandType.Sprint, out var value) ? value.ToString() : null);
			if (text != null)
			{
				InputDistributeController.Instance.InputAction(text, bPress: false);
			}
		}
		if (PressingBackBraking)
		{
			string text2 = (CommandActionMap.TryGetValue(ECommandType.Jump, out var value2) ? value2.ToString() : null);
			if (text2 != null)
			{
				InputDistributeController.Instance.InputAction(text2, bPress: false);
			}
		}
	}

	private void OnViewShow(EUiViewName viewName, int _)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable uiShowConfig = UiViewConfig.Instance.GetUiShowConfig(viewName);
		if (uiShowConfig.HasValue)
		{
			UiShow value = uiShowConfig.Value;
			if (!value.AllowAutoMotor)
			{
				ResetAssistInput("打开了UI" + viewName);
			}
		}
	}

	public NitroBoostInfo? GetNitroBoostInfo()
	{
		return NitroBoostInfo1;
	}

	public HoldThrottleInfo? GetHoldThrottleInfo()
	{
		return HoldThrottleInfo1;
	}

	public void ExternalResetAssistInput(string? context = null, bool nitro = true, bool throttle = true)
	{
		ResetAssistInput(context, nitro, throttle);
	}

	public static void ConvertCycleInputToSquared(Vector inInput, Vector outInput)
	{
		double num = inInput.Size();
		if (num <= 0.0001)
		{
			outInput.DeepCopy(inInput);
		}
		else
		{
			inInput.Multiply(num / Math.Max(Math.Abs(inInput.X), Math.Abs(inInput.Y)), outInput);
		}
	}

	public static bool ConvertPolarInput(Vector inInput, Vector outInput, double positiveLimit, double negativeLimit, bool prevIsPositive)
	{
		if (inInput.IsNearlyZero(9.999999747378752E-05))
		{
			outInput.Reset();
			return true;
		}
		double value = Rotator.NormalizeAxis(Math.Atan2(inInput.Y, inInput.X) * 57.295780181884766);
		double num = Math.Abs(value);
		double num2 = Math.Sign(value);
		if (num < positiveLimit)
		{
			outInput.X = inInput.Size();
			outInput.Y = num2 * (num / positiveLimit);
			return true;
		}
		if (num < negativeLimit)
		{
			outInput.X = inInput.Size() * (double)(prevIsPositive ? 1 : (-1));
			outInput.Y = num2;
			return prevIsPositive;
		}
		outInput.X = 0.0 - inInput.Size();
		outInput.Y = num2 * ((180.0 - num) / (180.0 - negativeLimit));
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleInputComponent motorcycleInputComponent = (MotorcycleInputComponent)(object)componentTemplate;
		IsDriving = motorcycleInputComponent.IsDriving;
		if (motorcycleInputComponent.PlayerMotorInput != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerMotorInput), "PlayerMotorInput"))
		{
			return false;
		}
		if (motorcycleInputComponent.NitroBoostInfo1 == null)
		{
			NitroBoostInfo1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NitroBoostInfo1), "NitroBoostInfo1"))
		{
			return false;
		}
		if (motorcycleInputComponent.HoldThrottleInfo1 == null)
		{
			HoldThrottleInfo1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HoldThrottleInfo1), "HoldThrottleInfo1"))
		{
			return false;
		}
		if (motorcycleInputComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (motorcycleInputComponent.AudioComp == null)
		{
			AudioComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AudioComp), "AudioComp"))
		{
			return false;
		}
		LastInputSeconds = motorcycleInputComponent.LastInputSeconds;
		if (motorcycleInputComponent.TmpVector1 == null)
		{
			TmpVector1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (motorcycleInputComponent.MotorInputCache == null)
		{
			MotorInputCache = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MotorInputCache), "MotorInputCache"))
		{
			return false;
		}
		PressingBackBraking = motorcycleInputComponent.PressingBackBraking;
		PressingSprint = motorcycleInputComponent.PressingSprint;
		InSprintInternal = motorcycleInputComponent.InSprintInternal;
		BannedSprint = motorcycleInputComponent.BannedSprint;
		InBackBrakingInternal = motorcycleInputComponent.InBackBrakingInternal;
		BannedBackBraking = motorcycleInputComponent.BannedBackBraking;
		MotorJoyStickAngle1 = motorcycleInputComponent.MotorJoyStickAngle1;
		MotorJoyStickAngle2 = motorcycleInputComponent.MotorJoyStickAngle2;
		PrevIsPositive = motorcycleInputComponent.PrevIsPositive;
		AirRotateInput = motorcycleInputComponent.AirRotateInput;
		if (motorcycleInputComponent.CommandIndexMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommandIndexMap), "CommandIndexMap"))
		{
			return false;
		}
		if (motorcycleInputComponent.CommandPriorityMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommandPriorityMap), "CommandPriorityMap"))
		{
			return false;
		}
		if (motorcycleInputComponent.CommandActionMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommandActionMap), "CommandActionMap"))
		{
			return false;
		}
		DebugAssistDrift = motorcycleInputComponent.DebugAssistDrift;
		return true;
	}
}
