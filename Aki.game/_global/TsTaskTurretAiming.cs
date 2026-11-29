using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using AkiClient.Game.Aki.Data.Effect.Struct;
using CSharpScript.Game.Effect;
using Cysharp.Threading.Tasks;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurretAiming.TsTaskTurretAiming_C")]
public class TsTaskTurretAiming : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private enum ETurretAimingState
	{
		None,
		Tracking,
		SlowCharging,
		FastCharging,
		Locked,
		Firing
	}

	private static readonly FName HIT_POSITION_PARAM_NAME = new FName("HitPosition");

	private static readonly FName RATE_PARAM_NAME = new FName("Rate");

	private const int SLOW_RATE = 0;

	private const int FAST_RATE = 1;

	private const string AIM_LINE_TRACE_PROFILE_KEY = "TsTaskTurretAiming_AimLine";

	private const float SOCKET_FORWARD_SMOOTH_TIME = 0.01f;

	private const float TARGET_VELOCITY_SMOOTH_TIME = 0.1f;

	private const float DEBUG_DRAW_DURATION = 0.1f;

	private const float DEBUG_LINE_THICKNESS = 2f;

	private const float DEBUG_ARROW_SIZE = 30f;

	private const float DEBUG_ARROW_LENGTH = 700f;

	private const float DEBUG_TARGET_RADIUS = 30f;

	private const float DEBUG_SIGHT_TARGET_RADIUS = 20f;

	private const float DEBUG_NIAGARA_RADIUS = 15f;

	private const float DEBUG_NIAGARA_LINE_EXTENSION = 500f;

	private const float DEBUG_ALIGNMENT_LOG_INTERVAL = 0.5f;

	private const int DEBUG_SPHERE_SEGMENTS = 12;

	private const float DEBUG_TEXT_Z_OFFSET = 50f;

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor currentSightColor = new FLinearColor(1f, 0f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor targetLineColor = new FLinearColor(0f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor aimLineColor = new FLinearColor(0f, 1f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor sightTargetPointColor = new FLinearColor(1f, 0f, 1f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor niagaraAimLineColor = new FLinearColor(1f, 1f, 0f, 1f);

	[StaticVariableRuleIgnore]
	private static readonly FLinearColor debugTextColor = new FLinearColor(1f, 1f, 0f, 1f);

	private bool IsInitTsVariables;

	private string TsTargetIdBlackboardKey = "";

	private string TsTurretAimingStateBlackboardKey = "";

	private Nullable TsMuzzleSocketName;

	private Nullable TsTargetSocketName;

	private float TsStartChargeToleranceDegree = 5f;

	private float TsBreakChargeToleranceDegree = 7.5f;

	private float TsFastChargeTimeSeconds = 2.2f;

	private float TsSlowChargeTriggerTimeSeconds;

	private float TsLockTimeSeconds = 4f;

	private float TsFireDelaySeconds = 1f;

	private float TsMaxAimDistance = 2000f;

	private float TsSightPredictTimeSeconds;

	private string TsAimLineEffectPath = "";

	private string TsChargeMontage = "";

	private int TsFireSkillId;

	private int TsSlowAimSoundBuffId;

	private int TsFastAimSoundBuffId;

	private ETurretAimingState CurrentTurretAimingState;

	private float CurrentStateTimeSeconds;

	private int CurrentTargetId = -1;

	private bool IsTaskActive;

	private float DebugAlignmentLogElapsedSeconds;

	private string AimLineSelectedHitType = "None";

	private string AimLineVisibleHitActorName = "None";

	private int? EffectHandle;

	private int PlayingMontageId = -1;

	private Entity? Entity;

	private UTraceLineElement? AimLineTrace;

	private bool WaitingFireSkill;

	private long? TsAiCombatMessageId;

	private readonly Vector SmoothedSocketForward = Vector.Create();

	private bool IsSocketForwardInitialized;

	private readonly Vector SmoothedTargetVelocity = Vector.Create();

	private bool IsTargetVelocityInitialized;

	private readonly Vector FiringHitPosition = Vector.Create();

	private bool IsAimLineSnappedToTarget;

	private readonly Vector TmpWorldSightDir = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector SightTargetPoint = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector SocketLocation = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TargetSocketLocation = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TargetSightPoint = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector SocketForward = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector DebugSightEndPoint = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector DebugTextLocation = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector AimLineEndPoint = Vector.Create();

	private readonly Vector AimLineEndPointResult = Vector.Create();

	private readonly Vector AimLineTraceEndPoint = Vector.Create();

	private readonly Vector AimLineVisibleHitPoint = Vector.Create();

	private readonly Vector NiagaraComponentLocation = Vector.Create();

	private readonly Vector HitPositionWorldRelative = Vector.Create();

	private readonly Vector NiagaraAimLineStartPoint = Vector.Create();

	private readonly Vector DebugTargetDirection = Vector.Create();

	private readonly Vector DebugNiagaraDirection = Vector.Create();

	private readonly Vector DebugNiagaraForward = Vector.Create();

	private FVector EffectVectorParam = new FVector();

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurretAiming.TsTaskTurretAiming_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TargetIdBlackboardKey;

	private static int __PropertyOffset_TurretAimingStateBlackboardKey;

	private static int __PropertyOffset_MuzzleSocketName;

	private static int __PropertyOffset_TargetSocketName;

	private static int __PropertyOffset_StartChargeToleranceDegree;

	private static int __PropertyOffset_BreakChargeToleranceDegree;

	private static int __PropertyOffset_FastChargeTimeSeconds;

	private static int __PropertyOffset_SlowChargeTriggerTimeSeconds;

	private static int __PropertyOffset_LockTimeSeconds;

	private static int __PropertyOffset_FireDelaySeconds;

	private static int __PropertyOffset_MaxAimDistance;

	private static int __PropertyOffset_SightPredictTimeSeconds;

	private static int __PropertyOffset_AimLineEffectPath;

	private TSoftObjectPtr<UObject>? _AimLineEffectPath;

	private static int __PropertyOffset_ChargeMontage;

	private TSoftObjectPtr<UAnimMontage>? _ChargeMontage;

	private static int __PropertyOffset_FireSkillId;

	private static int __PropertyOffset_SlowAimSoundBuffId;

	private static int __PropertyOffset_FastAimSoundBuffId;

	private static int __PropertyOffset_SocketPoseForward;

	private static int __PropertyOffset_EnableDebug;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetIdBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetIdBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetIdBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TurretAimingStateBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurretAimingStateBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurretAimingStateBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName MuzzleSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MuzzleSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MuzzleSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FName TargetSocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetSocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetSocketName), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float StartChargeToleranceDegree
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartChargeToleranceDegree);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartChargeToleranceDegree) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float BreakChargeToleranceDegree
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakChargeToleranceDegree);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakChargeToleranceDegree) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FastChargeTimeSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastChargeTimeSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastChargeTimeSeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SlowChargeTriggerTimeSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlowChargeTriggerTimeSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlowChargeTriggerTimeSeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LockTimeSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTimeSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LockTimeSeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float FireDelaySeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FireDelaySeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FireDelaySeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxAimDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxAimDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float SightPredictTimeSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightPredictTimeSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightPredictTimeSeconds) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UObject> AimLineEffectPath
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AimLineEffectPath ?? (_AimLineEffectPath = new TSoftObjectPtr<UObject>(((UnrealObject)this).NativePtr + __PropertyOffset_AimLineEffectPath, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_AimLineEffectPath, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public TSoftObjectPtr<UAnimMontage> ChargeMontage
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChargeMontage ?? (_ChargeMontage = new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_ChargeMontage, (UnrealObject)(object)this));
		}
		set
		{
			FSoftObjectPtr.NativeCopy((value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, ((UnrealObject)this).NativePtr + __PropertyOffset_ChargeMontage, 1);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int FireSkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FireSkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FireSkillId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int SlowAimSoundBuffId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlowAimSoundBuffId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SlowAimSoundBuffId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int FastAimSoundBuffId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastAimSoundBuffId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastAimSoundBuffId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector SocketPoseForward
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketPoseForward));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketPoseForward), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebug) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTargetIdBlackboardKey = TargetIdBlackboardKey;
			TsTurretAimingStateBlackboardKey = TurretAimingStateBlackboardKey;
			TsMuzzleSocketName = ((MuzzleSocketName == FNameUtil.NONE) ? FName.op_Implicit((string)null) : MuzzleSocketName);
			TsStartChargeToleranceDegree = StartChargeToleranceDegree;
			TsBreakChargeToleranceDegree = BreakChargeToleranceDegree;
			TsFastChargeTimeSeconds = FastChargeTimeSeconds;
			TsSlowChargeTriggerTimeSeconds = SlowChargeTriggerTimeSeconds;
			TsLockTimeSeconds = LockTimeSeconds;
			TsFireDelaySeconds = FireDelaySeconds;
			TsMaxAimDistance = MaxAimDistance;
			TsSightPredictTimeSeconds = SightPredictTimeSeconds;
			TSoftObjectPtr<UObject> aimLineEffectPath = AimLineEffectPath;
			TsAimLineEffectPath = ((aimLineEffectPath != null) ? ((FSoftObjectPtr)aimLineEffectPath).ToAssetPathName() : null) ?? "";
			TSoftObjectPtr<UAnimMontage> chargeMontage = ChargeMontage;
			TsChargeMontage = ((chargeMontage != null) ? ((FSoftObjectPtr)chargeMontage).ToAssetPathName() : null) ?? "";
			TsFireSkillId = FireSkillId;
			TsSlowAimSoundBuffId = SlowAimSoundBuffId;
			TsFastAimSoundBuffId = FastAimSoundBuffId;
			TsTargetSocketName = ((TargetSocketName == FNameUtil.NONE) ? FName.op_Implicit((string)null) : TargetSocketName);
		}
	}

	private bool IsConfigValid()
	{
		if (!string.IsNullOrEmpty(TsTargetIdBlackboardKey) && !string.IsNullOrEmpty(TsTurretAimingStateBlackboardKey) && TsMuzzleSocketName.HasValue && !string.IsNullOrEmpty(TsAimLineEffectPath) && !string.IsNullOrEmpty(TsChargeMontage) && TsStartChargeToleranceDegree >= 0f && TsBreakChargeToleranceDegree >= TsStartChargeToleranceDegree && TsFastChargeTimeSeconds >= 0f && TsSlowChargeTriggerTimeSeconds >= 0f && TsLockTimeSeconds >= TsFastChargeTimeSeconds && TsFireDelaySeconds >= 0f && TsMaxAimDistance > 0f)
		{
			return TsSightPredictTimeSeconds >= 0f;
		}
		return false;
	}

	private bool IsRuntimeContextValid(Entity entity)
	{
		if (!((ObjectBase)entity).Valid)
		{
			return false;
		}
		CharacterActorComponent component = entity.GetComponent<CharacterActorComponent>();
		CharacterAnimationComponent component2 = entity.GetComponent<CharacterAnimationComponent>();
		if (component != null && ((EntityComponent)component).Valid && component.Owner != null && component2 != null && ((EntityComponent)component2).Valid)
		{
			return IsMuzzleSocketValid(entity);
		}
		return false;
	}

	private bool IsMuzzleSocketValid(Entity entity)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		USkeletalMeshComponent val = entity.GetComponent<CharacterActorComponent>()?.SkeletalMesh;
		if (val == null || !((UnrealObject)val).IsValid() || !TsMuzzleSocketName.HasValue)
		{
			return false;
		}
		if (!((USceneComponent)val).DoesSocketExist(TsMuzzleSocketName ?? FNameUtil.NONE))
		{
			return ((USkinnedMeshComponent)val).GetBoneIndex(TsMuzzleSocketName ?? FNameUtil.NONE) >= 0;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecuteAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskTurretAiming) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecuteAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveExecuteAI_FunctionParams* ptr = (__ReceiveExecuteAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecuteAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecuteAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecuteAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			object obj;
			if (ownerController == null)
			{
				obj = null;
			}
			else
			{
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				obj = val.GetName();
			}
			if (obj == null)
			{
				obj = "undefined";
			}
			(string, object) reference = ("Type", obj);
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			Finish(bSuccess: false);
			return;
		}
		TsAiCombatMessageId = aiController.AiCombatMessageId;
		CharacterActorComponent? charActorComp = aiController.CharActorComp;
		Entity val2 = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 初始化失败，角色实体或必要组件无效", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		if (!IsConfigValid())
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 缺少必要配置", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		if (!IsRuntimeContextValid(val2))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 初始化失败，角色实体或必要组件无效", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		if (!TsTargetSocketName.HasValue)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 未配置目标Socket，将使用角色位置作为瞄准点", default(ReadOnlySpan<(string, object)>));
		}
		CharacterAnimationComponent component = val2.GetComponent<CharacterAnimationComponent>();
		if (component != null && ((EntityComponent)component).Valid && !component.EnableSightDirect)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 未开启视线驱动(EnableSightDirect)，炮口可能无法转向目标", default(ReadOnlySpan<(string, object)>));
		}
		int? targetId = GetTargetId(val2);
		if (!targetId.HasValue || GetValidTargetActorComponent(targetId.Value) == null)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 初始目标无效", default(ReadOnlySpan<(string, object)>));
			Finish(bSuccess: false);
			return;
		}
		Entity = val2;
		IsTaskActive = true;
		CurrentTurretAimingState = ETurretAimingState.None;
		CurrentTargetId = targetId.Value;
		CurrentStateTimeSeconds = 0f;
		WaitingFireSkill = false;
		DebugLog("开始瞄准", ("SelfId", ((ObjectBase)val2).Id), ("TargetId", targetId.Value));
		if (!PlayAimLineEffect())
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 播放瞄准线特效失败", default(ReadOnlySpan<(string, object)>));
			CompleteTask(success: false);
		}
		else
		{
			ChangeState(ETurretAimingState.Tracking);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTickAI(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsTaskTurretAiming) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveTickAI_Implementation(ownerController, controlledPawn, deltaSeconds);
			return;
		}
		__ReceiveTickAI_FunctionParams* ptr = (__ReceiveTickAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTickAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveTickAI_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTickAI_Implementation(AAIController? ownerController, APawn? controlledPawn, float deltaSeconds)
	{
		if (!IsTaskActive)
		{
			return;
		}
		Entity entity = Entity;
		if (entity == null || !IsRuntimeContextValid(entity))
		{
			CompleteTask(success: false);
			return;
		}
		int? targetId = GetTargetId(entity);
		BaseActorComponent baseActorComponent = ((!targetId.HasValue) ? null : GetValidTargetActorComponent(targetId.Value));
		if (!targetId.HasValue || baseActorComponent == null)
		{
			UpdateTurretSightToTarget(null);
			CompleteTask(success: false);
			return;
		}
		if (targetId.Value != CurrentTargetId)
		{
			DebugLog("瞄准目标变更", ("SelfId", ((ObjectBase)entity).Id), ("OldTargetId", CurrentTargetId), ("NewTargetId", targetId.Value));
			CurrentTargetId = targetId.Value;
			if (!ChangeState(ETurretAimingState.Tracking))
			{
				return;
			}
		}
		if (!UpdateAimLineEffect(deltaSeconds))
		{
			CompleteTask(success: false);
			return;
		}
		switch (CurrentTurretAimingState)
		{
		case ETurretAimingState.Tracking:
			TickTracking(deltaSeconds, baseActorComponent);
			break;
		case ETurretAimingState.SlowCharging:
		case ETurretAimingState.FastCharging:
			TickCharging(deltaSeconds, baseActorComponent);
			break;
		case ETurretAimingState.Locked:
			TickLocked(deltaSeconds);
			break;
		case ETurretAimingState.Firing:
			TickFiring(ownerController, targetId.Value);
			break;
		}
		DrawDebugInfo(baseActorComponent);
		DebugAimAlignment(deltaSeconds, baseActorComponent);
	}

	protected override void OnAbort()
	{
		DebugLog("瞄准任务被中止", ("SelfId", ((ObjectBase)(Entity?)).Id), ("TargetId", CurrentTargetId), ("State", GetStateDebugName(CurrentTurretAimingState)));
	}

	protected override void OnClear()
	{
		Entity entity = Entity;
		if (entity != null && ((ObjectBase)entity).Valid)
		{
			UpdateTurretSightToTarget(null);
		}
		StopAimLineEffect();
		StopChargeMontage();
		ManageAimSoundBuff(ETurretAimingState.None);
		AimLineTrace = null;
		if (entity != null && ((ObjectBase)entity).Valid && !string.IsNullOrEmpty(TsTurretAimingStateBlackboardKey))
		{
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)entity).Id, TsTurretAimingStateBlackboardKey, 0);
		}
		CurrentTurretAimingState = ETurretAimingState.None;
		CurrentStateTimeSeconds = 0f;
		CurrentTargetId = -1;
		IsTaskActive = false;
		Entity = null;
		WaitingFireSkill = false;
		TsAiCombatMessageId = null;
		IsSocketForwardInitialized = false;
		IsTargetVelocityInitialized = false;
		IsAimLineSnappedToTarget = false;
	}

	private void CompleteTask(bool success)
	{
		if (IsTaskActive)
		{
			DebugLog("瞄准任务结束", ("Success", success), ("SelfId", ((ObjectBase)(Entity?)).Id), ("TargetId", CurrentTargetId), ("State", GetStateDebugName(CurrentTurretAimingState)));
			IsTaskActive = false;
			Finish(success);
		}
	}

	private int? GetTargetId(Entity entity)
	{
		return BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)entity).Id, TsTargetIdBlackboardKey);
	}

	private BaseActorComponent? GetValidTargetActorComponent(int targetId)
	{
		BaseActorComponent component = EntitySystem.Instance.GetComponent<BaseActorComponent>(targetId);
		if (component == null || !((EntityComponent)component).Valid || component.Owner == null)
		{
			return null;
		}
		return component;
	}

	private bool ChangeState(ETurretAimingState newState)
	{
		if (CurrentTurretAimingState == newState)
		{
			return true;
		}
		ETurretAimingState currentTurretAimingState = CurrentTurretAimingState;
		CurrentTurretAimingState = newState;
		DebugLog("瞄准状态变更", ("SelfId", ((ObjectBase)(Entity?)).Id), ("TargetId", CurrentTargetId), ("OldState", GetStateDebugName(currentTurretAimingState)), ("NewState", GetStateDebugName(newState)));
		if (!EnterState(newState))
		{
			CompleteTask(success: false);
			return false;
		}
		if (Entity != null && !string.IsNullOrEmpty(TsTurretAimingStateBlackboardKey))
		{
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)Entity).Id, TsTurretAimingStateBlackboardKey, (int)newState);
		}
		return true;
	}

	private bool EnterState(ETurretAimingState newState)
	{
		switch (newState)
		{
		case ETurretAimingState.Tracking:
			CurrentStateTimeSeconds = 0f;
			StopChargeMontage();
			if (!TrySetAimLineRate(0f))
			{
				return false;
			}
			ManageAimSoundBuff(ETurretAimingState.Tracking);
			return true;
		case ETurretAimingState.SlowCharging:
			CurrentStateTimeSeconds = 0f;
			if (!PlayChargeMontage())
			{
				return false;
			}
			if (!TrySetAimLineRate(0f))
			{
				return false;
			}
			ManageAimSoundBuff(ETurretAimingState.SlowCharging);
			return true;
		case ETurretAimingState.FastCharging:
			if (!TrySetAimLineRate(1f))
			{
				return false;
			}
			ManageAimSoundBuff(ETurretAimingState.FastCharging);
			return true;
		case ETurretAimingState.Locked:
			CurrentStateTimeSeconds = 0f;
			UpdateTurretSightToTarget(null);
			ManageAimSoundBuff(ETurretAimingState.Locked);
			return true;
		case ETurretAimingState.Firing:
			FiringHitPosition.DeepCopy(AimLineEndPoint);
			ManageAimSoundBuff(ETurretAimingState.Firing);
			return true;
		default:
			return true;
		}
	}

	private void TickTracking(float deltaSeconds, BaseActorComponent targetActorComp)
	{
		UpdateTargetSightPoint(deltaSeconds, targetActorComp);
		UpdateTurretSightToTarget(TargetSightPoint);
		if (IsAimDirectReachTarget(TargetSocketLocation, TsStartChargeToleranceDegree))
		{
			CurrentStateTimeSeconds += deltaSeconds;
			if (CurrentStateTimeSeconds >= TsSlowChargeTriggerTimeSeconds)
			{
				ChangeState(ETurretAimingState.SlowCharging);
			}
		}
		else
		{
			CurrentStateTimeSeconds = 0f;
		}
	}

	private void TickCharging(float deltaSeconds, BaseActorComponent targetActorComp)
	{
		UpdateTargetSightPoint(deltaSeconds, targetActorComp);
		UpdateTurretSightToTarget(TargetSightPoint);
		if (PlayingMontageId < 0)
		{
			CompleteTask(success: false);
			return;
		}
		if (!IsAimDirectReachTarget(TargetSocketLocation, TsBreakChargeToleranceDegree))
		{
			ChangeState(ETurretAimingState.Tracking);
			return;
		}
		CurrentStateTimeSeconds += deltaSeconds;
		if (CurrentStateTimeSeconds >= TsLockTimeSeconds)
		{
			ChangeState(ETurretAimingState.Locked);
		}
		else if (CurrentTurretAimingState == ETurretAimingState.SlowCharging && CurrentStateTimeSeconds >= TsFastChargeTimeSeconds)
		{
			ChangeState(ETurretAimingState.FastCharging);
		}
	}

	private void TickLocked(float deltaSeconds)
	{
		CurrentStateTimeSeconds += deltaSeconds;
		if (CurrentStateTimeSeconds >= TsFireDelaySeconds)
		{
			ChangeState(ETurretAimingState.Firing);
		}
	}

	private void TickFiring(AAIController? ownerController, int targetId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			CompleteTask(success: false);
			return;
		}
		AiBase value;
		if (aiController.AiSkill == null)
		{
			Log instance = Log.Instance;
			value = aiController.AiBase.Value;
			(string, object) reference = ("AiBaseId", value.Id);
			instance.Error((ELogModule)27, (ELogAuthor)104, "没有技能信息", new ReadOnlySpan<(string, object)>(in reference));
			CompleteTask(success: false);
			return;
		}
		if (!aiController.AiSkill.SkillInfos.TryGetValue(TsFireSkillId, out var value2))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			ref(string, object) reference2 = ref buffer[0];
			value = aiController.AiBase.Value;
			reference2 = ("AiBaseId", value.Id);
			buffer[1] = ("SkillInfoId", TsFireSkillId);
			ref(string, object) reference3 = ref buffer[2];
			UBehaviorTree treeAsset = ((UBTNode)this).TreeAsset;
			reference3 = ("Tree", (treeAsset != null) ? ((UnrealUObject)treeAsset).GetName() : null);
			instance2.Error((ELogModule)27, (ELogAuthor)104, "当前AI没有对应的技能ID", (ReadOnlySpan<(string, object)>)buffer);
			CompleteTask(success: false);
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(targetId);
		if (entityById == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			ref(string, object) reference4 = ref buffer2[0];
			value = aiController.AiBase.Value;
			reference4 = ("AiBaseId", value.Id);
			buffer2[1] = ("TargetId", targetId);
			ref(string, object) reference5 = ref buffer2[2];
			UBehaviorTree treeAsset2 = ((UBTNode)this).TreeAsset;
			reference5 = ("Tree", (treeAsset2 != null) ? ((UnrealUObject)treeAsset2).GetName() : null);
			instance3.Error((ELogModule)27, (ELogAuthor)104, "当前AI的目标实体不存在", (ReadOnlySpan<(string, object)>)buffer2);
			CompleteTask(success: false);
			return;
		}
		CharacterAiComponent charAiDesignComp = aiController.CharAiDesignComp;
		if (((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity : null) == null)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 拿不到CharAiDesignComp", default(ReadOnlySpan<(string, object)>));
			CompleteTask(success: false);
			return;
		}
		CharacterSkillComponent component = ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterSkillComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			Log.Instance.Warn((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming No SkillComponent", default(ReadOnlySpan<(string, object)>));
			CompleteTask(success: false);
		}
		else
		{
			if (WaitingFireSkill)
			{
				return;
			}
			WaitingFireSkill = true;
			UniTaskExtensions.ContinueWith<bool>(component.BeginSkillAsync(int.Parse(value2.SkillId), new SkillParam
			{
				Target = (Entity?)(object)entityById.Entity,
				ExtraTargetLocation = FiringHitPosition.ToUeVector(false),
				Reason = "TsTaskTurretAiming TickFiring"
			}), (Action<bool>)((bool result) =>
			{
				if (IsTaskActive && WaitingFireSkill)
				{
					CompleteTask(result);
				}
			}));
		}
	}

	private string GetStateDebugName(ETurretAimingState state)
	{
		return state switch
		{
			ETurretAimingState.None => "None", 
			ETurretAimingState.Tracking => "Tracking", 
			ETurretAimingState.SlowCharging => "SlowCharging", 
			ETurretAimingState.FastCharging => "FastCharging", 
			ETurretAimingState.Locked => "Locked", 
			ETurretAimingState.Firing => "Firing", 
			_ => "Unknown", 
		};
	}

	private void UpdateTargetSightPoint(float deltaSeconds, BaseActorComponent targetActorComp)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Vector targetSocketLocation = TargetSocketLocation;
		FVectorDouble socketLocation = targetActorComp.GetSocketLocation(TsTargetSocketName ?? FNameUtil.NONE);
		targetSocketLocation.DeepCopy(ref socketLocation);
		TargetSightPoint.DeepCopy(TargetSocketLocation);
		if (!(TsSightPredictTimeSeconds > 0f))
		{
			return;
		}
		Vector safeActorVelocityProxy = targetActorComp.SafeActorVelocityProxy;
		if (safeActorVelocityProxy != null)
		{
			if (!IsTargetVelocityInitialized)
			{
				SmoothedTargetVelocity.DeepCopy(safeActorVelocityProxy);
				IsTargetVelocityInitialized = true;
			}
			else
			{
				double num = 1.0 - Math.Exp((0f - deltaSeconds) / 0.1f);
				Vector smoothedTargetVelocity = SmoothedTargetVelocity;
				smoothedTargetVelocity.X += (safeActorVelocityProxy.X - SmoothedTargetVelocity.X) * num;
				Vector smoothedTargetVelocity2 = SmoothedTargetVelocity;
				smoothedTargetVelocity2.Y += (safeActorVelocityProxy.Y - SmoothedTargetVelocity.Y) * num;
				Vector smoothedTargetVelocity3 = SmoothedTargetVelocity;
				smoothedTargetVelocity3.Z += (safeActorVelocityProxy.Z - SmoothedTargetVelocity.Z) * num;
			}
			Vector targetSightPoint = TargetSightPoint;
			targetSightPoint.X += SmoothedTargetVelocity.X * (double)TsSightPredictTimeSeconds;
			Vector targetSightPoint2 = TargetSightPoint;
			targetSightPoint2.Y += SmoothedTargetVelocity.Y * (double)TsSightPredictTimeSeconds;
		}
	}

	private void UpdateTurretSightToTarget(Vector? targetActorPosition)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		Entity? entity = Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		Entity? entity2 = Entity;
		CharacterAnimationComponent characterAnimationComponent = ((entity2 != null) ? entity2.GetComponent<CharacterAnimationComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || characterAnimationComponent == null || !((EntityComponent)characterAnimationComponent).Valid)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 拿不到ActorComponent或AnimationComponent", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (targetActorPosition != null)
		{
			Vector socketLocation = SocketLocation;
			FVectorDouble socketLocation2 = characterActorComponent.GetSocketLocation(TsMuzzleSocketName ?? FNameUtil.NONE);
			socketLocation.FromUeVector(ref socketLocation2);
			TmpWorldSightDir.DeepCopy(targetActorPosition);
			TmpWorldSightDir.SubtractionEqual(SocketLocation);
			if (TmpWorldSightDir.IsNearlyZero(9.999999747378752E-05))
			{
				characterAnimationComponent.GetWorldSightDirect(TmpWorldSightDir);
			}
		}
		else
		{
			characterAnimationComponent.GetWorldSightDirect(TmpWorldSightDir);
		}
		TmpWorldSightDir.Normalize(9.99999993922529E-09);
		SightTargetPoint.DeepCopy(TmpWorldSightDir);
		SightTargetPoint.MultiplyEqual((double)TsMaxAimDistance);
		SightTargetPoint.AdditionEqual(characterActorComponent.ActorLocationProxy);
		Vector sightTargetPoint = SightTargetPoint;
		sightTargetPoint.Z += (double)characterActorComponent.ScaledHalfHeight;
		characterAnimationComponent.SetSightTargetPoint(SightTargetPoint);
	}

	private bool IsAimDirectReachTarget(Vector targetPoint, float toleranceDegree)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		Entity? entity = Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		FTransformDouble socketTransform = characterActorComponent.GetSocketTransform(TsMuzzleSocketName ?? FNameUtil.NONE);
		Vector socketLocation = SocketLocation;
		FVectorDouble location = socketTransform.GetLocation();
		socketLocation.FromUeVector(ref location);
		Vector socketForward = SocketForward;
		FQuat rotation = socketTransform.GetRotation();
		FVector socketPoseForward = SocketPoseForward;
		FVector val = rotation.RotateVector(ref socketPoseForward);
		socketForward.FromUeVector(ref val);
		if (!SocketForward.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		TmpWorldSightDir.DeepCopy(targetPoint);
		TmpWorldSightDir.SubtractionEqual(SocketLocation);
		if (!TmpWorldSightDir.Normalize(9.99999993922529E-09))
		{
			return false;
		}
		return MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(SocketForward), Vector.op_Implicit(TmpWorldSightDir)) <= (double)toleranceDegree;
	}

	private bool PlayAimLineEffect()
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		int? effectHandle = EffectHandle;
		if (effectHandle.HasValue && effectHandle.GetValueOrDefault() != 0)
		{
			if (TsEffectFunctionLibrary.EffectHandleIsValid(EffectHandle.Value))
			{
				return true;
			}
			EffectHandle = null;
		}
		if (string.IsNullOrEmpty(TsAimLineEffectPath))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 未配置瞄准线特效路径", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Entity? entity = Entity;
		USkeletalMeshComponent val = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null)?.SkeletalMesh;
		if (val == null)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 拿不到SkeletalMeshComponent", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		int num = TsEffectFunctionLibrary.SpawnEffectAttachToBone((UObject)(object)this, (UObject)(object)this, val, TsMuzzleSocketName ?? FNameUtil.NONE, TsAimLineEffectPath, new FTransformDouble(), "TsTaskTurretAiming PlayAimLineEffect", EEffectPlay.Play);
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 播放瞄准线特效失败", new ReadOnlySpan<(string, object)>(("EffectPath", (object)TsAimLineEffectPath)));
			return false;
		}
		EffectHandle = num;
		return true;
	}

	private void StopAimLineEffect()
	{
		int? effectHandle = EffectHandle;
		if (effectHandle.HasValue && effectHandle.GetValueOrDefault() != 0)
		{
			if (TsEffectFunctionLibrary.EffectHandleIsValid(EffectHandle.Value))
			{
				TsEffectFunctionLibrary.StopAndDestroyEffect(EffectHandle.Value, (UObject)(object)this, "TsTaskTurretAiming StopAimLineEffect", immediately: true);
			}
			EffectHandle = null;
		}
	}

	private bool UpdateAimLineEffect(float deltaSeconds)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		Vector aimLineEndPoint = GetAimLineEndPoint(deltaSeconds);
		if (aimLineEndPoint == null)
		{
			return false;
		}
		HitPositionWorldRelative.DeepCopy(aimLineEndPoint);
		WorldController.Instance.ToWorldRelativeLocation((IVector)(object)HitPositionWorldRelative, (IVector)(object)HitPositionWorldRelative);
		return SetAimLineEffectVectorParam(HIT_POSITION_PARAM_NAME, HitPositionWorldRelative);
	}

	private bool TrySetAimLineRate(float rate)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (SetAimLineEffectFloatParam(RATE_PARAM_NAME, rate))
		{
			return true;
		}
		CompleteTask(success: false);
		return false;
	}

	private Vector? GetAimLineEndPoint(float deltaSeconds)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected Obj, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		Entity? entity = Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? entity.GetComponent<CharacterActorComponent>() : null);
		TsBaseCharacter tsBaseCharacter = characterActorComponent?.Actor;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid || tsBaseCharacter == null || !((UnrealObject)tsBaseCharacter).IsValid())
		{
			return null;
		}
		FTransformDouble socketTransform = characterActorComponent.GetSocketTransform(TsMuzzleSocketName ?? FNameUtil.NONE);
		Vector socketLocation = SocketLocation;
		FVectorDouble location = socketTransform.GetLocation();
		socketLocation.FromUeVector(ref location);
		Vector socketForward = SocketForward;
		FQuat rotation = socketTransform.GetRotation();
		FVector socketPoseForward = SocketPoseForward;
		FVector val = rotation.RotateVector(ref socketPoseForward);
		socketForward.FromUeVector(ref val);
		if (!SocketForward.Normalize(9.99999993922529E-09))
		{
			return null;
		}
		if (!IsSocketForwardInitialized)
		{
			SmoothedSocketForward.DeepCopy(SocketForward);
			IsSocketForwardInitialized = true;
		}
		else
		{
			double num = 1.0 - Math.Exp((0f - deltaSeconds) / 0.01f);
			Vector smoothedSocketForward = SmoothedSocketForward;
			smoothedSocketForward.X += (SocketForward.X - SmoothedSocketForward.X) * num;
			Vector smoothedSocketForward2 = SmoothedSocketForward;
			smoothedSocketForward2.Y += (SocketForward.Y - SmoothedSocketForward.Y) * num;
			Vector smoothedSocketForward3 = SmoothedSocketForward;
			smoothedSocketForward3.Z += (SocketForward.Z - SmoothedSocketForward.Z) * num;
		}
		SocketForward.DeepCopy(SmoothedSocketForward);
		AimLineTraceEndPoint.DeepCopy(SocketForward);
		AimLineTraceEndPoint.MultiplyEqual((double)TsMaxAimDistance);
		AimLineTraceEndPoint.AdditionEqual(SocketLocation);
		AimLineEndPoint.DeepCopy(AimLineTraceEndPoint);
		AimLineVisibleHitPoint.DeepCopy(AimLineTraceEndPoint);
		AimLineSelectedHitType = "None";
		AimLineVisibleHitActorName = "None";
		if (AimLineTrace == null)
		{
			AimLineTrace = new UTraceLineElement();
			((UTraceBaseElement)AimLineTrace).bIsSingle = true;
			((UTraceBaseElement)AimLineTrace).bTraceComplex = false;
			((UTraceBaseElement)AimLineTrace).bIgnoreSelf = true;
			((UTraceBaseElement)AimLineTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		}
		((UTraceBaseElement)AimLineTrace).WorldContextObject = (UObject)(object)tsBaseCharacter;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)AimLineTrace, (IVector)(object)SocketLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)AimLineTrace, (IVector)(object)AimLineTraceEndPoint);
		bool flag = TraceElementCommon.Instance.LineTrace(AimLineTrace, "TsTaskTurretAiming_AimLine");
		UKuroHitResult hitResult = ((UTraceBaseElement)AimLineTrace).HitResult;
		bool flag2 = flag && hitResult != null && hitResult.bBlockingHit;
		if (flag2)
		{
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)AimLineVisibleHitPoint);
			AimLineVisibleHitActorName = GetFirstHitActorName(hitResult);
		}
		TmpWorldSightDir.DeepCopy(TargetSocketLocation);
		TmpWorldSightDir.SubtractionEqual(SocketLocation);
		double num2 = Math.Clamp(TmpWorldSightDir.DotProduct(SocketForward), 0.0, TsMaxAimDistance);
		TmpWorldSightDir.DeepCopy(SocketForward);
		TmpWorldSightDir.MultiplyEqual((double)(float)num2);
		TmpWorldSightDir.AdditionEqual(SocketLocation);
		double num3 = Vector.DistSquared(TargetSocketLocation, TmpWorldSightDir);
		double num4 = Vector.Dist(SocketLocation, TargetSocketLocation);
		double num5 = num4 * Math.Tan(TsStartChargeToleranceDegree * ((float)Math.PI / 180f));
		double num6 = num4 * Math.Tan(TsBreakChargeToleranceDegree * ((float)Math.PI / 180f));
		double num7 = (IsAimLineSnappedToTarget ? num6 : num5);
		bool flag3 = num3 <= num7 * num7;
		double num8 = (flag2 ? Vector.Dist(SocketLocation, AimLineVisibleHitPoint) : double.MaxValue);
		if (flag3 && num2 <= num8)
		{
			AimLineEndPoint.DeepCopy(TargetSocketLocation);
			AimLineSelectedHitType = "Character";
			IsAimLineSnappedToTarget = true;
		}
		else if (flag2)
		{
			AimLineEndPoint.DeepCopy(AimLineVisibleHitPoint);
			AimLineSelectedHitType = "Visible";
			IsAimLineSnappedToTarget = false;
		}
		else
		{
			IsAimLineSnappedToTarget = false;
		}
		AimLineEndPointResult.DeepCopy(AimLineEndPoint);
		return AimLineEndPointResult;
	}

	private string GetFirstHitActorName(UKuroHitResult hitResult)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (hitResult.Actors.Num() <= 0)
		{
			return "Unknown";
		}
		AActor val = hitResult.Actors.Get(0).Get();
		return ((val != null) ? ((UnrealUObject)val).GetName() : null) ?? "Unknown";
	}

	private bool SetAimLineEffectFloatParam(FName parameterName, float value)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		int? effectHandle = EffectHandle;
		bool flag = ((!effectHandle.HasValue || effectHandle.GetValueOrDefault() == 0) ? true : false);
		if (flag || !TsEffectFunctionLibrary.EffectHandleIsValid(EffectHandle.Value))
		{
			return false;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(EffectHandle.Value);
		if (!niagaraComponent.HasValue)
		{
			return false;
		}
		niagaraComponent.SetFloatParameter(in parameterName, value);
		return true;
	}

	private bool SetAimLineEffectVectorParam(FName parameterName, Vector value)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int? effectHandle = EffectHandle;
		bool flag = ((!effectHandle.HasValue || effectHandle.GetValueOrDefault() == 0) ? true : false);
		if (flag || !TsEffectFunctionLibrary.EffectHandleIsValid(EffectHandle.Value))
		{
			return false;
		}
		OneOf<KuroEffectNiagaraComponentHandle, UNiagaraComponent> niagaraComponent = EffectSystem.Instance.GetNiagaraComponent(EffectHandle.Value);
		if (!niagaraComponent.HasValue)
		{
			return false;
		}
		EffectVectorParam.Set((float)value.X, (float)value.Y, (float)value.Z);
		niagaraComponent.SetVectorParameter(in parameterName, in EffectVectorParam);
		return true;
	}

	private bool PlayChargeMontage()
	{
		if (string.IsNullOrEmpty(TsChargeMontage))
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 未配置蓄力蒙太奇路径", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Entity? entity = Entity;
		CharacterAnimationComponent characterAnimationComponent = ((entity != null) ? entity.GetComponent<CharacterAnimationComponent>() : null);
		if (characterAnimationComponent == null || !((EntityComponent)characterAnimationComponent).Valid)
		{
			Log.Instance.Error((ELogModule)27, (ELogAuthor)104, "TsTaskTurretAiming 拿不到AnimationComponent", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		StopChargeMontage();
		int montageId = -1;
		montageId = characterAnimationComponent.MontageManager.PlayMontage(new IPlayMontageParam
		{
			MontagePath = TsChargeMontage,
			IsLoop = true,
			OnEndCallback = (UAnimMontage? m, bool b) =>
			{
				if (PlayingMontageId == montageId)
				{
					PlayingMontageId = -1;
				}
			}
		});
		PlayingMontageId = montageId;
		return PlayingMontageId >= 0;
	}

	private void StopChargeMontage()
	{
		if (PlayingMontageId >= 0)
		{
			Entity? entity = Entity;
			CharacterAnimationComponent characterAnimationComponent = ((entity != null) ? entity.GetComponent<CharacterAnimationComponent>() : null);
			if (characterAnimationComponent != null && ((EntityComponent)characterAnimationComponent).Valid)
			{
				characterAnimationComponent.StopMontageByHandleId(new IStopMontageParam
				{
					HandleId = PlayingMontageId,
					Method = EStopMethod.BlendOut
				});
			}
			PlayingMontageId = -1;
		}
	}

	private void ManageAimSoundBuff(ETurretAimingState currentState)
	{
		Entity entity = Entity;
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			return;
		}
		CharacterBuffComponent component = entity.GetComponent<CharacterBuffComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			if (TsSlowAimSoundBuffId > 0 && currentState != ETurretAimingState.SlowCharging)
			{
				component.RemoveBuff(TsSlowAimSoundBuffId, -1, "TsTaskTurretAiming ManageAimSoundBuff Remove SlowCharging");
			}
			if (TsFastAimSoundBuffId > 0 && currentState != ETurretAimingState.FastCharging && currentState != ETurretAimingState.Locked)
			{
				component.RemoveBuff(TsFastAimSoundBuffId, -1, "TsTaskTurretAiming ManageAimSoundBuff Remove FastCharging");
			}
			if (currentState == ETurretAimingState.SlowCharging && TsSlowAimSoundBuffId > 0)
			{
				component.AddBuffFromAi(TsAiCombatMessageId, TsSlowAimSoundBuffId, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "TsTaskTurretAiming ManageAimSoundBuff SlowCharging"
				});
			}
			else if (currentState == ETurretAimingState.FastCharging && TsFastAimSoundBuffId > 0)
			{
				component.AddBuffFromAi(TsAiCombatMessageId, TsFastAimSoundBuffId, new AddBuffParam
				{
					InstigatorId = component.CreatureDataId,
					Reason = "TsTaskTurretAiming ManageAimSoundBuff FastCharging"
				});
			}
		}
	}

	private void DebugLog(string message, params (string, object?)[] pairs)
	{
	}

	private void DrawDebugInfo(BaseActorComponent targetActorComponent)
	{
	}

	private void DebugAimAlignment(float deltaSeconds, BaseActorComponent targetActorComponent)
	{
	}

	private (double, double, double, double, double) GetNiagaraDebugMetrics()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		double item = -1.0;
		double item2 = -1.0;
		double item3 = -1.0;
		double item4 = -1.0;
		double item5 = -1.0;
		int? effectHandle = EffectHandle;
		UNiagaraComponent val = ((effectHandle.HasValue && effectHandle.GetValueOrDefault() != 0) ? EffectSystem.Instance.GetSureNiagaraComponent(EffectHandle.Value) : null);
		if (val != null && ((UnrealObject)val).IsValid())
		{
			Vector niagaraComponentLocation = NiagaraComponentLocation;
			FVectorDouble val2 = ((USceneComponent)val).D_K2_GetComponentLocation();
			niagaraComponentLocation.FromUeVector(ref val2);
			DebugNiagaraDirection.DeepCopy(AimLineEndPoint);
			DebugNiagaraDirection.SubtractionEqual(NiagaraComponentLocation);
			if (DebugNiagaraDirection.Normalize(9.99999993922529E-09))
			{
				item = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(TmpWorldSightDir), Vector.op_Implicit(DebugNiagaraDirection));
				item2 = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(SocketForward), Vector.op_Implicit(DebugNiagaraDirection));
				Vector debugNiagaraForward = DebugNiagaraForward;
				val2 = ((USceneComponent)val).D_GetForwardVector();
				debugNiagaraForward.FromUeVector(ref val2);
				if (DebugNiagaraForward.Normalize(9.99999993922529E-09))
				{
					item3 = MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(DebugNiagaraForward), Vector.op_Implicit(DebugNiagaraDirection));
				}
			}
			item4 = Vector.Dist(SocketLocation, NiagaraComponentLocation);
			item5 = Vector.Dist(NiagaraComponentLocation, AimLineEndPoint);
		}
		return (item, item2, item3, item4, item5);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurretAiming.TsTaskTurretAiming_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTurretAiming()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTurretAiming(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTurretAiming(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}

	static TsTaskTurretAiming()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
	}
}
