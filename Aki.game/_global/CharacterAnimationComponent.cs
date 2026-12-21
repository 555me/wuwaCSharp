using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.Role.Common;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using CSharpScript.Game.NewWorld.SceneItem.Elevator;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

public class CharacterAnimationComponent : BaseAnimationComponent
{
	public const int PERFORMANCE_COUNT = 3;

	private const float ROTATABLE_THREADHOLD = 0.5f;

	private const float MIN_SCLOPE_SCALE = 0.5f;

	private const float MAX_SCLOPE_SCALE = 1f;

	private const float BLINK_MOVE_MIN_TIME = 5f;

	private const float CAMERA_INFEED_ME = 0.3f;

	private const float TURN_SPEED = 0.36f;

	private const float TURN_RATIO = 0.04f;

	private const int WATCH_CAMERA_TIME = 1000;

	private const int WATCH_CAMERA_TIME_2 = 3000;

	private const int HEAD_INTERP_SPEED = 5;

	private const int FIND_SIGHT_TARGET_ITEM_PERIOD = 1000;

	private const int SIGHT_TARGET_ITEM_DISTANCE_THREAHOLD = 2000;

	private const int SQUARE_SIGHT_TARGET_ITEM_DISTANCE_THREAHOLD = 4000000;

	private const float SIGHT_LOCK_YAW_MIN = -23f;

	private const float SIGHT_LOCK_YAW_MAX = 23f;

	private const float SIGHT_LOCK_PITCH_MIN = -10f;

	private const float SIGHT_LOCK_PITCH_MAX = 13f;

	private const float SIGHT_LOCK_ASSIT_LIMIT = 5f;

	[StaticVariableRuleIgnore]
	public static readonly FVector SightDirectInSightBone = new FVector(0.3f, -1f, 0f);

	[StaticVariableRuleIgnore]
	public static readonly FVector UpAxisInSightBone = new FVector(1f, 0.3f, 0f);

	public const int MIN_BUFFER_TIME_LENGTH = 10;

	private const int MAX_BUFFER_TIME_LENGTH = 60000;

	private const int BATLLE_IDLE_TIME = 5000;

	private const int REFRESH_PERFORMANCE_PERIOD = 5000;

	private const int REFRESH_PERFORMANCE_PERIOD_NOT_MOVE = 5000;

	[StaticVariableRuleIgnore]
	private static readonly int[][] priorityToMaxSquareDistance = new int[3][]
	{
		new int[2] { 5, 250000 },
		new int[2] { 10, 1000000 },
		new int[2] { 20, 4000000 }
	};

	private const float WALK_RUN_MIX_LERP = 0.995f;

	private const float DEFAULT_CAMERA_HEIGHT_RATE = 1f / 3f;

	private const float MODEL_BUFFER_SMOOTH_FACTOR = 0.75f;

	[StaticVariableRuleIgnore]
	private static readonly int[] limitBlendSpaceY = new int[2] { -30, 30 };

	[StaticVariableRuleIgnore]
	private static readonly int[] limitBlendSpaceX = new int[2] { -90, 90 };

	private const string PROFILE_KEY = "CharacterAnimationComponent_Performance";

	public static readonly FName CameraPosition = new FName("CameraPosition");

	public static readonly FName HitCase = new FName("HitCase");

	private BaseMoveComponent? MoveComp;

	private CharacterAiComponent? AiComp;

	private BaseTagComponent? TagComp;

	private CharacterWeaponComponent? WeaponComp;

	private BasePerformComponent? PerformComp;

	private CharacterFloatingComponent? FloatingComp;

	private CharacterDriveVehicleComponent? DriveVehicleComp;

	private UKuroCharacterAnimationComponent? AnimationComp;

	private float WalkRunMix = -0f;

	protected UCurveFloat? SlopeStepPeriodicCurve;

	protected UCurveFloat? SlopeStepSizeCurve;

	private float DegMovementSlopeInternal;

	private float IkMeshOffsetInternal;

	private readonly Vector MovementTerrainNormalInternal = Vector.Create();

	private double NextFindSightTargetItemTime;

	private readonly Vector TmpTargetSight = Vector.Create();

	private Vector? PlayerAISightPoint;

	private BaseActorComponent? PlayerAiSightItem;

	private readonly Vector SelfieCameraWorldLocation = Vector.Create();

	private readonly Vector SelfieHeadWorldLocation = Vector.Create();

	private bool HasSelfieCameraWorldLocation;

	private bool IsSelfieSightActive;

	private Quat? SightFixQuat;

	private SightCameraData? SightData;

	private bool IsEnableDirectlySight;

	private bool PendingSightSnap;

	public bool EnableLowerBlend;

	public bool EnableLeftArmBlend;

	public bool EnableRightArmBlend;

	private readonly Transform TmpTransform = Transform.Create();

	private readonly Transform TmpTransform2 = Transform.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpPos = Vector.Create();

	private readonly Vector TmpPos2 = Vector.Create();

	private readonly Vector TmpDirect = Vector.Create();

	private readonly Vector TmpDirect2 = Vector.Create();

	private readonly Vector TmpDirect3 = Vector.Create();

	private double NextWatchCameraTime;

	protected Transform BufferModelTransform = Transform.Create();

	protected Transform BufferOriginTransform = Transform.Create();

	protected Transform BufferShowTransform = Transform.Create();

	protected float BufferNowTime;

	protected float BufferTimeLength;

	protected int LastRemainBufferFrame;

	protected float RemainBufferTime;

	protected float BufferNowScale = 1f;

	private bool HasPlayerEvent;

	protected bool BufferLocation;

	private readonly Vector LastLocation = Vector.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector SocketLocation = Vector.Create();

	private readonly Rotator ExtraBlendSpaceFacingRotator = Rotator.Create();

	private int LastTickFrame = -1;

	private float BattleIdleEndTimeInternal;

	private int? TemporaryHiddenHandle = 0;

	private int RoleId;

	[StaticVariableRuleIgnore]
	private static readonly int SIGHT_FOLLOW_CAMERA_TAG_ID = GameplayTagUtils.GetTagIdByName("功能.动画.视线跟随相机");

	private int HiddenCount = -1;

	private ECameraPositionType CameraPositionType = ECameraPositionType.Default;

	private readonly Vector CameraPositionOffset = Vector.Create();

	public AnimLogicParamsSetter? AnimLogicParamsSetter;

	private EntityHandle? Handle;

	private readonly Vector MeshLocationOffset = Vector.Create();

	private int CacheKuroAnimInstanceLod;

	public RotateBonesToTargetManager? RotateBonesToTargetMgr;

	private PerformanceConditionParams? PerformanceConditionParams;

	private bool[] PerformancePositionValid = new bool[3];

	private HashSet<int>[] PerformanceTagSet = new HashSet<int>[3]
	{
		new HashSet<int>(),
		new HashSet<int>(),
		new HashSet<int>()
	};

	protected UKuroAnimInstanceRole? MainAnimInstanceRole;

	private readonly Vector LastRefreshPerformanceLocation = Vector.Create(-100000000.0, -100000000.0, -100000000.0);

	private double NextRefreshPerformanceTime;

	private bool OnMovingElevatorInternal;

	private bool IsDengDengDoll;

	private static readonly FName DengDengBoneName = new FName("DD_Bip001Pelvis");

	private readonly Vector CacheDengDengBone = Vector.Create();

	private bool IsLuosela;

	private USkeletalMeshComponent? CacheWeaponCase0;

	private int LuoselaLogCount;

	private bool AddedEvents;

	private float TurnSpeedInternal = 0.36f;

	private float TurnRatioInternal = 0.04f;

	private int ShowActorDisableAnimOptimizationCount;

	private readonly HashSet<ECharMoveState> StopBattleIdleEndTimeMoveStates = new HashSet<ECharMoveState>
	{
		ECharMoveState.Walk,
		ECharMoveState.Stand,
		ECharMoveState.WalkStop,
		ECharMoveState.RunStop,
		ECharMoveState.SprintStop
	};

	private LevelPlayRoleMontage? LevelPlayRoleMontageInternal;

	private int TickProcessId;

	private bool InitExtendConfig;

	private Nullable ExtendConfig;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CharacterActorComponent),
		typeof(CreatureDataComponent)
	};

	protected new CharacterActorComponent? ActorComp => base.ActorComp as CharacterActorComponent;

	public float DegMovementSlope => DegMovementSlopeInternal;

	public float IkMeshOffset
	{
		get
		{
			return IkMeshOffsetInternal;
		}
		set
		{
			IkMeshOffsetInternal = value;
		}
	}

	public Vector MovementTerrainNormal => MovementTerrainNormalInternal;

	public float BattleIdleEndTime => BattleIdleEndTimeInternal;

	public bool IsTemporaryHidden => HiddenCount >= 0;

	private bool OnMovingElevator
	{
		get
		{
			return OnMovingElevatorInternal;
		}
		set
		{
			if (OnMovingElevatorInternal != value)
			{
				OnMovingElevatorInternal = value;
				if (Mesh != null)
				{
					Mesh.WeakenKawaiiFollow = (value ? 0.3f : 1f);
				}
			}
		}
	}

	public QuadrupedControlLogic? QuadrupedControl { get; private set; }

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedForceAfterTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public void ResetSightSpeedRate()
	{
		TurnSpeedInternal = 0.36f;
		TurnRatioInternal = 0.04f;
	}

	public void SetSightSpeedRate(float rate)
	{
		TurnSpeedInternal = 0.36f * rate;
		TurnRatioInternal = MathUtils.Instance.Clamp((float)Math.Pow(0.03999999910593033, rate), 0f, 1f);
	}

	public void SetSightSpeedAndRatio(float speed, float ratio)
	{
		TurnSpeedInternal = speed;
		TurnRatioInternal = ratio;
	}

	private void OnStateInheritResetSetter(UKuroAnimInstanceChar animInstance)
	{
		if (AnimLogicParamsSetter == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)37, "状态继承时AnimLogicParamsSetter为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UAbpLogicParams logicParams = animInstance.LogicParams;
		if (logicParams == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)37, "状态继承时LogicParams为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AnimLogicParamsSetter.SitDown = logicParams.bSitDown;
		AnimLogicParamsSetter.SitDownType = logicParams.SitDownType;
		AnimLogicParamsSetter.SitDownDirect = logicParams.SitDownDirect;
		AnimLogicParamsSetter.StandUpDirect = logicParams.StandUpDirect;
	}

	private void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		if (other == null || !((ObjectBase)other).Valid)
		{
			return;
		}
		CharacterAnimationComponent component = other.GetComponent<CharacterAnimationComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		if (notInheritMoveAndAnim)
		{
			TemporaryHidden();
			return;
		}
		BaseTagComponent component2 = other.GetComponent<BaseTagComponent>();
		if (component2 != null && component2.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.通用空中射击"]))
		{
			return;
		}
		UAnimInstance animInstance = Mesh.GetAnimInstance();
		UAnimInstance animInstance2 = GetAnimInstance();
		if (animInstance != animInstance2)
		{
			animInstance.SyncAnimStates((UAnimInstance)null);
		}
		UAnimInstance? specialAnimInstance = SpecialAnimInstance;
		if (specialAnimInstance != null)
		{
			USkeleton currentSkeleton = specialAnimInstance.CurrentSkeleton;
			if (((currentSkeleton != null) ? new bool?(((UnrealObject)currentSkeleton).IsValid()) : ((bool?)null)) == true)
			{
				SpecialAnimInstance.SyncAnimStates((UAnimInstance)null);
			}
		}
		UAnimInstance? specialAnimInstance2 = component.SpecialAnimInstance;
		if (specialAnimInstance2 != null)
		{
			USkeleton currentSkeleton2 = specialAnimInstance2.CurrentSkeleton;
			if (((currentSkeleton2 != null) ? new bool?(((UnrealObject)currentSkeleton2).IsValid()) : ((bool?)null)) == true)
			{
				component.SpecialAnimInstance.SyncAnimStates((UAnimInstance)null);
			}
		}
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)animInstance2, CharacterNameDefines.Instance.ABP_BASEROLE) && UKuroStaticLibrary.IsObjectClassByName((UObject)(object)component.MainAnimInstanceInternal, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			(animInstance2 as ABP_BaseRole_C).替换角色时同步动作数据(component.MainAnimInstance as ABP_BaseRole_C);
			OnStateInheritResetSetter((UKuroAnimInstanceChar)(object)(animInstance2 as ABP_BaseRole_C));
		}
		else if (animInstance2 != null)
		{
			animInstance2.SyncAnimStates((UAnimInstance)null);
		}
		CharacterAnimationSyncComponent component3 = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationSyncComponent>();
		component3?.ClearOrders();
		component3?.AnimationStateInitPush();
		TemporaryHidden();
	}

	private void TemporaryHidden()
	{
		int? temporaryHiddenHandle = TemporaryHiddenHandle;
		if (temporaryHiddenHandle.HasValue && temporaryHiddenHandle.GetValueOrDefault() != 0)
		{
			Log.Instance.Warn((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧【重复隐藏】", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return;
		}
		TemporaryHiddenHandle = ActorComp.DisableActor("[CharacterAnimationComponent.TemporaryHidden] 短暂消失");
		HiddenCount = 1;
		GetAnimInstance().ForceSetCurrentMontageBlendTime(0f, (UAnimMontage)null);
		Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧 【隐藏开始】", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
	}

	private void ResetTemporaryHidden()
	{
		if (HiddenCount > 0)
		{
			HiddenCount--;
		}
		else if (HiddenCount == 0)
		{
			ActorComp.EnableActor(TemporaryHiddenHandle.Value);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧 【隐藏结束】", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			TemporaryHiddenHandle = null;
			HiddenCount = -1;
		}
	}

	private void ResetPerformance()
	{
		if (PerformanceConditionParams != null)
		{
			for (int i = 0; i < 3; i++)
			{
				PerformanceTagSet[i].Clear();
				foreach (int item in PerformanceConditionParams.DisableTagIds[i])
				{
					if (TagComp.HasTag(item))
					{
						PerformanceTagSet[i].Add(item);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < 3; j++)
			{
				PerformanceTagSet[j].Clear();
			}
		}
	}

	private void OnChangeMeshAnim()
	{
		GetAnimInstanceFromMesh();
		RecoverLogicParams();
		StartAnimInstance();
		ResetPerformance();
		((EntityComponent)this).Entity.GetComponent<CharacterAnimationSyncComponent>()?.RebuildAnimationStates();
		((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>()?.RefreshCharacterAnimInstance();
	}

	private void OnTeleportStart(bool loading)
	{
		if (loading)
		{
			LevelLoadingModel instance = LevelLoadingModel.Instance;
			if (instance == null || !instance.IsLoading)
			{
				return;
			}
		}
		ResetAnimVariable();
	}

	private void OnTeleportOpenLoadingEnd()
	{
		ResetAnimVariable();
	}

	private void OnCharRoleDown(bool isDrowning)
	{
		if (!isDrowning)
		{
			ResetAnimVariable();
		}
	}

	private void OnPreSetActorHidden(int entityId, bool active)
	{
		if (entityId == ((ObjectBase)((EntityComponent)this).Entity).Id && active)
		{
			StartForceDisableAnimOptimization(EForceDisableAnimOptimization.ShowDelay);
			ShowActorDisableAnimOptimizationCount = 2;
		}
	}

	private void OnRequestClearMeshRotationBuffer()
	{
		StopModelBuffer();
	}

	private void ResetAnimVariable()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		BattleIdleEndTimeInternal = 0f;
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)MainAnimInstance, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			(MainAnimInstance as ABP_BaseRole_C).CleanAnimVariable();
		}
	}

	private void OnUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		BattleIdleEndTimeInternal = 0f;
	}

	private void OnBeHit(HitInformation hitData, HitContext hitContext)
	{
		BattleIdleEndTimeInternal = 0f;
	}

	private void OnUnifiedMoveStateChanged(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (!StopBattleIdleEndTimeMoveStates.Contains(newMoveState))
		{
			BattleIdleEndTimeInternal = 0f;
		}
	}

	public LevelPlayRoleMontage GetLevelPlayRoleMontage()
	{
		if (LevelPlayRoleMontageInternal == null)
		{
			LevelPlayRoleMontageInternal = new LevelPlayRoleMontage(this);
		}
		return LevelPlayRoleMontageInternal;
	}

	public LevelPlayRoleMontage? GetLevelPlayRoleMontageIfExist()
	{
		return LevelPlayRoleMontageInternal;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		AnimLogicParamsSetter = new AnimLogicParamsSetter();
		Handle = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		return true;
	}

	protected override bool OnClear()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayRoleMontageInternal?.Clear();
		LevelPlayRoleMontageInternal = null;
		SetQuadrupedControl(null);
		ResetExtraBlendSpaceFacingRotation();
		RemovePlayerAISightTarget();
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)MainAnimInstanceInternal, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
			UAbpLogicParams logicParams = ((UKuroAnimInstanceChar)((mainAnimInstanceInternal is UKuroAnimInstanceRole) ? mainAnimInstanceInternal : null)).LogicParams;
			if (logicParams != null)
			{
				MontageManager.StopMontage(new IStopMontageParam
				{
					Method = EStopMethod.BlendOut,
					BlendOutTime = 0f
				});
				MainAnimInstanceInternal.SyncAnimStates((UAnimInstance)null);
				UObject defaultObject = UKuroStaticLibrary.GetDefaultObject(((UnrealUObject)logicParams).GetClass());
				UAbpLogicParams val = (UAbpLogicParams)(object)((defaultObject is UAbpLogicParams) ? defaultObject : null);
				logicParams.AccelerationRef = Vector.Create((IVector)(object)val.AccelerationRef).ToUeVectorOld();
				logicParams.AcceptedNewBeHitRef = val.AcceptedNewBeHitRef;
				logicParams.BattleIdleTimeRef = val.BattleIdleTimeRef;
				logicParams.BeHitAnimRef = val.BeHitAnimRef;
				logicParams.BeHitDirectRef = Vector.Create((IVector)(object)val.BeHitDirectRef).ToUeVectorOld();
				logicParams.BeHitLocationRef = Vector.Create((IVector)(object)val.BeHitLocationRef).ToUeVectorOld();
				logicParams.BeHitSocketNameRef = FNameUtil.EMPTY;
				logicParams.CharCameraStateRef = val.CharCameraStateRef;
				logicParams.CharMoveStateRef = val.CharMoveStateRef;
				logicParams.CharPositionStateRef = val.CharPositionStateRef;
				logicParams.ClimbInfoRef = val.ClimbInfoRef;
				logicParams.ClimbOnWallAngleRef = val.ClimbOnWallAngleRef;
				logicParams.ClimbStateRef = val.ClimbStateRef;
				logicParams.DegMovementSlopeRef = val.DegMovementSlopeRef;
				logicParams.DoubleHitInAirRef = val.DoubleHitInAirRef;
				logicParams.EnterFkRef = val.EnterFkRef;
				logicParams.GroundedTimeRef = val.GroundedTimeRef;
				logicParams.HasMoveInputRef = val.HasMoveInputRef;
				logicParams.InputDirectRef = Vector.Create((IVector)(object)val.InputDirectRef).ToUeVectorOld();
				logicParams.InputRotatorRef = val.InputRotatorRef;
				logicParams.ExtraFaceBSRotatorRef = val.ExtraFaceBSRotatorRef;
				logicParams.IsFallingIntoWaterRef = val.IsFallingIntoWaterRef;
				logicParams.IsJumpRef = val.IsJumpRef;
				logicParams.IsMovingRef = val.IsMovingRef;
				logicParams.JumpUpRateRef = val.JumpUpRateRef;
				logicParams.RagQuitStateRef = val.RagQuitStateRef;
				logicParams.SightDirectRef = Vector.Create((IVector)(object)val.SightDirectRef).ToUeVectorOld();
				logicParams.SlideForwardRef = Vector.Create((IVector)(object)val.SlideForwardRef).ToUeVectorOld();
				logicParams.SlideStandModeRef = val.SlideStandModeRef;
				logicParams.SlideSwitchThisFrameRef = val.SlideSwitchThisFrameRef;
				logicParams.SpeedRef = val.SpeedRef;
				logicParams.SprintSwimOffsetLerpSpeedRef = val.SprintSwimOffsetLerpSpeedRef;
				logicParams.SprintSwimOffsetRef = val.SprintSwimOffsetRef;
			}
		}
		return true;
	}

	protected override bool OnInit()
	{
		PerformancePositionValid = new bool[3];
		PerformanceTagSet = new HashSet<int>[3]
		{
			new HashSet<int>(),
			new HashSet<int>(),
			new HashSet<int>()
		};
		base.OnInit();
		SlopeStepPeriodicCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CharacterMovementCurves/AngleToStepFrequency.AngleToStepFrequency");
		SlopeStepSizeCurve = ResourceSystem.Instance.GetLoadedAsset<UCurveFloat>("/Game/Aki/Character/BaseCharacter/Curves/CharacterMovementCurves/AngleToStepLength.AngleToStepLength");
		if (SlopeStepPeriodicCurve == null || SlopeStepSizeCurve == null)
		{
			return false;
		}
		float 注释时的抬升角度 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetModelConfig().注释时的抬升角度;
		if (注释时的抬升角度 != 0f)
		{
			SightFixQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
			Quat.FindBetween(Vector.ForwardVectorProxy, Vector.Create(Math.Cos(注释时的抬升角度 * ((float)Math.PI / 180f)), 0.0, Math.Sin(注释时的抬升角度 * ((float)Math.PI / 180f))), SightFixQuat);
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		base.ActorComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		TsBaseCharacter actor = ActorComp.Actor;
		if (((actor != null) ? ((ACharacter)actor).Mesh : null) == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)6, "模型仍未初始化", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		Actor = ActorComp.Actor;
		Mesh = ((ACharacter)Actor).Mesh;
		CacheKuroAnimInstanceLod = Mesh.KuroAnimInstanceLod;
		if (((USkinnedMeshComponent)Mesh).SkeletalMesh == null)
		{
			return true;
		}
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		AiComp = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		WeaponComp = ((EntityComponent)this).Entity.GetComponent<CharacterWeaponComponent>();
		PerformComp = ((EntityComponent)this).Entity.GetComponent<BasePerformComponent>();
		FloatingComp = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		DriveVehicleComp = ((EntityComponent)this).Entity.GetComponent<CharacterDriveVehicleComponent>();
		if (Mesh != null)
		{
			Mesh.KuroLodMask = CreatureModel.Instance.KuroLodMask;
			((USceneComponent)Mesh).bKuroDeferMovementChildTransforms = ActorComp.CreatureData.IsMecha();
		}
		if (!Info.Instance.EnableForceTick)
		{
			UActorComponent componentByClass = ((AActor)Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroCharacterAnimationComponent.StaticClass()));
			AnimationComp = (UKuroCharacterAnimationComponent?)(object)((componentByClass is UKuroCharacterAnimationComponent) ? componentByClass : null);
			UKuroCharacterAnimationComponent? animationComp = AnimationComp;
			if (animationComp == null || !((UnrealObject)animationComp).IsValid())
			{
				TsBaseCharacter? actor2 = Actor;
				TSubclassOf<UActorComponent> val = TSubclassOf<UActorComponent>.op_Implicit(UKuroCharacterAnimationComponent.StaticClass());
				FTransform val2 = new FTransform();
				UActorComponent val3 = ((AActor)actor2).AddComponentByClass(val, false, ref val2, false, default(FName));
				AnimationComp = (UKuroCharacterAnimationComponent?)(object)((val3 is UKuroCharacterAnimationComponent) ? val3 : null);
			}
			((UActorComponent)AnimationComp).SetComponentTickEnabled(true);
		}
		GetAnimInstanceFromMesh();
		if (MainAnimInstanceInternal == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Entity", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("pbDataId", ActorComp.CreatureData.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)6, "缺少MainAnimInstance", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		InitBaseInfo();
		AddEvents();
		CheckNpcAnimationAssets();
		if (((USceneComponent)Mesh).DoesSocketExist(CameraPosition))
		{
			CameraPositionType = ECameraPositionType.CameraPosition;
			Vector cameraPositionOffset = CameraPositionOffset;
			FTransformDouble val4 = ((USceneComponent)Mesh).D_GetSocketTransform(CameraPosition, (ERelativeTransformSpace)1);
			FVectorDouble location = val4.GetLocation();
			cameraPositionOffset.FromUeVector(ref location);
		}
		else if (((USceneComponent)Mesh).DoesSocketExist(HitCase))
		{
			CameraPositionType = ECameraPositionType.HitCase;
		}
		else
		{
			CameraPositionType = ECameraPositionType.Default;
		}
		Nullable config;
		if (ActorComp.IsRoleAndCtrlByMe)
		{
			int roleId = ActorComp.CreatureData.GetRoleId();
			config = ConfigPerformanceConditionByIdWithZero.GetConfig(roleId, roleId, roleId, true);
			if (config.HasValue)
			{
				PerformanceCondition value = config.Value;
				if (value.Id != 0)
				{
					goto IL_033f;
				}
			}
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(roleId);
			if (baseRoleId != roleId)
			{
				config = ConfigPerformanceConditionByIdWithZero.GetConfig(baseRoleId, baseRoleId, baseRoleId, true);
			}
			goto IL_033f;
		}
		goto IL_042f;
		IL_042f:
		RotateBonesToTargetMgr = new RotateBonesToTargetManager(ActorComp);
		string name = ((UnrealUObject)Actor).GetName();
		IsDengDengDoll = name.Contains("DengDengDoll");
		IsLuosela = name.Contains("BP_Luosela");
		ResetSightSpeedRate();
		return true;
		IL_033f:
		PerformanceConditionParams = (config.HasValue ? new PerformanceConditionParams(this, config.Value) : null);
		if (!config.HasValue)
		{
			for (int i = 0; i < 3; i++)
			{
				UKuroAnimInstanceRole? mainAnimInstanceRole = MainAnimInstanceRole;
				if (mainAnimInstanceRole != null)
				{
					mainAnimInstanceRole.ValidPerformanceIndexes.Add(i);
				}
			}
		}
		else
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (HashSet<int> disableTagId in PerformanceConditionParams.DisableTagIds)
			{
				foreach (int item in disableTagId)
				{
					if (!hashSet.Contains(item))
					{
						hashSet.Add(item);
						TagComp.AddTagAddOrRemoveListener(item, TagChanged);
					}
				}
			}
		}
		ResetPerformance();
		goto IL_042f;
	}

	protected override void InitBaseInfo()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		WalkRunMix = 1f;
		NextWatchCameraTime = 0.0;
		DegMovementSlopeInternal = 0f;
		IkMeshOffset = 0f;
		USkeletalMeshComponent mesh = Mesh;
		Transform bufferOriginTransform = BufferOriginTransform;
		FTransformDouble val = ((USceneComponent)mesh).D_GetRelativeTransform();
		bufferOriginTransform.FromUeTransform(ref val);
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsRoleAndCtrlByMe && (BufferOriginTransform.GetLocation().X != 0.0 || BufferOriginTransform.GetLocation().Y != 0.0))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)Actor).GetName());
			buffer[1] = ("Origin", BufferOriginTransform);
			instance.Error((ELogModule)29, (ELogAuthor)6, "Animation.InitBaseInfo OriginTransError", (ReadOnlySpan<(string, object)>)buffer);
			TmpDirect.Set(0.0, 0.0, (double)(0f - ActorComp.ScaledHalfHeight));
			TmpTransform.SetLocation((IVector)(object)TmpDirect);
			Rotator val2 = Rotator.Create();
			val2.Set(0f, -90f, 0f);
			TmpTransform.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
			TmpTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
			val = TmpTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
		Transform bufferShowTransform = BufferShowTransform;
		val = ((USceneComponent)mesh).D_GetRelativeTransform();
		bufferShowTransform.FromUeTransform(ref val);
		EEntityType entityType = ActorComp.CreatureData.GetEntityType();
		RoleId = ActorComp.CreatureData.GetRoleId();
		SightDirect.DeepCopy(Vector.RightVectorProxy);
		SightDirect2.DeepCopy(Vector.RightVectorProxy);
		PendingSightSnap = false;
		if ((int)entityType == 0)
		{
			IsPlayer = true;
		}
		else
		{
			IsPlayer = false;
		}
		InitAnimOptimizationParams();
	}

	protected override void GetAnimInstanceFromMesh()
	{
		base.GetAnimInstanceFromMesh();
		if (MainAnimInstanceInternal is UKuroAnimInstanceRole)
		{
			UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
			MainAnimInstanceRole = (UKuroAnimInstanceRole?)(object)((mainAnimInstanceInternal is UKuroAnimInstanceRole) ? mainAnimInstanceInternal : null);
		}
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		if (AnimationComp == null)
		{
			return;
		}
		float inverseSelfCenteredTimeDilation = GetInverseSelfCenteredTimeDilation();
		bool flag = inverseSelfCenteredTimeDilation > 1f;
		if (!Info.Instance.EnableForceTick)
		{
			UKuroCharacterAnimationComponent? animationComp = AnimationComp;
			animationComp.BufferNowTime /= BufferNowScale;
			UKuroCharacterAnimationComponent? animationComp2 = AnimationComp;
			animationComp2.BufferTimeLength /= BufferNowScale;
			if (flag)
			{
				UKuroCharacterAnimationComponent? animationComp3 = AnimationComp;
				animationComp3.BufferNowTime *= inverseSelfCenteredTimeDilation;
				UKuroCharacterAnimationComponent? animationComp4 = AnimationComp;
				animationComp4.BufferTimeLength *= inverseSelfCenteredTimeDilation;
			}
		}
		else
		{
			BufferNowTime /= BufferNowScale;
			BufferTimeLength /= BufferNowScale;
			if (flag)
			{
				BufferNowTime *= inverseSelfCenteredTimeDilation;
				BufferTimeLength *= inverseSelfCenteredTimeDilation;
			}
		}
		BufferNowScale = inverseSelfCenteredTimeDilation;
	}

	private void AddEvents()
	{
		if (!AddedEvents)
		{
			AddedEvents = true;
			if (IsPlayer && ActorComp.IsAutonomousProxy)
			{
				EventSystem.Instance.AddWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
				EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, OnBeHit);
				EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
				HasPlayerEvent = true;
			}
			EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnChangeMeshAnim);
			EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.TeleportOpenLoadingEnd, OnTeleportOpenLoadingEnd);
			EventSystem.Instance.AddWithTarget<bool>(((EntityComponent)this).Entity, EEventName.CharOnRoleDrown, OnCharRoleDown);
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.RequestClearMeshRotationBuffer, OnRequestClearMeshRotationBuffer);
			EventSystem.Instance.AddWithTarget<int, bool>(Handle, EEventName.OnPreSetActorHidden, OnPreSetActorHidden);
		}
	}

	private void RemoveEvents()
	{
		if (AddedEvents)
		{
			AddedEvents = false;
			if (HasPlayerEvent)
			{
				EventSystem.Instance.RemoveWithTarget<int, int, bool>(((EntityComponent)this).Entity, EEventName.CharUseSkill, OnUseSkill);
				EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, OnBeHit);
				EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnUnifiedMoveStateChanged);
			}
			EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim, OnChangeMeshAnim);
			EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.TeleportStartEntity, OnTeleportStart);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.TeleportOpenLoadingEnd, OnTeleportOpenLoadingEnd);
			EventSystem.Instance.RemoveWithTarget<bool>(((EntityComponent)this).Entity, EEventName.CharOnRoleDrown, OnCharRoleDown);
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.RequestClearMeshRotationBuffer, OnRequestClearMeshRotationBuffer);
			EventSystem.Instance.RemoveWithTarget<int, bool>(Handle, EEventName.OnPreSetActorHidden, OnPreSetActorHidden);
		}
	}

	protected override bool OnEnd()
	{
		RemovePlayerAISightTarget();
		if (ShowActorDisableAnimOptimizationCount > 0)
		{
			ShowActorDisableAnimOptimizationCount = 0;
			CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.ShowDelay);
		}
		AnimController.Instance.UnregisterUpdateAnimInfoEntity(((ObjectBase)((EntityComponent)this).Entity).Id);
		RemoveEvents();
		StopModelBuffer();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		StartAnimInstance();
		AnimController.Instance.RegisterUpdateAnimInfoEntity(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (IsLuosela)
		{
			TArray<UActorComponent> val = ((AActor)Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				USkeletalMeshComponent val3 = (USkeletalMeshComponent)(object)((val2 is USkeletalMeshComponent) ? val2 : null);
				if (((UnrealUObject)val3).GetName() == "WeaponCase0")
				{
					CacheWeaponCase0 = val3;
					break;
				}
			}
		}
		int pbDataId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetPbDataId();
		if (AnimController.Instance.ConsumeForceDisableAnimOptimization(pbDataId))
		{
			StartForceDisableAnimOptimization(EForceDisableAnimOptimization.Plot, enableAutoCancel: false);
		}
	}

	protected override void OnTick(float delta)
	{
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0313: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_035b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		base.OnTick(delta);
		FTransform socketTransform;
		if (IsDengDengDoll)
		{
			CharacterActorComponent? actorComp = ActorComp;
			if (actorComp == null || !actorComp.ActorScaleProxy.Equals(Vector.OneVectorProxy, 9.999999747378752E-05))
			{
				Log instance = Log.Instance;
				(string, object) reference = ("Scale", ActorComp?.ActorScaleProxy);
				instance.Warn((ELogModule)86, (ELogAuthor)6, "DengDengDoll Log1", new ReadOnlySpan<(string, object)>(in reference));
			}
			Vector tmpDirect = TmpDirect;
			socketTransform = ((USceneComponent)Mesh).GetSocketTransform(CharacterNameDefines.Instance.ROOT, (ERelativeTransformSpace)0);
			FVector scale3D = socketTransform.GetScale3D();
			tmpDirect.FromUeVector(ref scale3D);
			if (!TmpDirect.Equals(Vector.OneVectorProxy, 9.999999747378752E-05))
			{
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "DengDengDoll Log2", new ReadOnlySpan<(string, object)>(("Root", (object)TmpDirect)));
			}
			Vector tmpDirect2 = TmpDirect;
			socketTransform = ((USceneComponent)Mesh).GetSocketTransform(DengDengBoneName, (ERelativeTransformSpace)0);
			scale3D = socketTransform.GetScale3D();
			tmpDirect2.FromUeVector(ref scale3D);
			if (!TmpDirect.Equals(CacheDengDengBone, 9.999999747378752E-05))
			{
				CacheDengDengBone.DeepCopy(TmpDirect);
				Log.Instance.Warn((ELogModule)86, (ELogAuthor)6, "DengDengDoll Log3", new ReadOnlySpan<(string, object)>(("DD_Bip001Pelvis", (object)TmpDirect)));
			}
		}
		if (IsLuosela && CacheWeaponCase0 != null && LuoselaLogCount < 10)
		{
			USkeletalMeshComponent cacheWeaponCase = CacheWeaponCase0;
			Vector tmpDirect3 = TmpDirect;
			socketTransform = ((USceneComponent)cacheWeaponCase).GetSocketTransform(CharacterNameDefines.Instance.ROOT, (ERelativeTransformSpace)0);
			FVector scale3D = socketTransform.GetScale3D();
			tmpDirect3.FromUeVector(ref scale3D);
			if (TmpDirect.X < 0.999 || TmpDirect.Y < 0.999 || TmpDirect.Z < 0.999)
			{
				LuoselaLogCount++;
				USceneComponent attachParent = ((USceneComponent)cacheWeaponCase).GetAttachParent();
				FName attachSocketName = ((USceneComponent)cacheWeaponCase).GetAttachSocketName();
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray9<(string, object)> buffer = default;
				buffer[0] = ("RootScale", TmpDirect);
				buffer[1] = ("WeaponCase0_World", ((USceneComponent)cacheWeaponCase).K2_GetComponentScale());
				buffer[2] = ("WeaponCase0_Local", ((USceneComponent)cacheWeaponCase).RelativeScale3D);
				buffer[3] = ("AttachTarget", ((attachParent != null) ? ((UnrealUObject)attachParent).GetName() : null) ?? "None");
				buffer[4] = ("AttachSocket", ((object)attachSocketName/*cast due to constrained. prefix*/).ToString());
				ref(string, object) reference2 = ref buffer[5];
				Nullable val;
				if (attachParent == null)
				{
					val = null;
				}
				else
				{
					socketTransform = attachParent.GetSocketTransform(attachSocketName, (ERelativeTransformSpace)0);
					val = socketTransform.GetScale3D();
				}
				reference2 = ("AttachSocketBone_World", val);
				ref(string, object) reference3 = ref buffer[6];
				Nullable val2;
				if (attachParent == null)
				{
					val2 = null;
				}
				else
				{
					socketTransform = attachParent.GetSocketTransform(attachSocketName, (ERelativeTransformSpace)2);
					val2 = socketTransform.GetScale3D();
				}
				reference3 = ("AttachSocketBone_Local", val2);
				buffer[7] = ("AttachTargetScale", (attachParent != null) ? new Nullable(attachParent.K2_GetComponentScale()) : ((Nullable)null));
				ref(string, object) reference4 = ref buffer[8];
				UAnimInstance animInstance = cacheWeaponCase.GetAnimInstance();
				reference4 = ("AllAnimsDebugText", (animInstance != null) ? animInstance.GetMainAnimsDebugText() : null);
				instance2.Warn((ELogModule)86, (ELogAuthor)6, "Luosela WeaponCase0 形变调查", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (ShowActorDisableAnimOptimizationCount > 0)
		{
			ShowActorDisableAnimOptimizationCount--;
			if (ShowActorDisableAnimOptimizationCount <= 0)
			{
				CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.ShowDelay);
			}
		}
		SetMeshAnimInstanceLOD();
		ResetTemporaryHidden();
		UpdateHeadRotation(delta);
		CalculateCurrentSlope();
		if (IsPlayer)
		{
			BattleIdleEndTimeInternal -= delta;
			if (BattleIdleEndTime > 0f && ActorComp.InputDirectProxy.SizeSquared2D() > 1E-08)
			{
				BattleIdleEndTimeInternal = 0f;
			}
			UpdateWalkRunMix(delta);
			RefreshPerformancePosition();
			if (IsPlayer)
			{
				OnMovingElevator = GamePlayElevatorComponent.IsCharacterOnMovingElevator(((EntityComponent)this).Entity);
				Mesh.KuroLodMask = (OnMovingElevator ? (2 | CreatureModel.Instance.KuroLodMask) : CreatureModel.Instance.KuroLodMask);
			}
		}
	}

	protected override void OnForceAfterTick(float delta)
	{
		UpdateModelBuffer(delta);
	}

	protected override void OnEnable()
	{
		if (Mesh != null)
		{
			Mesh.bBanMontage = false;
		}
		base.OnEnable();
	}

	protected override void OnDisable(string reason)
	{
		if (Mesh != null)
		{
			Mesh.bBanMontage = true;
		}
		if (HiddenCount >= 0)
		{
			ActorComp.EnableActor(TemporaryHiddenHandle.Value);
			Log.Instance.Info((ELogModule)29, (ELogAuthor)58, "人物上场隐藏一帧 【组件Disable 隐藏结束】", new ReadOnlySpan<(string, object)>(("Entity", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
		HiddenCount = -1;
		CommonNpcPerformComponent component = ((EntityComponent)this).Entity.GetComponent<CommonNpcPerformComponent>();
		if (component != null && component.AnyIdleLoopMontagePlaying)
		{
			base.OnDisable(reason);
			return;
		}
		UAnimInstance? mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal != null && ((UnrealObject)mainAnimInstanceInternal).IsValid())
		{
			MainAnimInstanceInternal.Montage_Stop(0f, (UAnimMontage)null);
			Handle.AddHoldEntity("CharacterAnimationComponent.OnDisable");
			if (TickProcessId == 0)
			{
				TickProcessId = TickProcessSystem.Instance.RegisterOnceTickProcess((ETickingGroup)5, true, (Action<float>)OnPostEndAnimNotify);
			}
		}
		SightDirect.DeepCopy(Vector.RightVectorProxy);
		SightDirect2.DeepCopy(Vector.RightVectorProxy);
		PendingSightSnap = false;
		base.OnDisable(reason);
	}

	public void OnPostEndAnimNotify(float delta)
	{
		TickProcessId = 0;
		if (Handle != null)
		{
			Handle.RemoveHoldEntity("CharacterAnimationComponent.OnDisable");
		}
		if (!((EntityComponent)this).Active)
		{
			UAnimInstance? mainAnimInstance = MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.ClearMontage();
			}
			UKuroAnimLibrary.EndAnimNotifyStates(MainAnimInstanceInternal);
			if (Mesh != null)
			{
				Mesh.bBanMontage = false;
			}
			ConsumeRootMotion();
		}
	}

	public void EndAnimNotifyStates(float delta)
	{
		UKuroAnimLibrary.EndAnimNotifyStates(MainAnimInstanceInternal);
	}

	private void SetMeshAnimInstanceLOD()
	{
		int num = (Info.Instance.IsPcPlatform() ? 3000 : 1500);
		if (CacheKuroAnimInstanceLod == 0)
		{
			Entity entity = ((EntityComponent)this).Entity;
			if (entity != null && entity.DistanceWithCamera >= (float)num)
			{
				Mesh.KuroAnimInstanceLod = 1;
				return;
			}
		}
		if (CacheKuroAnimInstanceLod == 1)
		{
			Entity entity2 = ((EntityComponent)this).Entity;
			if (entity2 != null && entity2.DistanceWithCamera < (float)num)
			{
				Mesh.KuroAnimInstanceLod = 0;
			}
		}
	}

	public void SetBlendSpaceLookAt(bool bEnable)
	{
		EnableBlendSpaceLookAtInner = bEnable;
		LookAtBlendSpaceVector2D.X = MathUtils.Instance.Clamp(90.0 - SightDirect.HeadingAngle() * 57.295780181884766, (double)limitBlendSpaceX[0], (double)limitBlendSpaceX[1]);
		LookAtBlendSpaceVector2D.Y = MathUtils.Instance.Clamp((float)Math.Asin(SightDirect.Z) * 57.29578f, (float)limitBlendSpaceY[0], (float)limitBlendSpaceY[1]);
	}

	public void EnterBattleIdle(int? number = null)
	{
		BattleIdleEndTimeInternal = number ?? 5000;
	}

	public float OnJump()
	{
		if (MainAnimInstanceInternal is IBPI_Animation_C iBPI_Animation_C)
		{
			float Speed = 0f;
			iBPI_Animation_C.InterfaceJumpPressed(ref Speed);
			return Speed;
		}
		return 0f;
	}

	public void SimulateJump(float speed)
	{
		(MainAnimInstanceInternal as IBPI_Animation_C).InterfaceSimulateJump(speed);
	}

	public bool AnimCanTurn()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (MainAnimInstanceInternal.HasKuroRootMotionAnim())
		{
			return MainAnimInstanceInternal.GetCurveValue(CharacterNameDefines.Instance.ROOT_ROTATABLE) >= 0.5f;
		}
		return true;
	}

	public void ClimbDash()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)MainAnimInstanceInternal, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			(MainAnimInstanceInternal as ABP_BaseRole_C).ClimbDash();
		}
	}

	public void MontageSetPosition(float position)
	{
		if (MainAnimInstanceInternal != null)
		{
			MainAnimInstanceInternal.Montage_SetPosition(MainAnimInstanceInternal.GetCurrentActiveMontage(), position);
		}
	}

	public float MontageGetPosition()
	{
		if (MainAnimInstanceInternal != null)
		{
			return MainAnimInstanceInternal.Montage_GetPosition(MainAnimInstanceInternal.GetCurrentActiveMontage());
		}
		return 0f;
	}

	public void AddModelQuat(Quat quat, bool lockCenter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.AddModelQuat(quat.ToUeQuat(), lockCenter);
			return;
		}
		Quat rotation = BufferShowTransform.GetRotation();
		quat.Multiply(rotation, TmpQuat);
		BufferShowTransform.SetRotation((IQuat)(object)TmpQuat);
		if (lockCenter)
		{
			quat.RotateVector(BufferShowTransform.GetLocation(), TmpDirect);
			BufferShowTransform.SetLocation((IVector)(object)TmpDirect);
		}
		if (!(BufferNowTime < BufferTimeLength))
		{
			USkeletalMeshComponent? mesh = Mesh;
			FTransformDouble val = BufferShowTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public void AddModelLocation(Vector offset)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.AddModelLocation(offset.ToUeVectorOld());
			return;
		}
		MeshLocationOffset.AdditionEqual(offset);
		offset.Addition(BufferShowTransform.GetLocation(), TmpDirect);
		BufferShowTransform.SetLocation((IVector)(object)TmpDirect);
		if (!(BufferNowTime < BufferTimeLength))
		{
			USkeletalMeshComponent? mesh = Mesh;
			FTransformDouble val = BufferShowTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public void SetOriginLocation(Vector location)
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		if (location.X != 0.0 || location.Y != 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)Actor).GetName());
			buffer[1] = ("Loc", location);
			instance.Error((ELogModule)29, (ELogAuthor)6, "Animation.SetOriginLocation LocationError", (ReadOnlySpan<(string, object)>)buffer);
			location.Set(0.0, 0.0, (double)(0f - ActorComp.ScaledHalfHeight));
		}
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.SetOriginLocation(location.ToUeVectorOld());
			if (AnimationComp.BufferNowTime >= AnimationComp.BufferTimeLength)
			{
				Transform tmpTransform = TmpTransform;
				FTransformDouble val = ((USceneComponent)Mesh).D_GetRelativeTransform();
				tmpTransform.FromUeTransform(ref val);
				if (TmpTransform.GetLocation().X != 0.0 || TmpTransform.GetLocation().Y != 0.0)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("Actor", ((UnrealUObject)Actor).GetName());
					buffer2[1] = ("Origin", TmpTransform);
					instance2.Error((ELogModule)29, (ELogAuthor)6, "Animation.SetOriginLocation OriginTransError", (ReadOnlySpan<(string, object)>)buffer2);
					TmpDirect.Set(0.0, 0.0, (double)(0f - ActorComp.ScaledHalfHeight));
					TmpTransform.SetLocation((IVector)(object)TmpDirect);
					Rotator val2 = Rotator.Create();
					val2.Set(0f, -90f, 0f);
					TmpTransform.SetRotation((IQuat)(object)val2.Quaternion((Quat)null));
					TmpTransform.SetScale3D((IVector)(object)Vector.OneVectorProxy);
					USkeletalMeshComponent? mesh = Mesh;
					val = TmpTransform.ToUeTransform();
					((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
				}
			}
		}
		else
		{
			location.Division(BufferOriginTransform.GetLocation(), TmpDirect);
			BufferOriginTransform.SetLocation((IVector)(object)location);
			BufferShowTransform.GetLocation().AdditionEqual(TmpDirect);
			if (!(BufferNowTime < BufferTimeLength))
			{
				USkeletalMeshComponent? mesh2 = Mesh;
				FTransformDouble val = BufferShowTransform.ToUeTransform();
				((USceneComponent)mesh2).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}

	public void ResetModelQuat()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.ResetModelQuat();
			return;
		}
		MeshLocationOffset.Addition(BufferOriginTransform.GetLocation(), TmpDirect);
		BufferShowTransform.SetLocation((IVector)(object)TmpDirect);
		BufferShowTransform.SetRotation((IQuat)(object)BufferOriginTransform.GetRotation());
		if (!(BufferNowTime < BufferTimeLength))
		{
			USkeletalMeshComponent? mesh = Mesh;
			FTransformDouble val = BufferShowTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public void ResetModelLocation()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.ResetModelLocation();
			return;
		}
		MeshLocationOffset.Reset();
		BufferShowTransform.SetLocation((IVector)(object)BufferOriginTransform.GetLocation());
		if (!(BufferNowTime < BufferTimeLength))
		{
			USkeletalMeshComponent? mesh = Mesh;
			FTransformDouble val = BufferShowTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public bool CheckAndResetModel()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Unknown result type (might be due to invalid IL or missing references)
		Transform tmpTransform = TmpTransform;
		FTransformDouble val = ((USceneComponent)Mesh).D_GetRelativeTransform();
		tmpTransform.FromUeTransform(ref val);
		Vector location = BufferOriginTransform.GetLocation();
		if (location.X != 0.0 || location.Y != 0.0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Actor", ((UnrealUObject)Actor).GetName());
			buffer[1] = ("location", location);
			instance.Error((ELogModule)29, (ELogAuthor)6, "Animation.CheckAndResetModel Origin Error", (ReadOnlySpan<(string, object)>)buffer);
			location.X = 0.0;
			location.Y = 0.0;
			BufferOriginTransform.SetLocation((IVector)(object)location);
		}
		int num;
		if (TmpTransform.GetLocation().Equals(BufferOriginTransform.GetLocation(), 0.10000000149011612))
		{
			num = (TmpTransform.GetRotation().Equals(BufferOriginTransform.GetRotation(), 0.01f) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0216;
			}
		}
		else
		{
			num = 0;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("Actor", ((UnrealUObject)Actor).GetName());
		buffer2[1] = ("Current", TmpTransform);
		buffer2[2] = ("NowTime", Info.Instance.EnableForceTick ? BufferNowTime : AnimationComp.BufferNowTime);
		buffer2[3] = ("TimeLength", Info.Instance.EnableForceTick ? BufferTimeLength : AnimationComp.BufferTimeLength);
		instance2.Warn((ELogModule)29, (ELogAuthor)6, "Animation.CheckAndResetModel", (ReadOnlySpan<(string, object)>)buffer2);
		USkeletalMeshComponent? mesh = Mesh;
		val = BufferOriginTransform.ToUeTransform();
		((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		goto IL_0216;
		IL_0216:
		return (byte)num != 0;
	}

	private void GetTransformOffsetInWorld(FTransformDouble child, BaseActorComponent parent, Transform out_)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.D_GetTransformOffsetInWorld(child, parent.ActorTransform, false);
			out_.SetLocation((IVector)(object)BufferShowTransform.GetLocation());
			out_.SetRotation((IQuat)(object)BufferShowTransform.GetRotation());
			out_.SetScale3D((IVector)(object)BufferShowTransform.GetScale3D());
			return;
		}
		Vector tmpDirect = TmpDirect;
		FVectorDouble location = child.GetLocation();
		tmpDirect.FromUeVector(ref location);
		TmpDirect.SubtractionEqual(parent.ActorLocationProxy);
		out_.SetLocation((IVector)(object)TmpDirect);
		Vector tmpDirect2 = TmpDirect;
		FVector scale3D = child.GetScale3D();
		tmpDirect2.FromUeVector(ref scale3D);
		TmpDirect.SubtractionEqual(parent.ActorScaleProxy);
		out_.SetScale3D((IVector)(object)TmpDirect);
		TmpQuat.FromUeQuat(child.GetRotation());
		parent.ActorQuatProxy.Inverse(TmpQuat2);
		TmpQuat2.Multiply(TmpQuat, TmpQuat);
		out_.SetRotation((IQuat)(object)TmpQuat);
	}

	public void SetTransformWithModelBuffer(FTransformDouble newTransform, float timeLength, ESetRotationPriority? priority = null, bool sweep = true)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent? mesh = Mesh;
		if (((mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null) == null || (!Info.Instance.EnableForceTick && AnimationComp == null))
		{
			ActorComp.SetActorTransform(newTransform, "移动表现优化，Mesh缓动", sweep, priority);
			return;
		}
		if (timeLength < 10f)
		{
			ActorComp.SetActorTransform(newTransform, "移动表现优化，Mesh缓动.没有缓动", sweep: true, priority);
			StopModelBuffer();
			return;
		}
		if (!(Math.Abs(timeLength) < 60000f))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("timeLength", timeLength);
			instance.Error((ELogModule)86, (ELogAuthor)6, "ModelBuffer Time is Too Long", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!Info.Instance.EnableForceTick)
		{
			AnimationComp.BufferNowTime = 0f;
			AnimationComp.BufferTimeLength = timeLength / 1000f;
			UKuroCharacterAnimationComponent? animationComp = AnimationComp;
			if (animationComp != null)
			{
				((UActorComponent)animationComp).SetComponentTickEnabled(true);
			}
		}
		else
		{
			BufferNowTime = 0f;
			BufferTimeLength = timeLength;
		}
		BufferNowScale = GetInverseSelfCenteredTimeDilation();
		FTransformDouble child = ((USceneComponent)Mesh).D_K2_GetComponentToWorld();
		ActorComp.SetActorTransformExceptMesh(newTransform, "移动表现优化，Mesh缓动", sweep, priority);
		GetTransformOffsetInWorld(child, ActorComp, BufferModelTransform);
		BufferLocation = !BufferModelTransform.GetLocation().Equals(BufferShowTransform.GetLocation(), 10.0);
	}

	public void SetLocationAndRotatorWithModelBuffer(FVectorDouble newLocation, FRotator newRotator, float timeLength, string context, ESetRotationPriority priority = ESetRotationPriority.Anim, bool sweep = true)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent? mesh = Mesh;
		if (((mesh != null) ? ((USkinnedMeshComponent)mesh).SkeletalMesh : null) == null || (!Info.Instance.EnableForceTick && AnimationComp == null))
		{
			ActorComp.SetActorLocationAndRotation(newLocation, newRotator, context + "移动表现优化，Mesh缓动", sweep, priority);
			return;
		}
		if (timeLength < 10f)
		{
			ActorComp.SetActorLocationAndRotation(newLocation, newRotator, context + ".移动表现优化.Mesh缓动.没有缓动", sweep, priority);
			StopModelBuffer();
			return;
		}
		if (!(Math.Abs(timeLength) < 60000f))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("timeLength", timeLength);
			instance.Error((ELogModule)86, (ELogAuthor)6, "ModelBuffer Time is Too Long", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!Info.Instance.EnableForceTick)
		{
			if (AnimationComp != null)
			{
				AnimationComp.BufferNowTime = 0f;
				AnimationComp.BufferTimeLength = timeLength / 1000f;
				((UActorComponent)AnimationComp).SetComponentTickEnabled(true);
			}
		}
		else
		{
			BufferNowTime = 0f;
			BufferTimeLength = timeLength;
		}
		BufferNowScale = GetInverseSelfCenteredTimeDilation();
		FTransformDouble child = ((USceneComponent)Mesh).D_K2_GetComponentToWorld();
		ActorComp.SetActorLocationAndRotationExceptMesh(newLocation, newRotator, context + "移动表现优化，Mesh缓动", sweep, priority);
		GetTransformOffsetInWorld(child, ActorComp, BufferModelTransform);
		BufferLocation = !BufferModelTransform.GetLocation().Equals(BufferShowTransform.GetLocation(), 10.0);
	}

	public void SetLocationAndRotatorWithKeepingModelBuffer(FVectorDouble newLocation, FRotator newRotator, float timeLength, string context, ESetRotationPriority priority = ESetRotationPriority.Anim)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			RemainBufferTime = AnimationComp.BufferTimeLength - AnimationComp.BufferNowTime;
			LastRemainBufferFrame = Time.Instance.Frame;
			BufferNowTime = 0f;
			BufferTimeLength = timeLength / 1000f;
			if (RemainBufferTime > 0f)
			{
				BufferTimeLength += RemainBufferTime;
			}
		}
		else
		{
			BufferNowTime = 0f;
			BufferTimeLength = timeLength;
		}
		if (BufferTimeLength * 1000f < 10f || BufferTimeLength > 5f)
		{
			if (HasModelBuffer())
			{
				StopModelBuffer();
			}
			if (BufferTimeLength > 5f)
			{
				ActorComp.SetActorLocation(newLocation, context, sweep: false);
			}
			else
			{
				ActorComp.SetActorLocationNoTeleport(newLocation, context, sweep: false);
			}
			ActorComp.SetActorRotation(newRotator, context, sweep: true);
		}
		else
		{
			FTransformDouble child = ((USceneComponent)Mesh).D_K2_GetComponentToWorld();
			ActorComp.SetActorLocationAndRotationExceptMesh(newLocation, newRotator, context, sweep: false, priority);
			AnimationComp.BufferNowTime = 0f;
			AnimationComp.BufferTimeLength = BufferTimeLength;
			((UActorComponent)AnimationComp).SetComponentTickEnabled(true);
			GetTransformOffsetInWorld(child, ActorComp, BufferModelTransform);
			BufferLocation = !BufferModelTransform.GetLocation().Equals(BufferShowTransform.GetLocation(), 10.0);
		}
	}

	public void SetModelBuffer(FTransformDouble modelWorldTransform, float timeLength)
	{
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh == null)
		{
			return;
		}
		float inverseSelfCenteredTimeDilation = GetInverseSelfCenteredTimeDilation();
		if (timeLength < 10f)
		{
			StopModelBuffer();
			return;
		}
		if (!(Math.Abs(timeLength) < 60000f))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			CharacterActorComponent? actorComp = ActorComp;
			object item;
			if (actorComp == null)
			{
				item = null;
			}
			else
			{
				TsBaseCharacter actor = actorComp.Actor;
				item = ((actor != null) ? ((UnrealUObject)actor).GetName() : null);
			}
			reference = ("Actor", item);
			buffer[1] = ("timeLength", timeLength);
			instance.Error((ELogModule)86, (ELogAuthor)6, "ModelBuffer Time is Too Long", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		if (!Info.Instance.EnableForceTick)
		{
			if (LastRemainBufferFrame != Time.Instance.Frame)
			{
				RemainBufferTime = AnimationComp.BufferTimeLength - AnimationComp.BufferNowTime;
				LastRemainBufferFrame = Time.Instance.Frame;
			}
			AnimationComp.BufferNowTime = 0f;
			AnimationComp.BufferTimeLength = timeLength / 1000f;
			if (RemainBufferTime > 0f)
			{
				UKuroCharacterAnimationComponent? animationComp = AnimationComp;
				animationComp.BufferTimeLength += RemainBufferTime / BufferNowScale * inverseSelfCenteredTimeDilation * 0.75f;
			}
			UKuroCharacterAnimationComponent? animationComp2 = AnimationComp;
			if (animationComp2 != null)
			{
				((UActorComponent)animationComp2).SetComponentTickEnabled(true);
			}
		}
		else
		{
			BufferNowTime = 0f;
			BufferTimeLength = timeLength;
		}
		BufferNowScale = GetInverseSelfCenteredTimeDilation();
		((USceneComponent)Mesh).D_K2_SetWorldTransform(ref modelWorldTransform, false, ref WorldGlobal.SweepHitResult, true);
		((USceneComponent)Mesh).KuroRefreshCacheLocalTransform();
		GetTransformOffsetInWorld(modelWorldTransform, ActorComp, BufferModelTransform);
		BufferLocation = !BufferModelTransform.GetLocation().Equals(BufferShowTransform.GetLocation(), 10.0);
	}

	protected void UpdateModelBuffer(float delta)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		if (BufferNowTime < BufferTimeLength)
		{
			BufferNowTime = Math.Min(BufferNowTime + delta, BufferTimeLength);
			Transform tmpTransform = TmpTransform;
			FTransformDouble actorTransform = ActorComp.ActorTransform;
			tmpTransform.FromUeTransform(ref actorTransform);
			BufferShowTransform.ComposeTransforms(TmpTransform, TmpTransform2);
			float num = BufferNowTime / BufferTimeLength;
			ActorComp.ActorLocationProxy.Addition(BufferModelTransform.GetLocation(), TmpDirect);
			Vector.Lerp(TmpDirect, TmpTransform2.GetLocation(), (double)num, TmpDirect2);
			TmpTransform.SetLocation((IVector)(object)TmpDirect2);
			ActorComp.ActorScaleProxy.Addition(BufferModelTransform.GetScale3D(), TmpDirect);
			Vector.Lerp(TmpDirect, TmpTransform2.GetScale3D(), (double)num, TmpDirect2);
			TmpTransform.SetScale3D((IVector)(object)TmpDirect2);
			ActorComp.ActorQuatProxy.Multiply(BufferModelTransform.GetRotation(), TmpQuat);
			Quat.Slerp(TmpQuat, TmpTransform2.GetRotation(), num, TmpQuat2);
			TmpTransform.SetRotation((IQuat)(object)TmpQuat2);
			USkeletalMeshComponent? mesh = Mesh;
			actorTransform = TmpTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetWorldTransform(ref actorTransform, false, ref WorldGlobal.SweepHitResult, false);
			if ((double)BufferNowTime >= (double)BufferTimeLength - 0.0001)
			{
				BufferTimeLength = 0f;
				BufferLocation = false;
			}
		}
		else
		{
			BufferTimeLength = 0f;
			BufferLocation = false;
		}
	}

	public void StopModelBuffer()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (!Info.Instance.EnableForceTick)
		{
			UKuroCharacterAnimationComponent? animationComp = AnimationComp;
			if (animationComp != null)
			{
				animationComp.StopModelBuffer();
			}
			UKuroCharacterAnimationComponent? animationComp2 = AnimationComp;
			if (animationComp2 != null)
			{
				((UActorComponent)animationComp2).SetComponentTickEnabled(false);
			}
		}
		else if (BufferTimeLength > 0f)
		{
			BufferTimeLength = 0f;
			USkeletalMeshComponent? mesh = Mesh;
			FTransformDouble val = BufferShowTransform.ToUeTransform();
			((USceneComponent)mesh).D_K2_SetRelativeTransform(ref val, false, ref WorldGlobal.SweepHitResult, false);
		}
	}

	public bool HasModelBuffer()
	{
		if (Info.Instance.EnableForceTick)
		{
			return BufferTimeLength > 0f;
		}
		return AnimationComp.BufferTimeLength > 0f;
	}

	public bool HasLocationModelBuffer()
	{
		if (HasModelBuffer())
		{
			return BufferLocation;
		}
		return false;
	}

	public bool TryGetModelBufferLerpWorldRotation(Quat outStart, Quat outTarget)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh == null || ActorComp == null || !HasModelBuffer())
		{
			return false;
		}
		FTransformDouble val = ((USceneComponent)Mesh).D_K2_GetComponentToWorld();
		outStart.FromUeQuat(val.GetRotation());
		ActorComp.ActorQuatProxy.Multiply(BufferShowTransform.GetRotation(), outTarget);
		return true;
	}

	public void ClearModelBuffer()
	{
		if (!Info.Instance.EnableForceTick)
		{
			if (AnimationComp.BufferTimeLength > 0f)
			{
				AnimationComp.BufferTimeLength = 0f;
				UKuroCharacterAnimationComponent? animationComp = AnimationComp;
				if (animationComp != null)
				{
					((UActorComponent)animationComp).SetComponentTickEnabled(false);
				}
			}
		}
		else if (BufferTimeLength > 0f)
		{
			BufferTimeLength = 0f;
		}
	}

	public float GetWalkRunMix()
	{
		return WalkRunMix;
	}

	protected void UpdateWalkRunMix(float deltaTime)
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !((EntityComponent)tagComp).Valid || !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]))
		{
			WalkRunMix = 1f;
		}
		else
		{
			WalkRunMix += (GetSlopeScale() - WalkRunMix) * (1f - (float)Math.Pow(0.9950000047683716, deltaTime));
		}
	}

	protected float GetSlopeScale()
	{
		return MathUtils.Instance.Clamp(SlopeStepPeriodicCurve.GetFloatValue(DegMovementSlopeInternal) * SlopeStepSizeCurve.GetFloatValue(DegMovementSlopeInternal), 0.5f, 1f);
	}

	private void CalculateCurrentSlope()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (MoveComp == null || MoveComp.CharacterMovement == null)
		{
			return;
		}
		TEnumAsByte<EMovementMode> movementMode = MoveComp.CharacterMovement.MovementMode;
		if (movementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1) && movementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)2))
		{
			DegMovementSlopeInternal = 0f;
			MovementTerrainNormalInternal.FromUeVector(MoveComp.GravityUp);
			return;
		}
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		if (movementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1))
		{
			FFindFloorResult currentFloor = MoveComp.CharacterMovement.CurrentFloor;
			if (!currentFloor.bBlockingHit)
			{
				DegMovementSlopeInternal = 0f;
				MovementTerrainNormalInternal.FromUeVector(MoveComp.GravityUp);
				return;
			}
			FVector_NetQuantizeNormal impactNormal = currentFloor.HitResult.ImpactNormal;
			DegMovementSlopeInternal = -1f * (float)Math.Asin(MathUtils.Instance.DotProduct((IVector)(object)actorForwardProxy, (IVector)(object)impactNormal)) * 57.29578f;
			MovementTerrainNormalInternal.Set((double)impactNormal.X, (double)impactNormal.Y, (double)impactNormal.Z);
		}
		else
		{
			if (Time.Instance.Frame - LastTickFrame != 1)
			{
				DegMovementSlopeInternal = 0f;
				MovementTerrainNormalInternal.FromUeVector(MoveComp.GravityUp);
				LastTickFrame = Time.Instance.Frame;
				LastLocation.FromUeVector(actorLocationProxy);
				return;
			}
			actorLocationProxy.Subtraction(LastLocation, TmpDirect);
			if (Math.Abs(TmpDirect.X) < 1E-08 && Math.Abs(TmpDirect.Y) < 1E-08)
			{
				DegMovementSlopeInternal = 0f;
				MovementTerrainNormalInternal.FromUeVector(MoveComp.GravityUp);
			}
			else
			{
				MoveComp.GravityUp.CrossProduct(TmpDirect, TmpDirect2);
				TmpDirect.CrossProduct(TmpDirect2, TmpDirect3);
				TmpDirect3.Normalize(9.99999993922529E-09);
				DegMovementSlopeInternal = -1f * (float)Math.Asin(actorForwardProxy.DotProduct(TmpDirect3)) * 57.29578f;
				MovementTerrainNormalInternal.FromUeVector(TmpDirect3);
			}
		}
		LastTickFrame = Time.Instance.Frame;
		LastLocation.FromUeVector(actorLocationProxy);
	}

	public void SetPlayerAISightTarget(Vector position)
	{
		ResetPlayerAISight();
		PlayerAISightPoint = position;
		SetSightTargetPoint(position);
	}

	public void SetPlayerAISightTarget(int entityId)
	{
		ResetPlayerAISight();
		PlayerAiSightItem = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityId);
		SetSightTargetItem(PlayerAiSightItem);
	}

	private void ResetPlayerAISight()
	{
		PlayerAiSightItem = null;
		SetSightTargetItem(null);
		PlayerAISightPoint = null;
		SetSightTargetPoint(null);
	}

	public void RemovePlayerAISightTarget()
	{
		ResetPlayerAISight();
		if (!EnableSightDirectInternal)
		{
			SightDirect.DeepCopy(Vector.RightVectorProxy);
			SightDirect2.DeepCopy(Vector.RightVectorProxy);
			SightDirectIsEqual = true;
		}
	}

	private void UpdateHeadRotation(float delta)
	{
		if ((!EnableSightDirectInternal && PlayerAiSightItem == null && PlayerAISightPoint == null) || IsSelfieSightActive)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && tagComp.HasTag(SIGHT_FOLLOW_CAMERA_TAG_ID))
		{
			TsBaseCharacter? actor = Actor;
			if (((actor != null) ? ((APawn)actor).GetController() : null) != null && Global.IsControlledCharacter((AActor)(object)Actor))
			{
				UpdateSightFollowCamera();
				return;
			}
		}
		if (IsPlayer)
		{
			if (ActorComp.IsAutonomousProxy)
			{
				if (UpdatePlayerHeadRotation(delta))
				{
					LerpSightDirect(delta);
				}
			}
			else
			{
				UpdateMovingRotation(TmpTargetSight);
				LerpSightDirect(delta);
			}
			return;
		}
		BasePerformComponent? performComp = PerformComp;
		if ((performComp == null || !performComp.IsInPlot) && PerformModel.Instance.HasSightTarget(((ObjectBase)((EntityComponent)this).Entity).Id))
		{
			UpdatePerformSightTarget(TmpTargetSight);
		}
		else if (GetSightTargetLocation(TmpDirect))
		{
			UpdateSightTargetRotation(TmpTargetSight);
		}
		else
		{
			UpdateAiRotation(TmpTargetSight);
		}
		LerpHeadBaseYaw(delta);
		LerpSightDirect(delta);
	}

	private bool UpdatePlayerHeadRotation(float delta)
	{
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Invalid comparison between Unknown and I4
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Invalid comparison between Unknown and I4
		if (PlotModel.Instance.IsInTemplate())
		{
			if (GetSightTargetItem() != null || SightTargetPoint != null)
			{
				UpdateSightTargetRotation(TmpTargetSight);
			}
			else
			{
				TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
			}
			return true;
		}
		Vector playerSightTarget = PerformModel.Instance.PlayerSightTarget;
		if (playerSightTarget != null)
		{
			SightTargetPoint = playerSightTarget;
			UpdateSightTargetRotation(TmpTargetSight);
			return true;
		}
		if (PlayerAiSightItem != null || PlayerAISightPoint != null)
		{
			UpdateSightTargetRotation(TmpTargetSight);
			return true;
		}
		if (!EnableSightDirectInternal)
		{
			return false;
		}
		if (!InputDistributeController.Instance.IsAllowHeadRotation())
		{
			SightDirect.DeepCopy(Vector.RightVectorProxy);
			SightDirect2.DeepCopy(Vector.RightVectorProxy);
			SightDirectIsEqual = true;
			return false;
		}
		if (PhotographController.Instance.IsOpenPhotograph())
		{
			if (PhotographController.Instance.IsPlayerLookAtCamera())
			{
				UpdateStaticRotation(TmpTargetSight);
			}
			else
			{
				NextWatchCameraTime = Time.Instance.WorldTime + 1000.0;
				TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
			}
			return true;
		}
		if (SightData != null)
		{
			UpdateSightCameraRotation(TmpTargetSight, SightData);
			return true;
		}
		if (IsEnableDirectlySight)
		{
			UpdateSightCameraDirectly(TmpTargetSight);
			return true;
		}
		CharacterDriveVehicleComponent? driveVehicleComp = DriveVehicleComp;
		if (driveVehicleComp != null && ((EntityComponent)driveVehicleComp).Valid)
		{
			Nullable vehicleType = DriveVehicleComp.VehicleType;
			if (vehicleType == (Nullable)0 || (int)vehicleType.GetValueOrDefault() == 1 || (int)vehicleType.GetValueOrDefault() == 3)
			{
				UpdateStaticRotation(TmpTargetSight);
				return true;
			}
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp != null && ((EntityComponent)tagComp).Valid)
		{
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.技能通用标识.大招"]))
			{
				SightDirect.DeepCopy(Vector.RightVectorProxy);
				SightDirect2.DeepCopy(Vector.RightVectorProxy);
				SightDirectIsEqual = true;
				return false;
			}
			if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.技能中"]) || TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]) || !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.面朝方向"]))
			{
				TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
				return true;
			}
		}
		if (BattleIdleEndTimeInternal > 0f || !MoveComp.CanResponseInput())
		{
			NextWatchCameraTime = Time.Instance.WorldTime + 3000.0;
			TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
			return true;
		}
		FindSightTargetItem();
		if (GetSightTargetItem() != null)
		{
			UpdateSightTargetRotation(TmpTargetSight);
			return true;
		}
		BaseTagComponent? tagComp2 = TagComp;
		if (tagComp2 != null && ((EntityComponent)tagComp2).Valid && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"]) && !TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
			return true;
		}
		if (MoveComp.HasMoveInput)
		{
			NextWatchCameraTime = Time.Instance.WorldTime + 1000.0;
			UpdateMovingRotation(TmpTargetSight);
			return true;
		}
		BaseTagComponent? tagComp3 = TagComp;
		if (tagComp3 != null && tagComp3.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.状态通用标识.待机注视"]))
		{
			UpdateStaticRotation(TmpTargetSight);
			return true;
		}
		TmpTargetSight.DeepCopy(ActorComp.ActorForwardProxy);
		return true;
	}

	public void SetDirectlySightEnableState(bool bEnable, string reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("bEnable", bEnable);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)58, "设置角色头部注释，是否直接跟随(没有插值)1", (ReadOnlySpan<(string, object)>)buffer);
		IsEnableDirectlySight = bEnable;
	}

	public void SnapSightToTarget()
	{
		PendingSightSnap = true;
		if (Mesh != null)
		{
			UpdateHeadRotation(0f);
		}
	}

	public bool IsSightDirectReachTarget(float toleranceDegree = 0f)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (toleranceDegree <= 0f)
		{
			if (SightDirectIsEqual)
			{
				return TmpTargetSight.Equals(SightDirect, 9.999999747378752E-05);
			}
			return false;
		}
		return MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(SightDirect), Vector.op_Implicit(TmpTargetSight)) <= (double)toleranceDegree;
	}

	public void SetSightBoneLimit(float yawMin, float yawMax, float pitchMin, float pitchMax, float assistLimit, FVector sightDirectInSightBone, FVector upAxisInSightBone)
	{
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("yawMin", yawMin);
		buffer[1] = ("yawMax", yawMax);
		buffer[2] = ("pitchMin", pitchMin);
		buffer[3] = ("pitchMax", pitchMax);
		instance.Info((ELogModule)29, (ELogAuthor)58, "设置角色头部注视，有效角度范围", (ReadOnlySpan<(string, object)>)buffer);
		if (yawMax < yawMin || pitchMax < pitchMin)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("yawMin", yawMin);
			buffer2[1] = ("yawMax", yawMax);
			buffer2[2] = ("pitchMin", pitchMin);
			buffer2[3] = ("pitchMax", pitchMax);
			instance2.Error((ELogModule)29, (ELogAuthor)58, "Invalid SetSightBoneLimit", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else if (UKuroStaticLibrary.IsObjectClassByName((UObject)(object)MainAnimInstanceInternal, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			(MainAnimInstanceInternal as ABP_BaseRole_C).SetSightLockConfig(yawMin, yawMax, pitchMin, pitchMax, assistLimit, sightDirectInSightBone, upAxisInSightBone);
		}
	}

	public SightLockData? GetSightLockData()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		UAnimInstance mainAnimInstanceInternal = MainAnimInstanceInternal;
		if (mainAnimInstanceInternal == null || !UKuroStaticLibrary.IsObjectClassByName((UObject)(object)mainAnimInstanceInternal, CharacterNameDefines.Instance.ABP_BASEROLE))
		{
			return null;
		}
		ABP_BaseRole_C aBP_BaseRole_C = mainAnimInstanceInternal as ABP_BaseRole_C;
		float[][] sightLimit = GetSightLimit();
		return new SightLockData(sightLimit[0], sightLimit[1], new float[2] { aBP_BaseRole_C.SightLockPitchMin, aBP_BaseRole_C.SightLockPitchMax }, new float[2] { aBP_BaseRole_C.SightLockYawMin, aBP_BaseRole_C.SightLockYawMax }, aBP_BaseRole_C.SightLockAssitLimit, new FVector(aBP_BaseRole_C.SightDirectInSightBone.X, aBP_BaseRole_C.SightDirectInSightBone.Y, aBP_BaseRole_C.SightDirectInSightBone.Z), new FVector(aBP_BaseRole_C.UpAxisInSightBone.X, aBP_BaseRole_C.UpAxisInSightBone.Y, aBP_BaseRole_C.UpAxisInSightBone.Z));
	}

	public void RestoreSightBoneLimit()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SetSightBoneLimit(-23f, 23f, -10f, 13f, 5f, SightDirectInSightBone, UpAxisInSightBone);
	}

	private void LerpSightDirect(float delta)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		TmpDirect.FromUeVector(TmpTargetSight);
		TmpQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
		TmpQuat.Inverse(TmpQuat);
		TmpDirect2.FromUeVector(TmpTargetSight);
		TmpQuat.RotateVector(TmpTargetSight, TmpTargetSight);
		if (IsEnableDirectlySight)
		{
			SightDirect.DeepCopy(TmpTargetSight);
			PendingSightSnap = false;
			return;
		}
		ClampSightDirect(TmpTargetSight, TmpTargetSight);
		if (PendingSightSnap)
		{
			PendingSightSnap = false;
			SightDirect.DeepCopy(TmpTargetSight);
			SightDirect2.DeepCopy(TmpTargetSight);
			SightDirectIsEqual = true;
		}
		else
		{
			if (SightDirectIsEqual && TmpTargetSight.Equals(SightDirect, 9.999999747378752E-05))
			{
				return;
			}
			BaseAnimationComponent.LerpDirect2dByMaxAngle(SightDirect2, TmpTargetSight, delta * TurnSpeedInternal, SightDirect2, NoLimitForXAngle);
			BaseAnimationComponent.LerpVector2dByAlpha(SightDirect, SightDirect2, 1f - (float)Math.Pow(TurnRatioInternal, delta * 0.001f), SightDirect, NoLimitForXAngle);
			SightDirectIsEqual = SightDirect.Equals(SightDirect2, 9.999999747378752E-05);
		}
		if (SightDirect.ContainsNaN())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray10<(string, object)> buffer = default;
			buffer[0] = ("DegMovementSlopeInternal", DegMovementSlopeInternal);
			buffer[1] = ("BeforeRotate", TmpDirect);
			buffer[2] = ("BeforeClamp", TmpDirect2);
			buffer[3] = ("TargetDirect", TmpTargetSight);
			buffer[4] = ("SightDirect", SightDirect);
			buffer[5] = ("SightDirect2", SightDirect2);
			buffer[6] = ("quatInverse", TmpQuat);
			buffer[7] = ("IsPlayer", IsPlayer);
			buffer[8] = ("CanResponseInput", MoveComp.CanResponseInput());
			buffer[9] = ("Delta", delta);
			instance.Error((ELogModule)29, (ELogAuthor)6, "UpdateHeadRotation Contains Nan.1", (ReadOnlySpan<(string, object)>)buffer);
			SightDirect.Set(0.0, 1.0, 0.0);
			SightDirect2.Set(0.0, 1.0, 0.0);
		}
		if (EnableBlendSpaceLookAt)
		{
			LookAtBlendSpaceVector2D.X = MathUtils.Instance.Clamp(90.0 - SightDirect.HeadingAngle() * 57.295780181884766, (double)limitBlendSpaceX[0], (double)limitBlendSpaceX[1]);
			LookAtBlendSpaceVector2D.Y = MathUtils.Instance.Clamp((float)Math.Asin(SightDirect.Z) * 57.29578f, (float)limitBlendSpaceY[0], (float)limitBlendSpaceY[1]);
		}
	}

	private void LerpHeadBaseYaw(float delta)
	{
		if (MathUtils.Instance.IsNearlyEqual((double)HeadBaseYawBuffer, (double)HeadBaseYaw, (double?)null))
		{
			HeadBaseYawBuffer = HeadBaseYaw;
		}
		else
		{
			HeadBaseYawBuffer = MathUtils.Instance.RotatorAxisInterpTo(HeadBaseYawBuffer, HeadBaseYaw, delta * 0.001f, 5f);
		}
	}

	private void UpdateAiRotation(Vector out_)
	{
		CharacterAiComponent? aiComp = AiComp;
		if (aiComp == null || !((EntityComponent)aiComp).Valid)
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
			return;
		}
		EntityHandle? currentTarget = AiComp.AiController.AiHateList.GetCurrentTarget();
		object obj;
		if (currentTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
			return;
		}
		characterActorComponent.ActorLocationProxy.Subtraction(ActorComp.ActorLocationProxy, TmpDirect);
		Vector tmpDirect = TmpDirect;
		tmpDirect.Z += (double)(characterActorComponent.ScaledHalfHeight - ActorComp.ScaledHalfHeight);
		if (TmpDirect.IsNearlyZero(9.999999747378752E-05))
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
			return;
		}
		out_.DeepCopy(TmpDirect);
		SightFix(out_);
	}

	private void UpdatePerformSightTarget(Vector out_)
	{
		Vector sightTarget = PerformModel.Instance.GetSightTarget(((ObjectBase)((EntityComponent)this).Entity).Id);
		if (sightTarget != null)
		{
			sightTarget.Subtraction(ActorComp.GetWatchedPoint(), TmpDirect);
			if (TmpDirect.IsNearlyZero(9.999999747378752E-05))
			{
				out_.DeepCopy(ActorComp.ActorForwardProxy);
				return;
			}
			out_.DeepCopy(TmpDirect);
			SightFix(out_);
		}
		else
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
		}
	}

	private bool GetSightTargetLocation(Vector outVector)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (SightTargetPoint != null)
		{
			outVector.DeepCopy(SightTargetPoint);
			return true;
		}
		BaseActorComponent sightTargetItem = GetSightTargetItem();
		if (sightTargetItem != null)
		{
			outVector.DeepCopy(sightTargetItem.ActorLocationProxy);
			return true;
		}
		AActor sightTargetActor = GetSightTargetActor();
		if (sightTargetActor != null)
		{
			FVectorDouble val = sightTargetActor.D_K2_GetActorLocation();
			outVector.FromUeVector(ref val);
			return true;
		}
		return false;
	}

	private void UpdateSightTargetRotation(Vector outVector)
	{
		if (GetSightTargetLocation(TmpDirect))
		{
			TmpDirect.SubtractionEqual(ActorComp.ActorLocationProxy);
			if (GetSightTargetItem() is BaseCharacterComponent baseCharacterComponent)
			{
				Vector tmpDirect = TmpDirect;
				tmpDirect.Z += (double)(baseCharacterComponent.ScaledHalfHeight - ActorComp.ScaledHalfHeight);
			}
			else
			{
				Vector tmpDirect2 = TmpDirect;
				tmpDirect2.Z -= (double)ActorComp.ScaledHalfHeight;
			}
			if (TmpDirect.IsNearlyZero(9.999999747378752E-05))
			{
				outVector.DeepCopy(ActorComp.ActorForwardProxy);
				return;
			}
			outVector.DeepCopy(TmpDirect);
			SightFix(outVector);
		}
	}

	private void FindSightTargetItem()
	{
		if (!(Time.Instance.Now < NextFindSightTargetItemTime))
		{
			NextFindSightTargetItemTime = Time.Instance.Now + 1000.0;
			List<EntityHandle> list = new List<EntityHandle>();
			CreatureModel.Instance.GetEntitiesInRange(2000f, (EEntityTypeQuery)511, list);
			FindMaxPriorityActor(list);
		}
	}

	private void FindMaxPriorityActor(List<EntityHandle> handles)
	{
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		int num = 0;
		double num2 = 4000000.0;
		SetSightTargetItem(null);
		foreach (EntityHandle handle in handles)
		{
			WorldEntity? entity = handle.Entity;
			if (entity == null || !((Entity)entity).Active || ((ObjectBase)handle.Entity).Id == ((ObjectBase)((EntityComponent)this).Entity).Id)
			{
				continue;
			}
			BaseInfoComponent? baseInfo = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>().GetBaseInfo();
			int? num3 = ((baseInfo != null) ? baseInfo.FocusPriority : ((int?)null));
			if ((!num3.HasValue || num3.GetValueOrDefault() == 0) ? true : false)
			{
				continue;
			}
			BaseActorComponent component = ((Entity)handle.Entity).GetComponent<BaseActorComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				continue;
			}
			component.ActorLocationProxy.Subtraction(actorLocationProxy, TmpDirect);
			double num4 = TmpDirect.SizeSquared();
			if ((!(num < num3) || !(num4 < 4000000.0)) && (num != num3 || !(num4 < num2)))
			{
				continue;
			}
			int[][] array = priorityToMaxSquareDistance;
			foreach (int[] array2 in array)
			{
				if (num3 <= array2[0])
				{
					if (!(num4 > (double)array2[1]) && !(TmpDirect.DotProduct(ActorComp.ActorForwardProxy) / (double)(float)Math.Sqrt(num4) < 0.5))
					{
						num2 = num4;
						SetSightTargetItem(component);
					}
					break;
				}
			}
		}
	}

	protected void UpdateStaticRotation(Vector out_)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (NextWatchCameraTime < Time.Instance.WorldTime)
		{
			UpdateCameraFacingRotation(out_, Global.CharacterCameraManager.D_GetCameraLocation());
		}
		else
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
		}
	}

	private void UpdateCameraFacingRotation(Vector outVector, FVectorDouble cameraLocation)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		switch (CameraLocationState(cameraLocation))
		{
		case ECameraState.Forward:
		{
			CameraLocation.FromUeVector(ref cameraLocation);
			Vector socketLocation = SocketLocation;
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(CharacterNameDefines.Instance.BIP_001_HEAD);
			socketLocation.FromUeVector(ref val);
			CameraLocation.Subtraction(SocketLocation, outVector);
			if (outVector.IsNearlyZero(9.999999747378752E-05))
			{
				outVector.DeepCopy(ActorComp.ActorForwardProxy);
				break;
			}
			outVector.Normalize(9.99999993922529E-09);
			SightFix(outVector);
			break;
		}
		case ECameraState.BackWard:
		{
			FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
			outVector.FromUeVector(ref actorForwardVector);
			SightFix(outVector);
			break;
		}
		default:
			outVector.DeepCopy(ActorComp.ActorForwardProxy);
			break;
		}
	}

	private void UpdateMovingRotation(Vector out_)
	{
		float num = (float)Math.PI / 180f * DegMovementSlopeInternal;
		float num2 = (float)Math.Sin(num);
		float num3 = (float)Math.Cos(num);
		out_.X = ActorComp.InputDirectProxy.X * (double)num3;
		out_.Y = ActorComp.InputDirectProxy.Y * (double)num3;
		out_.Z = num2;
		if (MainAnimInstanceRole != null && MainAnimInstanceRole.WalkRunMix < 0.5f)
		{
			out_.Z = 0f - Math.Abs(num2);
		}
		if (out_.IsNearlyZero(9.999999747378752E-05))
		{
			out_.DeepCopy(ActorComp.ActorForwardProxy);
		}
		else
		{
			SightFix(out_);
		}
	}

	private void UpdateSightCameraRotation(Vector outVector, SightCameraData sightData)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble cameraLocation = Global.CharacterCameraManager.D_GetCameraLocation();
		CameraLocation.FromUeVector(ref cameraLocation);
		Vector socketLocation = SocketLocation;
		FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(CharacterNameDefines.Instance.BIP_001_HEAD);
		socketLocation.FromUeVector(ref val);
		CameraLocation.Subtraction(SocketLocation, outVector);
		double num = outVector.Size();
		Vector actorForwardProxy = ActorComp.ActorForwardProxy;
		if (CameraModel.Instance.MainModel.CameraMode != ECustomCameraMode.LockOn)
		{
			outVector.DeepCopy(actorForwardProxy);
			return;
		}
		if ((sightData.SightMinDistance > 0f && num < (double)sightData.SightMinDistance) || (sightData.SightMaxDistance > 0f && num > (double)sightData.SightMaxDistance))
		{
			outVector.DeepCopy(actorForwardProxy);
			return;
		}
		double num2 = MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)outVector, (IVector)(object)Vector.UpVectorDouble);
		if (!MathUtils.Instance.IsAngleInRange(num2, (double)sightData.SightHorizontalAngleL, (double)sightData.SightHorizontalAngleR))
		{
			outVector.DeepCopy(actorForwardProxy);
			return;
		}
		actorForwardProxy.CrossProduct(Vector.UpVectorProxy, TmpDirect);
		double num3 = MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)actorForwardProxy, (IVector)(object)outVector, (IVector)(object)TmpDirect);
		if (!MathUtils.Instance.IsAngleInRange(num3, (double)sightData.SightVerticalAngleB, (double)sightData.SightVerticalAngleT))
		{
			outVector.DeepCopy(actorForwardProxy);
		}
		else
		{
			UpdateCameraFacingRotation(outVector, cameraLocation);
		}
	}

	private void UpdateSightCameraDirectly(Vector outVector)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
		outVector.FromUeVector(ref actorForwardVector);
		SightFix(outVector);
	}

	private void UpdateSightFollowCamera()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		USkeletalMeshComponent? mesh = Mesh;
		if (mesh != null && ((UnrealObject)mesh).IsValid() && characterCameraManager != null && ((UnrealObject)characterCameraManager).IsValid())
		{
			Vector tmpTargetSight = TmpTargetSight;
			FRotator cameraRotation = characterCameraManager.GetCameraRotation();
			FVectorDouble val = cameraRotation.VectorDouble();
			tmpTargetSight.FromUeVector(ref val);
			TmpQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
			SetSightFollowCameraDirection(TmpTargetSight, TmpQuat);
		}
	}

	protected bool SetSightFollowCameraDirection(Vector cameraForward, Quat meshWorldRotation)
	{
		if (cameraForward.ContainsNaN() || cameraForward.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		meshWorldRotation.Inverse(TmpQuat2);
		TmpQuat2.RotateVector(cameraForward, TmpTargetSight);
		if (TmpTargetSight.ContainsNaN() || !TmpTargetSight.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		SightDirect.DeepCopy(TmpTargetSight);
		SightDirect2.DeepCopy(SightDirect);
		SightDirectIsEqual = true;
		return true;
	}

	private bool UpdateSelfieSightRotation(Vector outVector)
	{
		if (!HasSelfieCameraWorldLocation)
		{
			return false;
		}
		CameraLocation.DeepCopy(SelfieCameraWorldLocation);
		SocketLocation.DeepCopy(SelfieHeadWorldLocation);
		CameraLocation.Subtraction(SocketLocation, outVector);
		if (outVector.ContainsNaN() || outVector.IsNearlyZero(9.999999747378752E-05))
		{
			return false;
		}
		outVector.Normalize(9.99999993922529E-09);
		SightFix(outVector);
		return !outVector.ContainsNaN();
	}

	public void EnableSelfieSight()
	{
		HasSelfieCameraWorldLocation = false;
		IsSelfieSightActive = true;
	}

	public void DisableSelfieSight()
	{
		HasSelfieCameraWorldLocation = false;
		IsSelfieSightActive = false;
	}

	public void SetSelfieCameraWorldLocation(Vector cameraWorldLocation)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (Mesh != null)
		{
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(CharacterNameDefines.Instance.BIP_001_HEAD);
			SelfieCameraWorldLocation.DeepCopy(cameraWorldLocation);
			SelfieHeadWorldLocation.FromUeVector(ref val);
			HasSelfieCameraWorldLocation = true;
		}
	}

	public void ClearSelfieCameraWorldLocation()
	{
		HasSelfieCameraWorldLocation = false;
	}

	public Vector GetSightDirectForLogicParams(out bool isSelfieSightActive)
	{
		isSelfieSightActive = IsSelfieSightActive;
		UpdateSelfieSightDirect();
		return SightDirect;
	}

	private void UpdateSelfieSightDirect()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (IsSelfieSightActive && Mesh != null && UpdateSelfieSightRotation(TmpTargetSight))
		{
			TmpQuat.FromUeQuat(((USceneComponent)Mesh).K2_GetComponentQuaternion());
			TmpQuat.Inverse(TmpQuat);
			TmpQuat.RotateVector(TmpTargetSight, TmpTargetSight);
			if (!TmpTargetSight.ContainsNaN())
			{
				SightDirect.DeepCopy(TmpTargetSight);
				SightDirect2.DeepCopy(TmpTargetSight);
				SightDirectIsEqual = true;
			}
		}
	}

	private ECameraState CameraLocationState(FVectorDouble cameraLocation)
	{
		CameraLocation.FromUeVector(ref cameraLocation);
		CameraLocation.SubtractionEqual(ActorComp.ActorLocationProxy);
		double num = MathUtils.Instance.DotProduct((IVector)(object)CameraLocation, (IVector)(object)ActorComp.ActorForwardProxy) / CameraLocation.Size();
		if (num > 0.30000001192092896)
		{
			return ECameraState.Forward;
		}
		if (num < -0.30000001192092896)
		{
			return ECameraState.BackWard;
		}
		return ECameraState.Disable;
	}

	public FTransformDouble GetMeshTransform()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return ((USceneComponent)((ACharacter)Actor).Mesh).D_K2_GetComponentToWorld();
	}

	public int GetRandomStandActionIndex()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)ActorComp.CreatureData.GetEntityType() != 0)
		{
			return 1;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(RoleId);
		if (roleDataById == null)
		{
			return 1;
		}
		RoleFavorData favorData = roleDataById.GetFavorData();
		if (favorData == null)
		{
			return 1;
		}
		int[] unlockActionIndexList = favorData.GetUnlockActionIndexList();
		if (unlockActionIndexList == null)
		{
			return 1;
		}
		int num = unlockActionIndexList.Length;
		if (num <= 1)
		{
			return 1;
		}
		int num2 = new Random().Next(0, num);
		if (num2 <= num - 1)
		{
			return unlockActionIndexList[num2];
		}
		return unlockActionIndexList[num - 1];
	}

	private void SightFix(Vector sightDirect)
	{
		if (SightFixQuat != null)
		{
			ActorComp.ActorQuatProxy.Inverse(TmpQuat);
			TmpQuat.RotateVector(sightDirect, sightDirect);
			SightFixQuat.RotateVector(sightDirect, sightDirect);
			ActorComp.ActorQuatProxy.RotateVector(sightDirect, sightDirect);
		}
	}

	public void HideBone(FName boneName, bool hide, bool sync = true)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		CombatLog instance = CombatLog.Instance;
		Entity entity = ((EntityComponent)this).Entity;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("boneName", boneName);
		buffer[1] = ("hide", hide);
		buffer[2] = ("sync", sync);
		instance.Info(CombatLog.EDebugModule.Animation, entity, "骨骼隐藏", buffer);
		if (((USkinnedMeshComponent)Mesh).IsBoneHiddenByName(boneName) != hide)
		{
			if (hide)
			{
				((USkinnedMeshComponent)Mesh).HideBoneByName(boneName, (EPhysBodyOp)0);
			}
			else
			{
				((USkinnedMeshComponent)Mesh).UnHideBoneByName(boneName);
			}
			WeaponComp?.HideWeaponsWhenHideBones(hide, boneName);
			if ((GameModeModel.Instance.IsMulti && ActorComp.IsAutonomousProxy) & sync)
			{
				BoneVisibleChangePush val = new BoneVisibleChangePush();
				val.BoneVisibleData = new BoneVisibleData();
				val.BoneVisibleData.BoneName = ((object)boneName/*cast due to constrained. prefix*/).ToString();
				val.BoneVisibleData.Visible = !hide;
				CombatNet.Instance.Send((EPushMessageId)21566, ((EntityComponent)this).Entity, (IMessage)(object)val);
			}
		}
	}

	[CombatListen(/*Could not decode attribute arguments.*/)]
	public static void BoneVisibleChangeNotify(Entity? entity, BoneVisibleChangeNotify data, CombatCommon? combatCommon = null)
	{
	}

	private void InitAnimOptimizationParams(bool bUseDistanceMap = true)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Expected I4, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Invalid comparison between Unknown and I4
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsMobilePlatform();
		FAnimUpdateRateParameters val = new FAnimUpdateRateParameters();
		int num = ((USkinnedMeshComponent)Mesh).LODInfo.Num();
		if (bUseDistanceMap)
		{
			val.bShouldUseDistanceMap = true;
			val.BaseVisibleDistanceThresholds.Empty(true);
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 500 : 800));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 1000 : 1500));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 1500 : 4000));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 2000 : 5000));
			val.BaseVisibleDistanceThresholds.Add((float)(flag ? 3000 : 8000));
		}
		else
		{
			val.bShouldUseLodMap = true;
			val.LODToFrameSkipMap.Empty(0);
			for (int i = 0; i < num; i++)
			{
				int num2 = (flag ? ((i >= 2) ? (i - 1) : 0) : ((i >= 2) ? (i - 1) : 0));
				val.LODToFrameSkipMap.Add(i, num2);
			}
		}
		val.BaseNonRenderedUpdateRate = (flag ? 15 : 8);
		val.MaxEvalRateForInterpolation = 8;
		TArray<UActorComponent> val2 = ((AActor)Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
		for (int j = 0; j < val2.Num(); j++)
		{
			UActorComponent val3 = val2.Get(j);
			USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
			if (val4 != null)
			{
				((USkinnedMeshComponent)val4).SetAnimUpdateRateParameters(ref val);
			}
		}
		EEntityType entityType = ActorComp.CreatureData.GetEntityType();
		switch ((int)entityType)
		{
		default:
			if ((int)entityType == 7)
			{
				DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)1;
			}
			else
			{
				DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
			}
			break;
		case 0:
			DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)0;
			break;
		case 2:
		{
			FollowShooterComponent component = ((EntityComponent)this).Entity.GetComponent<FollowShooterComponent>();
			bool flag2 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetSummonerId() != 0L || (component != null && ((EntityComponent)component).Valid);
			DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)(flag2 ? 1 : 3);
			break;
		}
		case 1:
			DefaultVisibilityBasedAnimTickOption = (EVisibilityBasedAnimTickOption)3;
			break;
		}
		RefreshAnimOptimization();
	}

	public void SetAnimParamsInFight(bool inFight)
	{
		RefreshAnimOptimization();
	}

	public void GetCameraPosition(Vector out_)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		switch (CameraPositionType)
		{
		case ECameraPositionType.CameraPosition:
			ActorComp.ActorQuatProxy.RotateVector(CameraPositionOffset, TmpDirect);
			ActorComp.ActorLocationProxy.Addition(TmpDirect, out_);
			break;
		case ECameraPositionType.HitCase:
		{
			FVectorDouble val = ((USceneComponent)Mesh).D_GetSocketLocation(HitCase);
			out_.FromUeVector(ref val);
			break;
		}
		default:
			ActorComp.ActorUpProxy.Multiply((double)(1f / 3f * ActorComp.HalfHeight), TmpDirect);
			ActorComp.ActorLocationProxy.Addition(TmpDirect, out_);
			break;
		}
	}

	public FTransformDouble GetCameraTransform()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		return CameraPositionType switch
		{
			ECameraPositionType.CameraPosition => ((USceneComponent)Mesh).D_GetSocketTransform(CameraPosition, (ERelativeTransformSpace)0), 
			ECameraPositionType.HitCase => ((USceneComponent)Mesh).D_GetSocketTransform(HitCase, (ERelativeTransformSpace)0), 
			_ => ActorComp.ActorTransform, 
		};
	}

	public void ConsumeRootMotion()
	{
		USkeletalMeshComponent? mesh = Mesh;
		if (mesh != null)
		{
			UAnimInstance animInstance = mesh.GetAnimInstance();
			if (animInstance != null)
			{
				animInstance.ConsumeExtractedRootMotion(1f);
			}
		}
		USkeletalMeshComponent? mesh2 = Mesh;
		TArray<UAnimInstance> val = ((mesh2 != null) ? mesh2.LinkedInstances : null);
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				val.Get(i).ConsumeExtractedRootMotion(1f);
			}
		}
	}

	protected void TagChanged(int tagId, bool tagExist)
	{
		if (PerformanceConditionParams == null)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < 3; i++)
		{
			if (PerformanceConditionParams.DisableTagIds[i].Contains(tagId))
			{
				if (tagExist)
				{
					PerformanceTagSet[i].Add(tagId);
				}
				else
				{
					PerformanceTagSet[i].Remove(tagId);
				}
				flag = true;
			}
		}
		if (flag)
		{
			RefreshPerformanceAnimBlueprint();
		}
	}

	protected void RefreshPerformancePosition()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !actorComp.IsRoleAndCtrlByMe || PerformanceConditionParams == null || MainAnimInstanceRole == null)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.动作状态.站立"]))
		{
			CharacterFloatingComponent? floatingComp = FloatingComp;
			if (floatingComp == null || !floatingComp.IsOnGround)
			{
				return;
			}
		}
		if (!LastRefreshPerformanceLocation.Equals(ActorComp.ActorLocationProxy, 9.999999747378752E-05))
		{
			NextRefreshPerformanceTime = Time.Instance.Now + 5000.0;
			LastRefreshPerformanceLocation.DeepCopy(ActorComp.ActorLocationProxy);
		}
		else
		{
			if (NextRefreshPerformanceTime > Time.Instance.Now)
			{
				return;
			}
			NextRefreshPerformanceTime = Time.Instance.Now + 5000.0;
			float z = MoveComp.CharacterMovement.CurrentFloor.HitResult.ImpactNormal.Z;
			float waterHeightAboveMe = ((EntityComponent)this).Entity.GetComponent<CharacterSwimComponent>().WaterHeightAboveMe;
			bool flag = false;
			float num = 0f;
			for (int i = 0; i < 3; i++)
			{
				bool flag2 = PerformanceConditionParams.Config.StandingNormalZ(i) < z && PerformanceConditionParams.Config.WaterHeight(i) > waterHeightAboveMe;
				if (flag2)
				{
					float num2 = PerformanceConditionParams.Config.Radius(i);
					if (num2 > num)
					{
						float num3 = Math.Min(num2, ActorComp.ScaledRadius * 2f);
						UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
						((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)Actor;
						actorTrace.Radius = num3;
						Vector tmpPos = TmpPos;
						Vector tmpPos2 = TmpPos2;
						ActorComp.ActorForwardProxy.Multiply((double)(num2 - num3), TmpDirect);
						ActorComp.ActorLocationProxy.Addition(TmpDirect, tmpPos);
						ActorComp.ActorLocationProxy.Subtraction(TmpDirect, tmpPos2);
						TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpPos);
						TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpPos2);
						if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "CharacterAnimationComponent_Performance", "CharacterAnimationComponent_Performance"))
						{
							flag2 = false;
						}
						else
						{
							ActorComp.ActorRightProxy.Multiply((double)(num2 - num3), TmpDirect);
							ActorComp.ActorLocationProxy.Addition(TmpDirect, tmpPos);
							ActorComp.ActorLocationProxy.Subtraction(TmpDirect, tmpPos2);
							TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpPos);
							TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)tmpPos2);
							if (TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "CharacterAnimationComponent_Performance", "CharacterAnimationComponent_Performance"))
							{
								flag2 = false;
							}
						}
					}
					if (flag2)
					{
						num = num2;
					}
				}
				if (flag2 != PerformancePositionValid[i])
				{
					PerformancePositionValid[i] = flag2;
					flag = true;
				}
			}
			if (flag)
			{
				RefreshPerformanceAnimBlueprint();
			}
		}
	}

	protected void RefreshPerformanceAnimBlueprint()
	{
		if (MainAnimInstanceRole == null)
		{
			return;
		}
		MainAnimInstanceRole.ValidPerformanceIndexes.Empty(true);
		for (int i = 0; i < 3; i++)
		{
			if (PerformancePositionValid[i] && PerformanceTagSet[i].Count == 0)
			{
				MainAnimInstanceRole.ValidPerformanceIndexes.Add(i);
			}
		}
	}

	public void EnablePerformanceAnim()
	{
		if (MainAnimInstanceRole != null)
		{
			MainAnimInstanceRole.bAllowManualPerformance = true;
		}
	}

	public void SetPerformanceIndex(int index, bool loop)
	{
		if (MainAnimInstanceRole != null)
		{
			MainAnimInstanceRole.AllowManualPerformanceIndex = index;
			MainAnimInstanceRole.bAllowManualPerformanceLoop = loop;
		}
	}

	public void DisablePerformanceAnim()
	{
		if (MainAnimInstanceRole != null)
		{
			MainAnimInstanceRole.bAllowManualPerformance = false;
			MainAnimInstanceRole.bAllowManualPerformanceLoop = false;
			MainAnimInstanceRole.bAllowPerformance = false;
			MainAnimInstanceRole.PerformanceCountDown = 25f + MathUtils.Instance.GetRandomFloatNumber(-5f, 5f);
		}
	}

	private void RecoverLogicParams()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		if (AnimLogicParamsSetter == null)
		{
			return;
		}
		UKuroAnimInstanceRole? mainAnimInstanceRole = MainAnimInstanceRole;
		UAbpLogicParams val = ((mainAnimInstanceRole != null) ? ((UKuroAnimInstanceChar)mainAnimInstanceRole).LogicParams : null);
		if (val != null)
		{
			AnimLogicParamsSetter animLogicParamsSetter = AnimLogicParamsSetter;
			val.InputDirectRef = animLogicParamsSetter.InputDirect.ToUeVectorOld();
			val.InputRotatorRef = animLogicParamsSetter.InputRotator.ToUeRotator();
			val.AccelerationRef = animLogicParamsSetter.Acceleration.ToUeVectorOld();
			val.IsMovingRef = animLogicParamsSetter.IsMoving;
			val.HasMoveInputRef = animLogicParamsSetter.HasMoveInput;
			val.SpeedRef = animLogicParamsSetter.Speed;
			val.IsJumpRef = animLogicParamsSetter.IsJump;
			val.GroundedTimeRef = animLogicParamsSetter.GroundedTime;
			val.IsFallingIntoWaterRef = animLogicParamsSetter.IsFallingIntoWater;
			val.JumpUpRateRef = animLogicParamsSetter.JumpUpRate;
			val.ForceExitStateStopRef = animLogicParamsSetter.ForceExitStateStop;
			CharacterClimbComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterClimbComponent>();
			if (component != null && ((EntityComponent)component).Valid)
			{
				val.ClimbInfoRef = component.GetClimbInfoNew();
				val.ClimbStateRef = component.GetClimbStateNew();
			}
			val.ClimbOnWallAngleRef = animLogicParamsSetter.ClimbOnWallAngle;
			val.SprintSwimOffsetRef = animLogicParamsSetter.SprintSwimOffset;
			val.SprintSwimOffsetLerpSpeedRef = animLogicParamsSetter.SprintSwimOffsetLerpSpeed;
			val.SlideForwardRef = animLogicParamsSetter.SlideForward.ToUeVectorOld();
			val.SlideSwitchThisFrameRef = animLogicParamsSetter.SlideSwitchThisFrame;
			val.SlideStandModeRef = animLogicParamsSetter.SlideStandMode;
			val.bIsInSplineMove = animLogicParamsSetter.IsInSplineMove;
			val.CharMoveStateRef = (ECharMoveStateType)(byte)animLogicParamsSetter.CharMoveState;
			val.CharPositionStateRef = (ECharPositionStateType)(byte)animLogicParamsSetter.CharPositionState;
			val.CharCameraStateRef = (ECharViewDirectionStateType)(byte)animLogicParamsSetter.CharCameraState;
			val.bSitDown = animLogicParamsSetter.SitDown;
			val.SitDownType = animLogicParamsSetter.SitDownType;
			val.SitDownDirect = animLogicParamsSetter.SitDownDirect;
			val.StandUpDirect = animLogicParamsSetter.StandUpDirect;
			val.LeftHandIKTargetCS = animLogicParamsSetter.LeftHandIkTarget.ToUeIkTarget();
			val.RightHandIKTargetCS = animLogicParamsSetter.RightHandIkTarget.ToUeIkTarget();
			val.RagQuitStateRef = animLogicParamsSetter.RagQuitState;
			val.IsDriver = animLogicParamsSetter.IsDriver;
			val.IsOnVehicle = animLogicParamsSetter.IsOnVehicle;
			val.IsOnVehicleWithOther = animLogicParamsSetter.IsOnVehicleWithOther;
			val.VehicleType = animLogicParamsSetter.VehicleType;
			val.IsLeavingVehicle = animLogicParamsSetter.IsLeavingVehicle;
			if (QuadrupedControl != null)
			{
				AnimController.Instance.UpdateQuadrupedAnimInfo(this, forceUpdate: true);
			}
		}
	}

	public UAnimInstance? GetAnimInstance()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.IsChangingMeshAnim)
		{
			USkeletalMeshComponent? mesh = Mesh;
			UAnimInstance val = ((mesh != null) ? mesh.GetLinkedAnimGraphInstanceByTag(CharacterNameDefines.Instance.ABP_BASE) : null);
			if (val == null)
			{
				USkeletalMeshComponent? mesh2 = Mesh;
				val = ((mesh2 != null) ? mesh2.GetAnimInstance() : null);
			}
			return val;
		}
		return MainAnimInstanceInternal;
	}

	private float GetInverseSelfCenteredTimeDilation()
	{
		return CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
	}

	public void SetSightCameraData(SightCameraData? data)
	{
		SightData = data;
	}

	public void SetHumanIkMode(KuroHumanIKMode mode)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (MainAnimInstanceRole != null)
		{
			MainAnimInstanceRole.IKMode = mode;
		}
	}

	public SightCameraData? GetSightCameraData()
	{
		return SightData;
	}

	private void InitAbpExtendConfig()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		InitExtendConfig = true;
		UAnimInstance? mainAnimInstance = MainAnimInstance;
		object obj;
		if (mainAnimInstance == null)
		{
			obj = null;
		}
		else
		{
			UClassStackOnlyPtr val = ((UnrealUObject)mainAnimInstance).GetClass();
			obj = val.GetPathName();
		}
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string text2 = ((text.Length >= 2) ? text.Substring(0, text.Length - 2) : text);
		if (!string.IsNullOrEmpty(text2))
		{
			IReadOnlyList<AbpExtendConfigCsv> configList = ConfigAbpExtendConfigCsvByAbp.GetConfigList(text2, true);
			if (configList != null && configList.Count > 0)
			{
				ExtendConfig = configList[0];
			}
		}
	}

	public Nullable GetExtendConfig()
	{
		if (!InitExtendConfig)
		{
			InitAbpExtendConfig();
		}
		return ExtendConfig;
	}

	public void SetExtraBlendSpaceFacingRotation(Rotator rotator)
	{
		ExtraBlendSpaceFacingRotator.DeepCopy(rotator);
	}

	public void ResetExtraBlendSpaceFacingRotation()
	{
		ExtraBlendSpaceFacingRotator.Reset();
	}

	public Rotator GetExtraBlendSpaceFacingRotation()
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(MonsterDefine.LevitationPitchTrackingTagId))
		{
			ResetExtraBlendSpaceFacingRotation();
		}
		return ExtraBlendSpaceFacingRotator;
	}

	public void SetQuadrupedControl(QuadrupedControlLogic? control)
	{
		if (QuadrupedControl != control)
		{
			QuadrupedControl = control;
			AnimController.Instance.UpdateQuadrupedAnimInfo(this, forceUpdate: true);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterAnimationComponent characterAnimationComponent = (CharacterAnimationComponent)(object)componentTemplate;
		if (characterAnimationComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterAnimationComponent.AiComp == null)
		{
			AiComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AiComp), "AiComp"))
		{
			return false;
		}
		if (characterAnimationComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterAnimationComponent.WeaponComp == null)
		{
			WeaponComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WeaponComp), "WeaponComp"))
		{
			return false;
		}
		if (characterAnimationComponent.PerformComp == null)
		{
			PerformComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformComp), "PerformComp"))
		{
			return false;
		}
		if (characterAnimationComponent.FloatingComp == null)
		{
			FloatingComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingComp), "FloatingComp"))
		{
			return false;
		}
		if (characterAnimationComponent.DriveVehicleComp == null)
		{
			DriveVehicleComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DriveVehicleComp), "DriveVehicleComp"))
		{
			return false;
		}
		if (characterAnimationComponent.AnimationComp == null)
		{
			AnimationComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimationComp), "AnimationComp"))
		{
			return false;
		}
		WalkRunMix = characterAnimationComponent.WalkRunMix;
		if (characterAnimationComponent.SlopeStepPeriodicCurve == null)
		{
			SlopeStepPeriodicCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlopeStepPeriodicCurve), "SlopeStepPeriodicCurve"))
		{
			return false;
		}
		if (characterAnimationComponent.SlopeStepSizeCurve == null)
		{
			SlopeStepSizeCurve = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SlopeStepSizeCurve), "SlopeStepSizeCurve"))
		{
			return false;
		}
		DegMovementSlopeInternal = characterAnimationComponent.DegMovementSlopeInternal;
		IkMeshOffsetInternal = characterAnimationComponent.IkMeshOffsetInternal;
		if (characterAnimationComponent.MovementTerrainNormalInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementTerrainNormalInternal), "MovementTerrainNormalInternal"))
		{
			return false;
		}
		NextFindSightTargetItemTime = characterAnimationComponent.NextFindSightTargetItemTime;
		if (characterAnimationComponent.TmpTargetSight != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTargetSight), "TmpTargetSight"))
		{
			return false;
		}
		if (characterAnimationComponent.PlayerAISightPoint == null)
		{
			PlayerAISightPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerAISightPoint), "PlayerAISightPoint"))
		{
			return false;
		}
		if (characterAnimationComponent.PlayerAiSightItem == null)
		{
			PlayerAiSightItem = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PlayerAiSightItem), "PlayerAiSightItem"))
		{
			return false;
		}
		if (characterAnimationComponent.SelfieCameraWorldLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfieCameraWorldLocation), "SelfieCameraWorldLocation"))
		{
			return false;
		}
		if (characterAnimationComponent.SelfieHeadWorldLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SelfieHeadWorldLocation), "SelfieHeadWorldLocation"))
		{
			return false;
		}
		HasSelfieCameraWorldLocation = characterAnimationComponent.HasSelfieCameraWorldLocation;
		IsSelfieSightActive = characterAnimationComponent.IsSelfieSightActive;
		if (characterAnimationComponent.SightFixQuat == null)
		{
			SightFixQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightFixQuat), "SightFixQuat"))
		{
			return false;
		}
		if (characterAnimationComponent.SightData == null)
		{
			SightData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightData), "SightData"))
		{
			return false;
		}
		IsEnableDirectlySight = characterAnimationComponent.IsEnableDirectlySight;
		PendingSightSnap = characterAnimationComponent.PendingSightSnap;
		EnableLowerBlend = characterAnimationComponent.EnableLowerBlend;
		EnableLeftArmBlend = characterAnimationComponent.EnableLeftArmBlend;
		EnableRightArmBlend = characterAnimationComponent.EnableRightArmBlend;
		if (characterAnimationComponent.TmpTransform != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTransform), "TmpTransform"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpTransform2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpTransform2), "TmpTransform2"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpQuat2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat2), "TmpQuat2"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpPos != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpPos), "TmpPos"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpPos2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpPos2), "TmpPos2"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpDirect), "TmpDirect"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpDirect2 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpDirect2), "TmpDirect2"))
		{
			return false;
		}
		if (characterAnimationComponent.TmpDirect3 != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpDirect3), "TmpDirect3"))
		{
			return false;
		}
		NextWatchCameraTime = characterAnimationComponent.NextWatchCameraTime;
		if (characterAnimationComponent.BufferModelTransform == null)
		{
			BufferModelTransform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BufferModelTransform), "BufferModelTransform"))
		{
			return false;
		}
		if (characterAnimationComponent.BufferOriginTransform == null)
		{
			BufferOriginTransform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BufferOriginTransform), "BufferOriginTransform"))
		{
			return false;
		}
		if (characterAnimationComponent.BufferShowTransform == null)
		{
			BufferShowTransform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BufferShowTransform), "BufferShowTransform"))
		{
			return false;
		}
		BufferNowTime = characterAnimationComponent.BufferNowTime;
		BufferTimeLength = characterAnimationComponent.BufferTimeLength;
		LastRemainBufferFrame = characterAnimationComponent.LastRemainBufferFrame;
		RemainBufferTime = characterAnimationComponent.RemainBufferTime;
		BufferNowScale = characterAnimationComponent.BufferNowScale;
		HasPlayerEvent = characterAnimationComponent.HasPlayerEvent;
		BufferLocation = characterAnimationComponent.BufferLocation;
		if (characterAnimationComponent.LastLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLocation), "LastLocation"))
		{
			return false;
		}
		if (characterAnimationComponent.CameraLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraLocation), "CameraLocation"))
		{
			return false;
		}
		if (characterAnimationComponent.SocketLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SocketLocation), "SocketLocation"))
		{
			return false;
		}
		if (characterAnimationComponent.ExtraBlendSpaceFacingRotator != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExtraBlendSpaceFacingRotator), "ExtraBlendSpaceFacingRotator"))
		{
			return false;
		}
		LastTickFrame = characterAnimationComponent.LastTickFrame;
		BattleIdleEndTimeInternal = characterAnimationComponent.BattleIdleEndTimeInternal;
		TemporaryHiddenHandle = characterAnimationComponent.TemporaryHiddenHandle;
		RoleId = characterAnimationComponent.RoleId;
		HiddenCount = characterAnimationComponent.HiddenCount;
		CameraPositionType = characterAnimationComponent.CameraPositionType;
		if (characterAnimationComponent.CameraPositionOffset != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraPositionOffset), "CameraPositionOffset"))
		{
			return false;
		}
		if (characterAnimationComponent.AnimLogicParamsSetter == null)
		{
			AnimLogicParamsSetter = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AnimLogicParamsSetter), "AnimLogicParamsSetter"))
		{
			return false;
		}
		if (characterAnimationComponent.Handle == null)
		{
			Handle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Handle), "Handle"))
		{
			return false;
		}
		if (characterAnimationComponent.MeshLocationOffset != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MeshLocationOffset), "MeshLocationOffset"))
		{
			return false;
		}
		CacheKuroAnimInstanceLod = characterAnimationComponent.CacheKuroAnimInstanceLod;
		if (characterAnimationComponent.RotateBonesToTargetMgr == null)
		{
			RotateBonesToTargetMgr = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RotateBonesToTargetMgr), "RotateBonesToTargetMgr"))
		{
			return false;
		}
		if (characterAnimationComponent.PerformanceConditionParams == null)
		{
			PerformanceConditionParams = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformanceConditionParams), "PerformanceConditionParams"))
		{
			return false;
		}
		if (characterAnimationComponent.PerformancePositionValid == null)
		{
			PerformancePositionValid = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformancePositionValid), "PerformancePositionValid"))
		{
			return false;
		}
		if (characterAnimationComponent.PerformanceTagSet == null)
		{
			PerformanceTagSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformanceTagSet), "PerformanceTagSet"))
		{
			return false;
		}
		if (characterAnimationComponent.MainAnimInstanceRole == null)
		{
			MainAnimInstanceRole = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MainAnimInstanceRole), "MainAnimInstanceRole"))
		{
			return false;
		}
		if (characterAnimationComponent.LastRefreshPerformanceLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastRefreshPerformanceLocation), "LastRefreshPerformanceLocation"))
		{
			return false;
		}
		NextRefreshPerformanceTime = characterAnimationComponent.NextRefreshPerformanceTime;
		OnMovingElevatorInternal = characterAnimationComponent.OnMovingElevatorInternal;
		IsDengDengDoll = characterAnimationComponent.IsDengDengDoll;
		if (characterAnimationComponent.CacheDengDengBone != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheDengDengBone), "CacheDengDengBone"))
		{
			return false;
		}
		IsLuosela = characterAnimationComponent.IsLuosela;
		if (characterAnimationComponent.CacheWeaponCase0 == null)
		{
			CacheWeaponCase0 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheWeaponCase0), "CacheWeaponCase0"))
		{
			return false;
		}
		LuoselaLogCount = characterAnimationComponent.LuoselaLogCount;
		AddedEvents = characterAnimationComponent.AddedEvents;
		TurnSpeedInternal = characterAnimationComponent.TurnSpeedInternal;
		TurnRatioInternal = characterAnimationComponent.TurnRatioInternal;
		ShowActorDisableAnimOptimizationCount = characterAnimationComponent.ShowActorDisableAnimOptimizationCount;
		if (characterAnimationComponent.StopBattleIdleEndTimeMoveStates != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<ECharMoveState>(StopBattleIdleEndTimeMoveStates), "StopBattleIdleEndTimeMoveStates"))
		{
			return false;
		}
		if (characterAnimationComponent.LevelPlayRoleMontageInternal == null)
		{
			LevelPlayRoleMontageInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LevelPlayRoleMontageInternal), "LevelPlayRoleMontageInternal"))
		{
			return false;
		}
		TickProcessId = characterAnimationComponent.TickProcessId;
		InitExtendConfig = characterAnimationComponent.InitExtendConfig;
		ExtendConfig = characterAnimationComponent.ExtendConfig;
		if (characterAnimationComponent.QuadrupedControl == null)
		{
			QuadrupedControl = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)QuadrupedControl), "QuadrupedControl"))
		{
			return false;
		}
		return true;
	}

	static CharacterAnimationComponent()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
	}
}
