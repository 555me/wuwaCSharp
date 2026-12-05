using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Level.Vehicle;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;
using UnrealEngine.Extension;

public class MotorcycleMoveComponent : VehicleMoveComponent
{
	private const float BRAKE_FORWARD_SPEED_THRESHOLD = 200f;

	private const float BRAKE_RIGHT_SPEED_THRESHOLD = 500f;

	private const float BACK_TIME_THRESHOLD = 100f;

	private const float SIDE_SLIDE_SPEED_THRESHOLD = 200f;

	private const double DRIFT_INPUT_X_THRESHOLD = -1E-08;

	private const double DRIFT_INPUT_Y_THRESHOLD = 0.5;

	private const double DRIFT_SPEED_THRESHOLD = 500.0;

	private const float CHECK_ALLOW_SOAR_PERIOD = 200f;

	private const float CHECK_ALLOW_SOAR_HEIGHT_THRESHOLD = 100f;

	private const float ALLOW_SOAR_HEIGHT = 800f;

	[StaticVariableRuleIgnore]
	private static readonly Transform tmpTrans = Transform.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat tmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Quat tmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	[StaticVariableRuleIgnore]
	private static readonly Vector tmpVector = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Quat leftTurn90 = Rotator.Create(0f, -90f, 0f).Quaternion((Quat)null);

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EMotorDriftModel, int> driftModelTagMap = new Dictionary<EMotorDriftModel, int> { 
	{
		EMotorDriftModel.KartingMode,
		GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.新版漂移"]
	} };

	[StaticVariableRuleIgnore]
	private static readonly Dictionary<EMotorSubState, int> motorSubStateTagMap = new Dictionary<EMotorSubState, int>
	{
		{
			(EMotorSubState)0,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.地面.待机状态"]
		},
		{
			(EMotorSubState)2,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.地面.独轮"]
		},
		{
			(EMotorSubState)1,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.地面.双轮"]
		},
		{
			(EMotorSubState)4,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.地面.烧胎"]
		},
		{
			(EMotorSubState)3,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.普通"]
		},
		{
			(EMotorSubState)5,
			GameplayTagDefine.EGameplayTagId["载具.摩托.状态.空中.翱翔"]
		}
	};

	private VehicleBuffComponent? BuffComp;

	private BaseVehiclePerformComponent? PerformComp;

	private readonly Vector TmpInputDirect = Vector.Create();

	private readonly Transform DefaultSeatTrans = Transform.Create();

	private TArray<UPrimitiveComponent> BaseMovementArray = new TArray<UPrimitiveComponent>();

	private HashSet<UPrimitiveComponent> CurrentBaseMovement = new HashSet<UPrimitiveComponent>();

	private HashSet<UPrimitiveComponent> NextBaseMovement = new HashSet<UPrimitiveComponent>();

	private EMotorDriftModel DriftModelInternal;

	private double BackInputTime;

	private bool BackBrakingInternal;

	private bool DriftingStateInternal;

	private double DriftDistance;

	private double DriftStartTime;

	private readonly Vector DriftLastLocation = Vector.Create();

	private bool FrontBrakingStateInternal;

	private bool BackBrakingStateInternal;

	private bool SideSlideInternal;

	private EMotorSubState MotorSubStateInternal = (EMotorSubState)1;

	private double NextCheckAllowTime;

	private readonly Vector LastCheckAllowHeightPosition = Vector.Create();

	private bool AllowSoarInternal;

	private long DriftBuffId;

	private long BackMotorBuff;

	private bool BackingMotorInternal;

	private readonly List<(float, long)> SpeedBuffNotSprint = new List<(float, long)>();

	private readonly List<(float, long)> SpeedBuffSprint = new List<(float, long)>();

	private readonly List<(float, long)> SpeedBuffSoarSprint = new List<(float, long)>();

	private long CurrentMoveBuffInternal;

	private UClass? SprintCameraShake;

	private bool? IsFunctionOpenOverride;

	private int DisableSprintTagFrame;

	[StaticVariableRuleIgnore]
	private readonly Stat Stat0 = Stat.Create("BackingMotor", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat Stat1 = Stat.Create("super.OnTick", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat Stat2 = Stat.Create("UpdateMoveState", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat Stat3 = Stat.Create("UpdateMoveBuff", "", "");

	[StaticVariableRuleIgnore]
	private readonly Stat Stat4 = Stat.Create("UpdateBaseMovement", "", "");

	private EMotorDriftModel DriftModel
	{
		get
		{
			return DriftModelInternal;
		}
		set
		{
			if (DriftModelInternal != value)
			{
				if (driftModelTagMap.ContainsKey(DriftModelInternal))
				{
					TagComponent?.RemoveTag(driftModelTagMap[DriftModelInternal]);
				}
				DriftModelInternal = value;
				if (driftModelTagMap.ContainsKey(value))
				{
					TagComponent?.AddTag(driftModelTagMap[value]);
				}
			}
		}
	}

	public bool BackBraking
	{
		get
		{
			return BackBrakingInternal;
		}
		set
		{
			BackBrakingInternal = value;
		}
	}

	public bool DriftingState
	{
		get
		{
			return DriftingStateInternal;
		}
		set
		{
			if (DriftingStateInternal == value)
			{
				return;
			}
			DriftingStateInternal = value;
			if (value)
			{
				DriftStartTime = Time.Instance.NowSeconds;
				DriftDistance = 0.0;
				DriftLastLocation.DeepCopy(ActorComp.ActorLocationProxy);
				TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.漂移"]);
				if (DriftBuffId > 0)
				{
					BuffComp?.AddBuff(DriftBuffId, new AddBuffParam
					{
						InstigatorId = BuffComp.CreatureDataId,
						Reason = "漂移buff"
					});
				}
			}
			else
			{
				MotorDriftLogEvent motorDriftLogEvent = new MotorDriftLogEvent();
				motorDriftLogEvent.i_drift_distance = (int)Math.Round(DriftDistance / 100.0);
				motorDriftLogEvent.i_drift_time = (int)Math.Round(Time.Instance.NowSeconds - DriftStartTime);
				LogReportController.Instance.LogReport(motorDriftLogEvent);
				TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.漂移"]);
				if (DriftBuffId > 0)
				{
					BuffComp?.RemoveBuff(DriftBuffId, -1, "漂移buff");
				}
			}
		}
	}

	public bool FrontBrakingState
	{
		get
		{
			return FrontBrakingStateInternal;
		}
		set
		{
			if (FrontBrakingStateInternal != value)
			{
				FrontBrakingStateInternal = value;
				if (value)
				{
					TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.刹车.前轮刹"]);
				}
				else
				{
					TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.刹车.前轮刹"]);
				}
			}
		}
	}

	public bool BackBrakingState
	{
		get
		{
			return BackBrakingStateInternal;
		}
		set
		{
			if (BackBrakingStateInternal != value)
			{
				BackBrakingStateInternal = value;
				if (value)
				{
					TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.刹车.后轮刹"]);
				}
				else
				{
					TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.刹车.后轮刹"]);
				}
			}
		}
	}

	protected bool SideSlide
	{
		get
		{
			return SideSlideInternal;
		}
		set
		{
			if (SideSlideInternal != value)
			{
				SideSlideInternal = value;
				if (value)
				{
					TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.车身侧滑"]);
				}
				else
				{
					TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.车身侧滑"]);
				}
			}
		}
	}

	public EMotorSubState MotorSubState
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return MotorSubStateInternal;
		}
		protected set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			if (MotorSubStateInternal == value)
			{
				return;
			}
			if (TagComponent != null)
			{
				int num = (motorSubStateTagMap.ContainsKey(MotorSubStateInternal) ? motorSubStateTagMap[MotorSubStateInternal] : 0);
				int num2 = (motorSubStateTagMap.ContainsKey(value) ? motorSubStateTagMap[value] : GameplayTagDefine.EGameplayTagId["载具.摩托.状态.其他移动状态"]);
				if (num != num2)
				{
					TagComponent.RemoveTag(num);
					TagComponent.AddTag(num2);
				}
			}
			EventSystem.Instance.EmitWithTarget<EMotorSubState, EMotorSubState>(((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, value, MotorSubStateInternal);
			MotorSubStateInternal = value;
			CheckAllowSoar();
		}
	}

	public bool AllowSoar
	{
		get
		{
			return AllowSoarInternal;
		}
		protected set
		{
			if (AllowSoarInternal != value)
			{
				AllowSoarInternal = value;
				if (value)
				{
					TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔高度足够"]);
				}
				else
				{
					TagComponent?.RemoveTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.滑翔高度足够"]);
				}
			}
		}
	}

	private bool BackingMotor
	{
		get
		{
			return BackingMotorInternal;
		}
		set
		{
			if (BackingMotorInternal == value)
			{
				return;
			}
			BackingMotorInternal = value;
			if (BackMotorBuff > 0)
			{
				if (BackingMotorInternal)
				{
					BuffComp?.AddBuff(BackMotorBuff, new AddBuffParam
					{
						InstigatorId = BuffComp.CreatureDataId,
						Reason = "倒车buff"
					});
				}
				else
				{
					BuffComp?.RemoveBuff(BackMotorBuff, -1, "倒车buff");
				}
			}
		}
	}

	protected long CurrentMoveBuff
	{
		get
		{
			return CurrentMoveBuffInternal;
		}
		set
		{
			if (CurrentMoveBuffInternal != value)
			{
				if (CurrentMoveBuffInternal > 0)
				{
					BuffComp?.RemoveBuff(CurrentMoveBuffInternal, -1, "摩托移动buff");
					Log.Instance.Warn((ELogModule)84, (ELogAuthor)6, $"MotorMoveBuff RemoveBuff {CurrentMoveBuffInternal}", default(ReadOnlySpan<(string, object)>));
				}
				CurrentMoveBuffInternal = value;
				if (CurrentMoveBuffInternal > 0)
				{
					BuffComp?.AddBuff(CurrentMoveBuffInternal, new AddBuffParam
					{
						InstigatorId = BuffComp.CreatureDataId,
						Reason = "摩托移动buff"
					});
					Log.Instance.Warn((ELogModule)84, (ELogAuthor)6, $"MotorMoveBuff AddBuff {CurrentMoveBuffInternal}", default(ReadOnlySpan<(string, object)>));
				}
			}
		}
	}

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public void SetIsFunctionOpenOverride(bool? @override)
	{
		IsFunctionOpenOverride = @override;
	}

	private bool IsSoarFunctionOpen()
	{
		if (IsFunctionOpenOverride.HasValue)
		{
			return IsFunctionOpenOverride.Value;
		}
		if (FunctionModel.Instance.IsOpen(EFunctionType.MotorSoar))
		{
			return !FunctionModel.Instance.IsLimit(10154);
		}
		return false;
	}

	public void OnSkill(int skillId, bool _)
	{
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsAutonomousProxy)
		{
			MotorSkillLogEvent motorSkillLogEvent = new MotorSkillLogEvent();
			motorSkillLogEvent.i_skill_id = skillId.ToString();
			LogReportController.Instance.LogReport(motorSkillLogEvent);
		}
	}

	protected override void OnLeaveVehicle(VehiclePassengerInfo info, bool byChangeRole)
	{
		if (!byChangeRole)
		{
			SetMotorSubState((EMotorSubState)1, ESetMotorSubStateSource.LeaveVehicle);
		}
		base.OnLeaveVehicle(info, byChangeRole);
	}

	public void OnSprintTagChange(int tagId, bool tagExist)
	{
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (!tagExist)
		{
			DisableSprintTagFrame = Time.Instance.Frame;
		}
		else
		{
			if (DisableSprintTagFrame + 1 >= Time.Instance.Frame)
			{
				return;
			}
			DisableSprintTagFrame = Time.Instance.Frame;
			BaseVehiclePerformComponent? performComp = PerformComp;
			if (performComp == null)
			{
				return;
			}
			Entity? driver = performComp.Driver;
			if (((driver == null) ? ((bool?)null) : driver.GetComponent<CharacterActorComponent>()?.IsRoleAndCtrlByMe) == true)
			{
				BaseTagComponent? tagComponent = TagComponent;
				if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.第一人称"]))
				{
					CameraController.Instance.PlayCameraShake(SprintCameraShake, null, null, null, playForceFeedback: true);
				}
				else
				{
					CameraController.Instance.PlayForceFeedbackFromCameraShake(TSubclassOf<UCameraShakeBase>.op_Implicit(SprintCameraShake));
				}
			}
		}
	}

	private void OnVehicleDriverChange(Entity? oldDriver, Entity? newDriver)
	{
		if (newDriver != null && newDriver.GetComponent<CharacterActorComponent>()?.IsRoleAndCtrlByMe == true)
		{
			DriftModel = (EMotorDriftModel)GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.MotorDriftModel);
			if (!EventSystem.Instance.Has<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting))
			{
				EventSystem.Instance.Add<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting);
			}
		}
		else
		{
			if (EventSystem.Instance.Has<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting))
			{
				EventSystem.Instance.Remove<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting);
			}
			DriftModel = EMotorDriftModel.None;
		}
	}

	private void OnRefreshMenuSetting(EFunction functionId)
	{
		if (functionId == EFunction.MotorDriftModel)
		{
			DriftModel = (EMotorDriftModel)GameSettingsManager.Instance.GetCurrentValueSafely(EFunction.MotorDriftModel);
		}
	}

	protected override bool OnStart()
	{
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		bool flag = base.OnStart();
		BuffComp = ((EntityComponent)this).Entity.GetComponent<VehicleBuffComponent>();
		UKuroVehicleMovementComponent? vehicleMovement = VehicleMovement;
		if (vehicleMovement != null)
		{
			vehicleMovement.ResetMotorcycle();
		}
		Log.Instance.Info((ELogModule)83, (ELogAuthor)6, "Motorcycle Move OnStart", new ReadOnlySpan<(string, object)>(("Result", (object)flag)));
		MotorSubState = (EMotorSubState)3;
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>();
		if (!(PerformComp?.Config?.Asset is BP_MotorConfig_C bP_MotorConfig_C))
		{
			return flag;
		}
		long num = bP_MotorConfig_C.非加速状态buff.Num();
		SpeedBuffNotSprint.Clear();
		for (int i = 0; i < num; i++)
		{
			SFloatThresholdAndBuff sFloatThresholdAndBuff = bP_MotorConfig_C.非加速状态buff.Get(i);
			SpeedBuffNotSprint.Add((sFloatThresholdAndBuff.Threshold, sFloatThresholdAndBuff.BuffId));
		}
		num = bP_MotorConfig_C.加速状态buff.Num();
		SpeedBuffSprint.Clear();
		for (int j = 0; j < num; j++)
		{
			SFloatThresholdAndBuff sFloatThresholdAndBuff2 = bP_MotorConfig_C.加速状态buff.Get(j);
			SpeedBuffSprint.Add((sFloatThresholdAndBuff2.Threshold, sFloatThresholdAndBuff2.BuffId));
		}
		num = bP_MotorConfig_C.翱翔加速状态buff.Num();
		SpeedBuffSoarSprint.Clear();
		for (int k = 0; k < num; k++)
		{
			SFloatThresholdAndBuff sFloatThresholdAndBuff3 = bP_MotorConfig_C.翱翔加速状态buff.Get(k);
			SpeedBuffSoarSprint.Add((sFloatThresholdAndBuff3.Threshold, sFloatThresholdAndBuff3.BuffId));
		}
		DriftBuffId = bP_MotorConfig_C.漂移buff;
		BackMotorBuff = bP_MotorConfig_C.倒车buff;
		SprintCameraShake = TWeakObjectPtr<UClass>.op_Implicit(ClassExtension.ToWeakClass(bP_MotorConfig_C.冲刺震屏.Get()));
		InitSeatTrans();
		EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnSkill);
		EventSystem.Instance.AddWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		if (SprintCameraShake != null)
		{
			TagComponent?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"], OnSprintTagChange);
			TagComponent?.AddTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"], OnSprintTagChange);
		}
		return flag;
	}

	protected override bool OnEnd()
	{
		bool result = base.OnEnd();
		EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.CharBeforeSkillWithTarget, OnSkill);
		EventSystem.Instance.RemoveWithTarget<Entity, Entity>(((EntityComponent)this).Entity, EEventName.OnVehicleDriverChange, OnVehicleDriverChange);
		if (EventSystem.Instance.Has<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting))
		{
			EventSystem.Instance.Remove<EFunction>(EEventName.RefreshMenuSetting, OnRefreshMenuSetting);
		}
		if (SprintCameraShake != null)
		{
			TagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"], OnSprintTagChange);
			TagComponent?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"], OnSprintTagChange);
		}
		ClearAllCacheData();
		return result;
	}

	protected override void OnDisable(string reason)
	{
		((EntityComponent)this).OnDisable(reason);
		ClearAllCacheData();
	}

	private void ClearAllCacheData()
	{
		BackingMotor = false;
		DriftingState = false;
		CurrentMoveBuff = 0L;
		if (CurrentBaseMovement.Count > 0)
		{
			CurrentBaseMovement.Clear();
			EventSystem.Instance.EmitWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorcycleBaseMovementChanged, (IReadOnlySet<UPrimitiveComponent>)CurrentBaseMovement);
		}
	}

	protected override void SetInputOrder()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Invalid comparison between Unknown and I4
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		VehicleActorComponent? actorComp = ActorComp;
		UKuroVehicleMovementComponent val = ((actorComp != null) ? ((AKuroBaseVehicle)actorComp.Actor).VehicleMovementComponent : null);
		if (val == null)
		{
			return;
		}
		TmpInputDirect.DeepCopy(ActorComp.InputDirectProxy);
		double num = 0.0;
		double num2 = (BackBraking ? 1 : 0);
		BaseTagComponent? tagComponent = TagComponent;
		if (tagComponent != null && tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"]))
		{
			TmpInputDirect.X = 1.0;
		}
		if ((int)MotorSubState == 5)
		{
			num = 0.0;
			num2 = 0.0;
		}
		else
		{
			if (TmpInputDirect.X < 0.0 && !BackingMotor)
			{
				num = 0.0 - TmpInputDirect.X;
				TmpInputDirect.X = 0.0;
			}
			BaseTagComponent? tagComponent2 = TagComponent;
			if (tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.强制刹停"]))
			{
				TmpInputDirect.X = 0.0;
				num = 1.0;
				num2 = 1.0;
			}
		}
		if (!(num >= 0.99) || !(num2 >= 0.99))
		{
			BaseTagComponent? tagComponent3 = TagComponent;
			if (tagComponent3 == null || !tagComponent3.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用转向"]))
			{
				goto IL_0179;
			}
		}
		TmpInputDirect.Y = 0.0;
		goto IL_0179;
		IL_0179:
		val.SetMotorInput(TmpInputDirect.ToUeVectorOld(), (float)num, (float)num2, (Nullable)(ActorComp as MotorcycleActorComponent).AirRotateInputProxy.ToUeVectorOld());
	}

	protected override void OnTick(float delta)
	{
		VehicleActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsMoveAutonomousProxy)
		{
			return;
		}
		TmpInputDirect.DeepCopy(ActorComp.InputDirectProxy);
		if (TmpInputDirect.X >= 0.0)
		{
			BackInputTime = 0.0;
			BackingMotor = false;
		}
		else if (BackBraking)
		{
			BackInputTime = 0.0;
			BackingMotor = false;
		}
		else if (BackInputTime < 100.0)
		{
			double num = ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorForwardProxy);
			if (Math.Abs(ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorRightProxy)) > 500.0 || num > 200.0)
			{
				BackInputTime = 0.0;
			}
			else
			{
				BackInputTime += (long)Time.Instance.DeltaTime;
			}
			BackingMotor = BackInputTime >= 100.0;
		}
		else
		{
			BackingMotor = true;
		}
		base.OnTick(delta);
		UpdateMoveState();
		UpdateMoveBuff();
		UpdateBaseMovement();
		CheckAllowSoar();
	}

	public override void MoveAlongPath(IMoveVehicleConfig config)
	{
		MotorcyclePathMoveTask mainTask = VehiclePathMoveController.Instance.CreateMotorcycleMoveTaskFromSplineId(((EntityComponent)this).Entity, config.SplineId);
		MotorcyclePathMoveTask motorcyclePathMoveTask = mainTask;
		if (motorcyclePathMoveTask == null || !motorcyclePathMoveTask.IsValid())
		{
			return;
		}
		if (config.ForceToFirstPoint == true)
		{
			mainTask.NeedSync = config.NeedSync ?? true;
			mainTask.SimulateRotation = config.SimulateRotation ?? true;
			mainTask.KeepForward = config.KeepForward == true;
			mainTask.EnableDynamicGravity(config.DynamicGravity.HasValue && config.DynamicGravity.Value);
			mainTask.OnMoveEndHandle = (bool result) =>
			{
				if (config.OnMoveEndHandle != null)
				{
					config.OnMoveEndHandle(result);
				}
				DebugCurve = null;
			};
			VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
			DebugCurve = mainTask.CurveInfo?.SplineCurve;
			return;
		}
		int index = ((config.StartFromNearest == true) ? FindNearestNextPoint(mainTask.CurveInfo.SplineCurve) : 0);
		mainTask.JumpToPoint(index);
		mainTask.GetTransformAtSplineIndex(index, TmpTrans);
		IContinuesVariableSpeedMovementSpline? splineConfig = mainTask.CurveInfo.SplineConfig;
		double speed = ((splineConfig != null && splineConfig.TransitionSpeed.HasValue) ? ((float)mainTask.CurveInfo.SplineConfig.TransitionSpeed.Value) : (mainTask.CurveInfo.SplineCurve.GetSplineLength() / mainTask.CurveInfo.TotalTime));
		VehiclePathMoveTask vehiclePathMoveTask = VehiclePathMoveController.Instance.CreateMotorcycleMoveToTask(((EntityComponent)this).Entity, TmpTrans, speed);
		if (vehiclePathMoveTask == null || !vehiclePathMoveTask.IsValid())
		{
			VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
			DebugCurve = mainTask.CurveInfo?.SplineCurve;
			return;
		}
		vehiclePathMoveTask.CurveInfo.SplineId = -config.SplineId;
		vehiclePathMoveTask.NeedSync = config.NeedSync ?? true;
		vehiclePathMoveTask.SimulateRotation = false;
		vehiclePathMoveTask.KeepForward = config.KeepForward == true;
		vehiclePathMoveTask.OnMoveEndHandle = (bool result) =>
		{
			if (!result)
			{
				if (config.OnMoveEndHandle != null)
				{
					config.OnMoveEndHandle(obj: false);
				}
			}
			else
			{
				VehiclePathMoveController.Instance.AddSplineMoveTask(mainTask);
				DebugCurve = mainTask.CurveInfo?.SplineCurve;
				if (config.OnArriveStartPointHandle != null)
				{
					config.OnArriveStartPointHandle(result);
				}
			}
		};
		mainTask.NeedSync = config.NeedSync ?? true;
		mainTask.SimulateRotation = config.SimulateRotation ?? true;
		mainTask.KeepForward = config.KeepForward == true;
		mainTask.EnableDynamicGravity(config.DynamicGravity.HasValue && config.DynamicGravity.Value);
		mainTask.OnMoveEndHandle = (bool result) =>
		{
			if (config.OnMoveEndHandle != null)
			{
				config.OnMoveEndHandle(result);
			}
			DebugCurve = null;
		};
		VehiclePathMoveController.Instance.AddSplineMoveTask(vehiclePathMoveTask);
		DebugCurve = vehiclePathMoveTask.CurveInfo?.SplineCurve;
	}

	protected void UpdateMoveBuff()
	{
		double num = VehicleMovement.MotorAccelConfig.MaxSpeed;
		double num2 = ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorForwardProxy) / num;
		BaseTagComponent? tagComponent = TagComponent;
		List<(float, long)> list;
		if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.冲刺"]))
		{
			BaseTagComponent? tagComponent2 = TagComponent;
			list = ((tagComponent2 != null && tagComponent2.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.移动.翱翔冲刺"])) ? SpeedBuffSoarSprint : SpeedBuffNotSprint);
		}
		else
		{
			list = SpeedBuffSprint;
		}
		bool flag = false;
		foreach (var (num3, currentMoveBuff) in list)
		{
			if (num2 < (double)num3)
			{
				CurrentMoveBuff = currentMoveBuff;
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			CurrentMoveBuff = 0L;
		}
	}

	private void UpdateMoveState()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Invalid comparison between Unknown and I4
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Invalid comparison between Unknown and I4
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Invalid comparison between Unknown and I4
		MotorSubState = VehicleMovement.MotorSubState;
		DriftingState = BackBraking && ActorComp.InputDirectProxy.X > -1E-08 && Math.Abs(ActorComp.InputDirectProxy.Y) > 0.5 && (double)Speed > 500.0 && (int)MotorSubState == 1;
		if (DriftingState)
		{
			DriftDistance += Vector.Dist(ActorComp.ActorLocationProxy, DriftLastLocation);
			DriftLastLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		double num = ActorComp.ActorVelocityProxy.DotProduct(ActorComp.ActorForwardProxy);
		if (!DriftingState && !(num < 200.0))
		{
			BaseTagComponent? tagComponent = TagComponent;
			if ((tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.强制刹停"])) && ((int)MotorSubState == 1 || (int)MotorSubState == 2))
			{
				FrontBrakingState = !BackingMotor && ActorComp.InputDirectProxy.X < 0.0;
				BackBrakingState = BackBraking;
				goto IL_0166;
			}
		}
		FrontBrakingState = false;
		BackBrakingState = false;
		goto IL_0166;
		IL_0166:
		double value = 0.0;
		if ((int)MotorSubState == 1)
		{
			value = ActorComp.ActorRightProxy.DotProduct(ActorComp.ActorVelocityProxy);
		}
		SideSlide = Math.Abs(value) > 200.0;
	}

	private void UpdateBaseMovement()
	{
		UKuroVehicleMovementComponent? vehicleMovement = VehicleMovement;
		if (vehicleMovement != null)
		{
			vehicleMovement.GetBaseMovement(ref BaseMovementArray);
		}
		TArray<UPrimitiveComponent> baseMovementArray = BaseMovementArray;
		int num = baseMovementArray.Num();
		bool flag = true;
		NextBaseMovement.Clear();
		for (long num2 = 0L; num2 < num; num2++)
		{
			UPrimitiveComponent item = baseMovementArray.Get((int)num2);
			NextBaseMovement.Add(item);
			flag = flag && CurrentBaseMovement.Contains(item);
		}
		if (!flag || CurrentBaseMovement.Count != NextBaseMovement.Count)
		{
			HashSet<UPrimitiveComponent> nextBaseMovement = NextBaseMovement;
			HashSet<UPrimitiveComponent> currentBaseMovement = CurrentBaseMovement;
			CurrentBaseMovement = nextBaseMovement;
			NextBaseMovement = currentBaseMovement;
			NextBaseMovement.Clear();
			EventSystem.Instance.EmitWithTarget((object)((EntityComponent)this).Entity, EEventName.MotorcycleBaseMovementChanged, (IReadOnlySet<UPrimitiveComponent>)CurrentBaseMovement);
		}
	}

	private void InitSeatTrans()
	{
		IReadOnlyList<float> floatArrayConfig = ConfigCommonParamById.GetFloatArrayConfig("MotorGetOnSeatTrans");
		if (floatArrayConfig != null && floatArrayConfig.Count >= 9)
		{
			Vector location = Vector.Create((double)floatArrayConfig[0], (double)floatArrayConfig[1], (double)floatArrayConfig[2]);
			Rotator val = Rotator.Create(floatArrayConfig[3], floatArrayConfig[4], floatArrayConfig[5]);
			Vector scale3D = Vector.Create((double)floatArrayConfig[6], (double)floatArrayConfig[7], (double)floatArrayConfig[8]);
			DefaultSeatTrans.SetLocation((IVector)(object)location);
			DefaultSeatTrans.SetRotation((IQuat)(object)val.Quaternion((Quat)null));
			DefaultSeatTrans.SetScale3D((IVector)(object)scale3D);
		}
	}

	public Transform? GetMotorcycleSummonTrans(int entityId, Nullable trans = null)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = EntitySystem.Instance.GetComponent<CharacterActorComponent>(entityId);
		if (component == null)
		{
			Log.Instance.Warn((ELogModule)243, (ELogAuthor)6, "SummonAndRideMotorcycle Error. No ActorComp.", new ReadOnlySpan<(string, object)>(("ActorEntityId", (object)entityId)));
			return null;
		}
		FTransform val = trans ?? DefaultSeatTrans.ToUeTransformOld();
		tmpTrans.FromUeTransform(ref val);
		leftTurn90.Multiply(tmpTrans.GetRotation(), tmpQuat2);
		tmpQuat2.Inverse(tmpQuat);
		component.ActorQuatProxy.Multiply(tmpQuat, tmpQuat2);
		tmpTrans.SetRotation((IQuat)(object)tmpQuat2);
		leftTurn90.RotateVector(tmpTrans.GetLocation(), tmpVector);
		Vector val2 = tmpVector;
		val2.Z += (double)(component.HalfHeight - 45f);
		tmpQuat2.RotateVector(tmpVector, tmpVector);
		component.ActorLocationProxy.Subtraction(tmpVector, tmpVector);
		tmpTrans.SetLocation((IVector)(object)tmpVector);
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		UKuroVehicleMovementComponent? vehicleMovement = VehicleMovement;
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)((vehicleMovement != null) ? ((UActorComponent)vehicleMovement).GetOwner() : null);
		actorTrace.Radius = 5f;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)component.ActorLocationProxy);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpVector);
		if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)component.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "SummonAndRideMotorcycle", "SummonAndRideMotorcycle"))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)component.Actor).GetName());
			buffer[1] = ("tmpTrans", tmpTrans);
			instance.Warn((ELogModule)243, (ELogAuthor)6, "SummonAndRideMotorcycle  Error. Block.", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		UKuroVehicleMovementComponent? vehicleMovement2 = VehicleMovement;
		bool? flag = ((vehicleMovement2 != null) ? new bool?(vehicleMovement2.IsValidTransform(tmpTrans.ToUeTransform(), (TArray<AActor>)null)) : ((bool?)null));
		if (!flag.HasValue || !flag.Value)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("Actor", ((UnrealUObject)component.Actor).GetName());
			buffer2[1] = ("tmpTrans", tmpTrans);
			instance2.Warn((ELogModule)243, (ELogAuthor)6, "SummonAndRideMotorcycle Error. Not ValidTrans.", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		return tmpTrans;
	}

	protected override void UpdateUeMovementDisableState(float delta)
	{
		if (CurrentBaseMovement.Count > 0)
		{
			StopMoveContinuousTime = 0f;
			EnableUeMovementTick("CurrentBaseMovement不为空");
		}
		else
		{
			base.UpdateUeMovementDisableState(delta);
		}
	}

	protected void CheckAllowSoar()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Invalid comparison between Unknown and I4
		if ((int)MotorSubState == 5)
		{
			AllowSoar = true;
			return;
		}
		if (IsSoarFunctionOpen())
		{
			BaseTagComponent? tagComponent = TagComponent;
			if (tagComponent == null || !tagComponent.HasTag(GameplayTagDefine.EGameplayTagId["载具.摩托.功能开关.禁用翱翔"]))
			{
				if ((int)MotorSubState != 3)
				{
					AllowSoar = false;
					return;
				}
				if (Time.Instance.Now < NextCheckAllowTime)
				{
					LastCheckAllowHeightPosition.Subtraction(ActorComp.ActorLocationProxy, TmpVector);
					if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, TmpVector) < 100.0)
					{
						return;
					}
				}
				NextCheckAllowTime = Time.Instance.Now + 200.0;
				LastCheckAllowHeightPosition.DeepCopy(ActorComp.ActorLocationProxy);
				AllowSoar = GetHeightAboveGround(900f) > 800f;
				return;
			}
		}
		AllowSoar = false;
	}

	public override void SetMotorSubState(EMotorSubState subState, ESetMotorSubStateSource source)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		base.SetMotorSubState(subState, source);
		MotorSubState = VehicleMovement.MotorSubState;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		MotorcycleMoveComponent motorcycleMoveComponent = (MotorcycleMoveComponent)(object)componentTemplate;
		if (motorcycleMoveComponent.BuffComp == null)
		{
			BuffComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BuffComp), "BuffComp"))
		{
			return false;
		}
		if (motorcycleMoveComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (motorcycleMoveComponent.TmpInputDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpInputDirect), "TmpInputDirect"))
		{
			return false;
		}
		if (motorcycleMoveComponent.DefaultSeatTrans != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultSeatTrans), "DefaultSeatTrans"))
		{
			return false;
		}
		if (motorcycleMoveComponent.BaseMovementArray == null)
		{
			BaseMovementArray = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UPrimitiveComponent>(BaseMovementArray), "BaseMovementArray"))
		{
			return false;
		}
		if (motorcycleMoveComponent.CurrentBaseMovement == null)
		{
			CurrentBaseMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UPrimitiveComponent>(CurrentBaseMovement), "CurrentBaseMovement"))
		{
			return false;
		}
		if (motorcycleMoveComponent.NextBaseMovement == null)
		{
			NextBaseMovement = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<UPrimitiveComponent>(NextBaseMovement), "NextBaseMovement"))
		{
			return false;
		}
		DriftModelInternal = motorcycleMoveComponent.DriftModelInternal;
		BackInputTime = motorcycleMoveComponent.BackInputTime;
		BackBrakingInternal = motorcycleMoveComponent.BackBrakingInternal;
		DriftingStateInternal = motorcycleMoveComponent.DriftingStateInternal;
		DriftDistance = motorcycleMoveComponent.DriftDistance;
		DriftStartTime = motorcycleMoveComponent.DriftStartTime;
		if (motorcycleMoveComponent.DriftLastLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DriftLastLocation), "DriftLastLocation"))
		{
			return false;
		}
		FrontBrakingStateInternal = motorcycleMoveComponent.FrontBrakingStateInternal;
		BackBrakingStateInternal = motorcycleMoveComponent.BackBrakingStateInternal;
		SideSlideInternal = motorcycleMoveComponent.SideSlideInternal;
		MotorSubStateInternal = motorcycleMoveComponent.MotorSubStateInternal;
		NextCheckAllowTime = motorcycleMoveComponent.NextCheckAllowTime;
		if (motorcycleMoveComponent.LastCheckAllowHeightPosition != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastCheckAllowHeightPosition), "LastCheckAllowHeightPosition"))
		{
			return false;
		}
		AllowSoarInternal = motorcycleMoveComponent.AllowSoarInternal;
		DriftBuffId = motorcycleMoveComponent.DriftBuffId;
		BackMotorBuff = motorcycleMoveComponent.BackMotorBuff;
		BackingMotorInternal = motorcycleMoveComponent.BackingMotorInternal;
		if (motorcycleMoveComponent.SpeedBuffNotSprint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpeedBuffNotSprint), "SpeedBuffNotSprint"))
		{
			return false;
		}
		if (motorcycleMoveComponent.SpeedBuffSprint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpeedBuffSprint), "SpeedBuffSprint"))
		{
			return false;
		}
		if (motorcycleMoveComponent.SpeedBuffSoarSprint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpeedBuffSoarSprint), "SpeedBuffSoarSprint"))
		{
			return false;
		}
		CurrentMoveBuffInternal = motorcycleMoveComponent.CurrentMoveBuffInternal;
		if (motorcycleMoveComponent.SprintCameraShake == null)
		{
			SprintCameraShake = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SprintCameraShake), "SprintCameraShake"))
		{
			return false;
		}
		IsFunctionOpenOverride = motorcycleMoveComponent.IsFunctionOpenOverride;
		DisableSprintTagFrame = motorcycleMoveComponent.DisableSprintTagFrame;
		if (motorcycleMoveComponent.Stat0 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Stat0), "Stat0"))
		{
			return false;
		}
		if (motorcycleMoveComponent.Stat1 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Stat1), "Stat1"))
		{
			return false;
		}
		if (motorcycleMoveComponent.Stat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Stat2), "Stat2"))
		{
			return false;
		}
		if (motorcycleMoveComponent.Stat3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Stat3), "Stat3"))
		{
			return false;
		}
		if (motorcycleMoveComponent.Stat4 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Stat4), "Stat4"))
		{
			return false;
		}
		return true;
	}

	public MotorcycleMoveComponent()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
	}
}
