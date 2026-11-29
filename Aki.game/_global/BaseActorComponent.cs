using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class BaseActorComponent : EntityComponent
{
	public BaseMoveComponent? MoveComp;

	public VehicleMoveComponent? VehicleMoveComp;

	protected AActor? ActorInternal;

	protected Nullable CachedActorTransform;

	protected readonly Vector CachedActorLocation = Vector.Create();

	protected readonly Rotator CachedActorRotation = Rotator.Create(0f, 0f, 0f);

	protected readonly Vector CachedActorScale = Vector.Create();

	protected readonly Quat CachedActorQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected readonly Vector CachedActorForward = Vector.Create(1.0, 0.0, 0.0);

	protected readonly Vector CachedActorRight = Vector.Create(0.0, 1.0, 0.0);

	protected readonly Vector CachedActorUp = Vector.Create(0.0, 0.0, 1.0);

	protected readonly Vector CachedActorGravityDirect = Vector.Create(0.0, 0.0, -1.0);

	protected bool? CachedActorInitNotStandardGravity;

	protected Rotator? CachedActorInitGravityRotation;

	protected int CachedLocationTime = -1;

	protected int CachedForwardTime = -1;

	protected int CachedScaleTime = -1;

	protected int CachedRotationTime = -1;

	protected int CachedTransformTime = -1;

	protected int CachedRightTime = -1;

	protected int CachedUpTime = -1;

	protected int CachedVelocityTime = -1;

	protected readonly Vector CachedActorVelocity = Vector.Create(0.0, 0.0, 0.0);

	protected int CachedGravityDirectTime = -1;

	protected readonly Vector CachedDesiredActorLocation = Vector.Create();

	protected bool IsChangingLocation;

	protected CreatureDataComponent? CreatureDataInternal;

	public ActorDebugMovementComponent? DebugMovementComp;

	private bool LogicAutonomous = true;

	private bool MoveAutonomous = true;

	protected bool IsInSequenceBinding;

	[UnResetProperty]
	public DisableEntityHandle? DisableActorHandle;

	[UnResetProperty]
	public DisableEntityHandle? DisableCollisionHandle;

	private int? ActorHandleForCommon;

	private int? CollisionHandleForCommon;

	private int? TickHandleForCommon;

	private int? ActorHandleForEntityDisable;

	private int? CollisionHandleForEntityDisable;

	public Vector LastActorLocation = Vector.Create();

	public Rotator LastActorRotation = Rotator.Create();

	public Vector SimulatedVelocity = Vector.Create();

	public float SimulatedRotYawSpeed;

	private EntityHandle? Handle;

	public bool IsRoleAndCtrlByMe;

	protected float RadiusInternal;

	protected float HalfHeightInternal;

	protected float DefaultRadiusInternal;

	protected float DefaultHalfHeightInternal;

	private readonly HashSet<EForbidSettingLocAndRotReason> ForbidSettingLocSet = new HashSet<EForbidSettingLocAndRotReason>();

	private readonly HashSet<EForbidSettingLocAndRotReason> ForbidSettingRotSet = new HashSet<EForbidSettingLocAndRotReason>();

	public BasePlatform? OwnedBasePlatform;

	public Dictionary<string, string> ReplaceEffectMap = new Dictionary<string, string>();

	public Dictionary<string, string> ReplaceMontageMap = new Dictionary<string, string>();

	[StaticVariableRuleIgnore]
	private static readonly HashSet<AStaticMeshActor> AllDebugCubes = new HashSet<AStaticMeshActor>();

	[StaticVariableRuleIgnore]
	private static bool AllDebugCubesVisible = false;

	[StaticVariableRuleIgnore]
	private static UMaterialInterface? DebugCubeMaterialCache = null;

	private AStaticMeshActor? DebugPositionCube;

	private AStaticMeshActor? DebugFootCube;

	private AStaticMeshActor? DebugForwardCube;

	public float ScaledRadius => (float)((double)RadiusInternal * ActorScaleProxy.X);

	public float Radius => RadiusInternal;

	public float ScaledHalfHeight => (float)((double)HalfHeightInternal * ActorScaleProxy.Z);

	public float HalfHeight => HalfHeightInternal;

	public float DefaultRadius => DefaultRadiusInternal;

	public float DefaultHalfHeight => DefaultHalfHeightInternal;

	public bool IsAutonomousProxy => LogicAutonomous;

	public bool IsMoveAutonomousProxy => MoveAutonomous;

	public CreatureDataComponent CreatureData => CreatureDataInternal;

	public FQuat ActorQuat
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorQuatProxy.ToUeQuat();
		}
	}

	public Quat ActorQuatProxy
	{
		get
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (CachedRotationTime < Time.Instance.Frame)
			{
				AActor? actorInternal = ActorInternal;
				if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
				{
					CachedRotationTime = Time.Instance.Frame;
					Rotator cachedActorRotation = CachedActorRotation;
					FRotator val = ActorInternal.K2_GetActorRotation();
					cachedActorRotation.DeepCopy(ref val);
					CachedActorRotation.Quaternion(CachedActorQuat);
				}
			}
			return CachedActorQuat;
		}
	}

	public Rotator ActorRotationProxy
	{
		get
		{
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (CachedRotationTime < Time.Instance.Frame)
			{
				AActor? actorInternal = ActorInternal;
				if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
				{
					CachedRotationTime = Time.Instance.Frame;
					Rotator cachedActorRotation = CachedActorRotation;
					FRotator val = ActorInternal.K2_GetActorRotation();
					cachedActorRotation.DeepCopy(ref val);
					CachedActorRotation.Quaternion(CachedActorQuat);
				}
			}
			return CachedActorRotation;
		}
	}

	public FRotator ActorRotation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorRotationProxy.ToUeRotator();
		}
	}

	public Vector ActorScaleProxy
	{
		get
		{
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			if (CachedScaleTime <= 0)
			{
				AActor? actorInternal = ActorInternal;
				if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
				{
					CachedScaleTime = 1;
					Vector cachedActorScale = CachedActorScale;
					FVectorDouble val = ActorInternal.D_GetActorScale3D();
					cachedActorScale.FromUeVector(ref val);
				}
			}
			return CachedActorScale;
		}
	}

	public FVectorDouble ActorScale
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorScaleProxy.ToUeVector(false);
		}
	}

	public Nullable ActorTransformOrNull
	{
		get
		{
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			if (CachedTransformTime < Time.Instance.Frame)
			{
				AActor? actorInternal = ActorInternal;
				if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
				{
					CachedTransformTime = Time.Instance.Frame;
					CachedActorTransform = ActorInternal.D_GetTransform();
				}
			}
			return CachedActorTransform;
		}
	}

	public FTransformDouble ActorTransform
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			return ActorTransformOrNull ?? new FTransformDouble();
		}
	}

	public FVectorDouble ActorLocation
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorLocationProxy.ToUeVector(false);
		}
	}

	public virtual Vector ActorLocationProxy
	{
		get
		{
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			if (IsChangingLocation)
			{
				return CachedDesiredActorLocation;
			}
			if (CachedLocationTime < Time.Instance.Frame)
			{
				AActor? actorInternal = ActorInternal;
				if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
				{
					CachedLocationTime = Time.Instance.Frame;
					Vector cachedActorLocation = CachedActorLocation;
					FVectorDouble val = ActorInternal.D_K2_GetActorLocation();
					cachedActorLocation.FromUeVector(ref val);
				}
			}
			return CachedActorLocation;
		}
	}

	public Vector ActorLocationProxyNoUpdate
	{
		get
		{
			if (CachedLocationTime <= 0)
			{
				return ActorLocationProxy;
			}
			return CachedActorLocation;
		}
	}

	public Vector ActorForwardProxy
	{
		get
		{
			if (CachedForwardTime < Time.Instance.Frame)
			{
				CachedForwardTime = Time.Instance.Frame;
				ActorQuatProxy.RotateVector(Vector.ForwardVectorProxy, CachedActorForward);
			}
			return CachedActorForward;
		}
	}

	public FVectorDouble ActorRight
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorRightProxy.ToUeVector(false);
		}
	}

	public Vector ActorRightProxy
	{
		get
		{
			if (CachedRightTime < Time.Instance.Frame)
			{
				CachedRightTime = Time.Instance.Frame;
				ActorQuatProxy.RotateVector(Vector.RightVectorProxy, CachedActorRight);
			}
			return CachedActorRight;
		}
	}

	public FVectorDouble ActorForward
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorForwardProxy.ToUeVector(false);
		}
	}

	public Vector ActorUpProxy
	{
		get
		{
			if (CachedUpTime < Time.Instance.Frame)
			{
				CachedUpTime = Time.Instance.Frame;
				ActorQuatProxy.RotateVector(Vector.UpVectorProxy, CachedActorUp);
			}
			return CachedActorUp;
		}
	}

	public FVectorDouble ActorUp
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorUpProxy.ToUeVector(false);
		}
	}

	public virtual Vector ActorGravityDirectProxy
	{
		get
		{
			if (CachedGravityDirectTime < Time.Instance.Frame)
			{
				CachedGravityDirectTime = Time.Instance.Frame;
				if (VehicleMoveComp != null)
				{
					CachedActorGravityDirect.DeepCopy(VehicleMoveComp.GravityDirect);
				}
				else if (MoveComp != null)
				{
					CachedActorGravityDirect.DeepCopy(MoveComp.GravityDirect);
				}
				else
				{
					Vector initGravityDirection = CreatureData.GetInitGravityDirection();
					if (initGravityDirection != null)
					{
						CachedActorGravityDirect.FromConfigVector((IVector)(object)initGravityDirection);
					}
				}
			}
			return CachedActorGravityDirect;
		}
	}

	public FVectorDouble ActorGravityDirection
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return ActorGravityDirectProxy.ToUeVector(false);
		}
	}

	public bool ActorInitNotStandardGravity
	{
		get
		{
			if (!CachedActorInitNotStandardGravity.HasValue)
			{
				InitCacheGravityRotation();
			}
			return CachedActorInitNotStandardGravity.Value;
		}
	}

	public Rotator ActorInitGravityRotationProxy
	{
		get
		{
			if (CachedActorInitGravityRotation == null)
			{
				InitCacheGravityRotation();
			}
			return CachedActorInitGravityRotation;
		}
	}

	public FRotator ActorInitGravityRotation
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (CachedActorInitGravityRotation == null)
			{
				InitCacheGravityRotation();
			}
			return CachedActorInitGravityRotation.ToUeRotator();
		}
	}

	public AActor? Owner
	{
		get
		{
			AActor? actorInternal = ActorInternal;
			if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
			{
				return null;
			}
			return ActorInternal;
		}
	}

	[Obsolete("非安全获取速度，需要提前校验ActorInternal, 或者使用SafeActorVelocityProxy")]
	public Vector ActorVelocityProxy
	{
		get
		{
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			if (CachedVelocityTime < Time.Instance.Frame)
			{
				CachedVelocityTime = Time.Instance.Frame;
				Vector cachedActorVelocity = CachedActorVelocity;
				FVectorDouble val = ActorInternal.D_GetVelocity();
				cachedActorVelocity.DeepCopy(ref val);
			}
			return CachedActorVelocity;
		}
	}

	public FVector ActorVelocity
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return ActorVelocityProxy.ToUeVectorOld();
		}
	}

	public Vector? SafeActorVelocityProxy
	{
		get
		{
			AActor? actorInternal = ActorInternal;
			if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
			{
				return null;
			}
			return ActorVelocityProxy;
		}
	}

	public virtual USkeletalMeshComponent? SkeletalMesh => null;

	public override bool NeedCreateInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected virtual void InitSizeInternal()
	{
	}

	protected override bool OnCreate(IEntityArgs? args = null)
	{
		DisableActorHandle = new DisableEntityHandle("SetActorHiddenInGame");
		DisableCollisionHandle = new DisableEntityHandle("SetActorEnableCollision");
		return true;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CachedActorForward.Set(1.0, 0.0, 0.0);
		CachedActorRight.Set(0.0, 1.0, 0.0);
		CachedActorUp.Set(0.0, 0.0, 1.0);
		return true;
	}

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		VehicleMoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		Handle = CreatureModel.Instance.GetEntityById(((ObjectBase)((EntityComponent)this).Entity).Id);
		return true;
	}

	protected override void OnActivate()
	{
		ActorInternal.Kuro_SetRole((EKuroNetRole)((!MoveAutonomous) ? 1 : 2));
		LastActorLocation.DeepCopy(ActorLocationProxy);
		LastActorRotation.DeepCopy(ActorRotationProxy);
		ActorInternal.SetActorHiddenInGame(!DisableActorHandle.Empty);
		ActorInternal.SetActorEnableCollision(DisableCollisionHandle.Empty);
	}

	protected override bool OnEnd()
	{
		ClearDebugLocationCube();
		return true;
	}

	public virtual void SetAutonomous(bool logicAutonomous, bool? moveAutonomous = null)
	{
		LogicAutonomous = logicAutonomous;
		SetMoveAutonomous(moveAutonomous ?? logicAutonomous, "切换逻辑主控");
	}

	protected virtual void SetMoveAutonomous(bool moveAutonomous, string reason = "")
	{
		MoveAutonomous = moveAutonomous;
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null)
		{
			actorInternal.Kuro_SetRole((EKuroNetRole)((!MoveAutonomous) ? 1 : 2));
		}
	}

	public virtual void SetMoveControlled(bool controlled, double maxControlTime = 2.0, string reason = "")
	{
		SetMoveAutonomous(controlled, reason);
	}

	public virtual void ResetMoveControlled(string reason = "")
	{
		SetMoveAutonomous(IsAutonomousProxy, reason);
	}

	protected bool InitCreatureData()
	{
		CreatureDataInternal = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		CreatureDataComponent? creatureDataInternal = CreatureDataInternal;
		if (creatureDataInternal == null || !((EntityComponent)creatureDataInternal).Valid)
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)3, "creature数据加载失败。", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	[Conditional("NO_SUPPORT")]
	protected void SetCachedActorLocationWritable(bool canWrite)
	{
		_ = GlobalData.IsPlayInEditor;
	}

	private void InitCacheGravityRotation()
	{
		Vector initGravityDirection = CreatureData.GetInitGravityDirection();
		if (initGravityDirection != null)
		{
			Vector val = Vector.Create();
			val.FromConfigVector((IVector)(object)initGravityDirection);
			if (val.Normalize(9.99999993922529E-09) && !MathUtils.Instance.IsNearlyEqual((double)initGravityDirection.Z, -1.0, (double?)null))
			{
				Vector val2 = Vector.Create();
				Quat val3 = Quat.Create(0.0, 0.0, 0.0, 1.0);
				val.UnaryNegation(val2);
				if (Math.Abs(val2.DotProduct(Vector.ForwardVectorProxy)) < 0.9999)
				{
					MathUtils.Instance.LookRotationUpFirst(Vector.ForwardVectorProxy, val2, (object)val3);
				}
				else
				{
					MathUtils.Instance.LookRotationUpFirst(Vector.UpVectorProxy, val2, (object)val3);
				}
				CachedActorInitNotStandardGravity = true;
				CachedActorInitGravityRotation = val3.Rotator((Rotator)null);
				return;
			}
		}
		CachedActorInitNotStandardGravity = false;
		CachedActorInitGravityRotation = Rotator.Create(0f, 0f, 0f);
	}

	public virtual float GetRadius()
	{
		return 0f;
	}

	public virtual bool HasMesh()
	{
		return false;
	}

	protected virtual void OnTeleport()
	{
		LastActorLocation.DeepCopy(ActorLocationProxy);
		LastActorRotation.DeepCopy(ActorRotationProxy);
	}

	public virtual bool SetActorLocation(FVectorDouble value, string context = "unknown", bool sweep = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsValidVector((IVector)(object)value, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorLocation的value无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		bool result = false;
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			CachedDesiredActorLocation.FromUeVector(ref value);
			IsChangingLocation = true;
			result = ActorInternal.D_K2_SetActorLocation(value, sweep, ref WorldGlobal.SweepHitResult, true);
			IsChangingLocation = false;
			CheckIsForbidSettingLocAndRot(Loc: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".SetActorLocation", (EKDMRecordType)1);
			}
		}
		ResetLocationCachedTime();
		OnTeleport();
		AActor? actorInternal2 = ActorInternal;
		if (actorInternal2 != null && ((UnrealObject)actorInternal2).IsValid() && SundryModel.Instance.SceneCheckOn)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("location:", value);
			buffer2[1] = ("owner", Owner);
			instance2.Error((ELogModule)86, (ELogAuthor)58, "[SetActorLocation]", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return result;
	}

	public virtual bool SetActorLocationNoTeleport(FVectorDouble value, string context = "unknown", bool sweep = true)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsValidVector((IVector)(object)value, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorLocation的value无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		bool result = false;
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			CachedDesiredActorLocation.FromUeVector(ref value);
			IsChangingLocation = true;
			result = ActorInternal.D_K2_SetActorLocation(value, sweep, ref WorldGlobal.SweepHitResult, true);
			IsChangingLocation = false;
			CheckIsForbidSettingLocAndRot(Loc: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".SetActorLocation", (EKDMRecordType)1);
			}
		}
		ResetLocationCachedTime();
		AActor? actorInternal2 = ActorInternal;
		if (actorInternal2 != null && ((UnrealObject)actorInternal2).IsValid() && SundryModel.Instance.SceneCheckOn)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("location:", value);
			buffer2[1] = ("owner", Owner);
			instance2.Error((ELogModule)86, (ELogAuthor)58, "[SetActorLocation]", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return result;
	}

	public virtual bool TeleportTo(FVectorDouble location, FRotator rotator, string context = "unknown")
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000) || !MathUtils.Instance.IsValidRotator((IRotator)(object)rotator, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("location", location);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "TeleportTo的location无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		bool result = false;
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			CachedDesiredActorLocation.FromUeVector(ref location);
			IsChangingLocation = true;
			result = ActorInternal.D_K2_KuroTeleportTo(location, rotator);
			IsChangingLocation = false;
			CheckIsForbidSettingLocAndRot(Loc: true, Rot: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".TeleportTo", (EKDMRecordType)1, noInspection: true);
			}
		}
		ResetLocationCachedTime();
		OnTeleport();
		AActor? actorInternal2 = ActorInternal;
		if (actorInternal2 != null && ((UnrealObject)actorInternal2).IsValid() && SundryModel.Instance.SceneCheckOn)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("location:", location);
			buffer2[1] = ("owner", Owner);
			instance2.Error((ELogModule)86, (ELogAuthor)58, "[TeleportTo]", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return result;
	}

	public void ResetLocationCachedTime()
	{
		CachedTransformTime = -1;
		CachedLocationTime = -1;
	}

	public virtual bool SetActorRotation(FRotator value, string context = "unknown", bool sweep = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			result = ActorInternal.K2_KuroSetActorRotation(value, sweep, false, false);
			CheckIsForbidSettingLocAndRot(Loc: false, Rot: true);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".SetActorRotation", (EKDMRecordType)1);
			}
		}
		ResetRotationCachedTime();
		return result;
	}

	public void ResetRotationCachedTime()
	{
		CachedTransformTime = 0;
		CachedRotationTime = 0;
		CachedUpTime = 0;
		CachedRightTime = 0;
		CachedForwardTime = 0;
	}

	public virtual bool SetActorLocationAndRotation(FVectorDouble location, FRotator rotation, string context = "unknown", bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("location", location);
			buffer[1] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorLocationAndRotation的location无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		CachedDesiredActorLocation.FromUeVector(ref location);
		IsChangingLocation = true;
		bool result = ActorInternal.D_K2_SetActorLocationAndRotation(location, rotation, sweep, ref WorldGlobal.SweepHitResult, true);
		IsChangingLocation = false;
		ResetTransformCachedTime();
		OnTeleport();
		CheckIsForbidSettingLocAndRot(Loc: true, Rot: true);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorLocationAndRotation", (EKDMRecordType)1);
		}
		if (SundryModel.Instance.SceneCheckOn)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("location:", location);
			buffer2[1] = ("rotation:", rotation);
			buffer2[2] = ("owner", Owner);
			instance2.Error((ELogModule)86, (ELogAuthor)58, "[SetActorLocationAndRotation]", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return result;
	}

	public virtual bool SetActorTransform(FTransformDouble value, string context = "unknown", bool sweep = true, ESetRotationPriority? priority = null)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		FVectorDouble location = value.GetLocation();
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("value", value);
			buffer[1] = ("Location", location);
			buffer[2] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "SetActorTransform的value参数", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Vector cachedDesiredActorLocation = CachedDesiredActorLocation;
		FVectorDouble location2 = value.GetLocation();
		cachedDesiredActorLocation.FromUeVector(ref location2);
		if (ActorLocationProxy.Equals(CachedDesiredActorLocation, 9.999999747378752E-05))
		{
			FQuat rotation = value.GetRotation();
			flag = SetActorRotation(rotation.Rotator(), context, sweep);
		}
		else
		{
			IsChangingLocation = true;
			flag = ActorInternal.D_K2_SetActorTransform(ref value, sweep, ref WorldGlobal.SweepHitResult, true);
			IsChangingLocation = false;
		}
		CheckIsForbidSettingLocAndRot(Loc: true, Rot: true);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorTransform", (EKDMRecordType)1);
		}
		ResetTransformCachedTime();
		OnTeleport();
		return flag;
	}

	public virtual void AddActorWorldOffset(FVectorDouble offset, string context = "unknown", bool sweep = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			ActorInternal.D_K2_AddActorWorldOffset(offset, sweep, ref WorldGlobal.SweepHitResult, false);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffset", (EKDMRecordType)1);
			}
			ResetLocationCachedTime();
		}
	}

	public virtual void AddActorLocalOffset(FVectorDouble offset, string context = "unknown", bool sweep = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			ActorInternal.D_K2_AddActorLocalOffset(offset, sweep, ref WorldGlobal.SweepHitResult, false);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorLocalOffset", (EKDMRecordType)1);
			}
			ResetLocationCachedTime();
		}
	}

	public virtual void AddActorWorldRotation(FRotator rotation, string context = "unknown", bool sweep = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsForbidSettingLocAndRot(Loc: false, Rot: true))
		{
			ActorInternal.K2_AddActorWorldRotation(rotation, sweep, ref WorldGlobal.SweepHitResult, false);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldRotation", (EKDMRecordType)1);
			}
			ResetRotationCachedTime();
		}
	}

	public virtual void AddActorLocalRotation(FRotator rotation, string context = "unknown", bool sweep = false)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsForbidSettingLocAndRot(Loc: false, Rot: true))
		{
			ActorInternal.K2_AddActorLocalRotation(rotation, sweep, ref WorldGlobal.SweepHitResult, false);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorLocalRotation", (EKDMRecordType)1);
			}
			ResetRotationCachedTime();
		}
	}

	public virtual void AddActorWorldOffsetAndQuat(FVectorDouble offset, FQuat quatOffset, string context = "unknown", bool sweep = true)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			ActorInternal.D_K2_AddActorWorldOffset(offset, sweep, ref WorldGlobal.SweepHitResult, false);
			ActorInternal.K2_AddActorWorldRotation(quatOffset.Rotator(), sweep, ref WorldGlobal.SweepHitResult, false);
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffsetAndQuat", (EKDMRecordType)1);
			}
			ResetTransformCachedTime();
		}
	}

	protected void ResetTransformCachedTime()
	{
		CachedTransformTime = 0;
		CachedLocationTime = 0;
		CachedRotationTime = 0;
		CachedUpTime = 0;
		CachedRightTime = 0;
		CachedForwardTime = 0;
		CachedGravityDirectTime = 0;
		MoveComp?.ResetCharTraceHeight();
	}

	public void ResetAllCachedTime()
	{
		CachedTransformTime = -1;
		CachedLocationTime = -1;
		CachedRotationTime = -1;
		CachedUpTime = -1;
		CachedRightTime = -1;
		CachedForwardTime = -1;
		CachedVelocityTime = -1;
		CachedGravityDirectTime = -1;
		MoveComp?.ResetCharTraceHeight();
	}

	public void ResetCachedVelocityTime()
	{
		CachedVelocityTime = -1;
	}

	public void ResetGravityRelatedCachedTime()
	{
		CachedGravityDirectTime = -1;
	}

	private void SetForbidSettingLocAndRotInternal(bool forbid, EForbidSettingLocAndRotReason reason, HashSet<EForbidSettingLocAndRotReason> target)
	{
		if (forbid)
		{
			target.Add(reason);
		}
		else
		{
			target.Remove(reason);
		}
	}

	public void SetForbidSettingLocAndRot(bool forbid, EForbidSettingLocAndRotReason reason)
	{
		switch (ForbidSettingLocAndRotTypeDefines.Values[(int)reason])
		{
		case EForbidSettingLocAndRotType.Location:
			SetForbidSettingLocAndRotInternal(forbid, reason, ForbidSettingLocSet);
			break;
		case EForbidSettingLocAndRotType.Rotation:
			SetForbidSettingLocAndRotInternal(forbid, reason, ForbidSettingRotSet);
			break;
		case EForbidSettingLocAndRotType.Both:
			SetForbidSettingLocAndRotInternal(forbid, reason, ForbidSettingLocSet);
			SetForbidSettingLocAndRotInternal(forbid, reason, ForbidSettingRotSet);
			break;
		case (EForbidSettingLocAndRotType)3:
			break;
		}
	}

	protected bool CheckIsForbidSettingLocAndRot(bool Loc = false, bool Rot = false, bool Debug = true)
	{
		bool num = (ForbidSettingRotSet.Count > 0) & Rot;
		bool flag = (ForbidSettingLocSet.Count > 0) & Loc;
		if (!num && !flag)
		{
			return false;
		}
		if (Debug)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", CreatureData.GetPbDataId());
			buffer[1] = ("CreatureId", CreatureData.GetCreatureDataId());
			buffer[2] = ("TargetLoc", ActorLocationProxy);
			buffer[3] = ("TargetRot", ActorRotationProxy);
			instance.Error((ELogModule)86, (ELogAuthor)51, "[BaseActorComp] 检测到异常的设置位置或旋转行为", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	protected virtual void OnSetActorActive(bool active, string? reason = null)
	{
		if (active)
		{
			EnableActor(ActorHandleForEntityDisable.Value);
			EnableCollision(CollisionHandleForEntityDisable.Value);
			ActorHandleForEntityDisable = null;
			CollisionHandleForEntityDisable = null;
		}
		else
		{
			ActorHandleForEntityDisable = DisableActor(reason);
			CollisionHandleForEntityDisable = DisableCollision(reason);
		}
	}

	public void SetSequenceBinding(bool inEnable)
	{
		IsInSequenceBinding = inEnable;
	}

	public bool GetSequenceBinding()
	{
		return IsInSequenceBinding;
	}

	public int DisableActor(string reason)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int num = DisableActorHandle.Disable(reason, ((object)this).GetType().Name);
		CreatureController instance = CreatureController.Instance;
		Nullable val = CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", num);
			buffer[3] = ("Reason", reason);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "DisableActor", (ReadOnlySpan<(string, object)>)buffer);
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return num;
		}
		if (ActorInternal.bHidden)
		{
			return num;
		}
		ActorInternal.SetActorHiddenInGame(true);
		EventSystem.Instance.Emit(EEventName.OnSetActorHidden, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: false);
		if (Handle != null)
		{
			EventSystem.Instance.EmitWithTarget(Handle, EEventName.OnSetActorHidden, ((ObjectBase)((EntityComponent)this).Entity).Id, p2: false);
		}
		return num;
	}

	public int DisableCollision(string reason)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		int num = DisableCollisionHandle.Disable(reason, ((object)this).GetType().Name);
		CreatureController instance = CreatureController.Instance;
		Nullable val = CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", num);
			buffer[3] = ("Reason", reason);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "DisableCollision", (ReadOnlySpan<(string, object)>)buffer);
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return num;
		}
		ActorInternal.SetActorEnableCollision(false);
		return num;
	}

	public bool EnableActor(int handle)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		CreatureController instance = CreatureController.Instance;
		Nullable val = CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", handle);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "EnableActor", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = DisableActorHandle.Enable(handle, ((object)this).GetType().Name);
		if (!flag)
		{
			return flag;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return flag;
		}
		if (ActorInternal.bHidden == !DisableActorHandle.Empty)
		{
			return flag;
		}
		EventSystem.Instance.EmitWithTarget(CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity), EEventName.OnPreSetActorHidden, ((ObjectBase)((EntityComponent)this).Entity).Id, DisableActorHandle.Empty);
		if (((EntityComponent)this).Entity.GetComponent<UeSkeletalTickManageComponent>() != null)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				AActor? actorInternal2 = ActorInternal;
				if (actorInternal2 != null && ((UnrealObject)actorInternal2).IsValid())
				{
					SetVisible();
				}
			}), (Stat)null, (string)null);
		}
		else
		{
			SetVisible();
		}
		return flag;
		void SetVisible()
		{
			bool empty = DisableActorHandle.Empty;
			ActorInternal.SetActorHiddenInGame(!empty);
			EventSystem.Instance.Emit(EEventName.OnSetActorHidden, ((ObjectBase)((EntityComponent)this).Entity).Id, empty);
			if (Handle != null)
			{
				EventSystem.Instance.EmitWithTarget(Handle, EEventName.OnSetActorHidden, ((ObjectBase)((EntityComponent)this).Entity).Id, empty);
			}
		}
	}

	public bool EnableCollision(int handle)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		CreatureController instance = CreatureController.Instance;
		Nullable val = CreatureData?.GetEntityType();
		if (instance.CheckEnableEntityLog(val.HasValue ? new Nullable(OneOf<EEntityType, EntityHandle>.op_Implicit(val.GetValueOrDefault())) : ((Nullable)null)))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureData?.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData?.GetPbDataId());
			buffer[2] = ("Handle", handle);
			instance2.Info((ELogModule)9, (ELogAuthor)3, "EnableCollision", (ReadOnlySpan<(string, object)>)buffer);
		}
		bool flag = DisableCollisionHandle.Enable(handle, ((object)this).GetType().Name);
		if (!flag)
		{
			return flag;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return flag;
		}
		ActorInternal.SetActorEnableCollision(DisableCollisionHandle.Empty);
		return flag;
	}

	public string DumpDisableActorInfo()
	{
		return DisableActorHandle.DumpDisableInfo();
	}

	public string DumpDisableCollisionInfo()
	{
		return DisableCollisionHandle.DumpDisableInfo();
	}

	public string DumpDisableTickInfo()
	{
		return ((EntityComponent)this).Entity.GetComponent<UeActorTickManageComponent>()?.DumpDisableTickInfo() ?? "";
	}

	public void SetActorVisible(bool visible, string reason)
	{
		if (!visible)
		{
			if (!ActorHandleForCommon.HasValue)
			{
				ActorHandleForCommon = DisableActor(reason);
			}
		}
		else if (ActorHandleForCommon.HasValue)
		{
			EnableActor(ActorHandleForCommon.Value);
			ActorHandleForCommon = null;
		}
	}

	public void SetCollisionEnable(bool enable, string reason)
	{
		if (!enable)
		{
			if (!CollisionHandleForCommon.HasValue)
			{
				CollisionHandleForCommon = DisableCollision(reason);
			}
		}
		else if (CollisionHandleForCommon.HasValue)
		{
			EnableCollision(CollisionHandleForCommon.Value);
			CollisionHandleForCommon = null;
		}
	}

	public void SetTickEnable(bool enable, string reason)
	{
		if (!enable)
		{
			if (!TickHandleForCommon.HasValue)
			{
				TickHandleForCommon = ((EntityComponent)this).Entity.GetComponent<UeActorTickManageComponent>()?.DisableTickWithLog(reason);
			}
		}
		else if (TickHandleForCommon.HasValue)
		{
			((EntityComponent)this).Entity.GetComponent<UeActorTickManageComponent>()?.EnableTickWithLog(TickHandleForCommon.Value, reason);
			TickHandleForCommon = null;
		}
	}

	protected override bool OnClear()
	{
		if (CreatureDataInternal != null)
		{
			CreatureDataInternal.Reset();
			CreatureDataInternal = null;
		}
		DisableActorHandle.Clear();
		DisableCollisionHandle.Clear();
		ResetAllCachedTime();
		return true;
	}

	public virtual FTransformDouble GetSocketTransform(FName socketName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ActorTransform;
	}

	public virtual FVectorDouble GetSocketLocation(FName socketName)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ActorLocation;
	}

	public virtual Vector GetWatchedPoint()
	{
		return ActorLocationProxy;
	}

	public string? GetReplaceEffect(string path)
	{
		return ReplaceEffectMap.GetValueOrDefault(path);
	}

	public void SetReplaceEffect(Dictionary<string, string> map)
	{
		ReplaceEffectMap = map;
	}

	public string? GetReplaceMontage(string path)
	{
		return ReplaceMontageMap.GetValueOrDefault(path);
	}

	public void SetupReplacement(SModelConfig? modelConfig, EntityAssetElement entityAssetElement)
	{
		if ((UnrealScriptStructProxy)(object)modelConfig != (UnrealScriptStructProxy)null)
		{
			string text = ((FSoftObjectPtr)modelConfig.特效替换表).ToAssetPathName();
			if (!string.IsNullOrEmpty(text))
			{
				ReplaceEffectMap = entityAssetElement.MainAsset.SetupReplaceEffect(text);
			}
		}
		if ((UnrealScriptStructProxy)(object)modelConfig != (UnrealScriptStructProxy)null)
		{
			string text2 = ((FSoftObjectPtr)modelConfig.蒙太奇替换表).ToAssetPathName();
			if (!string.IsNullOrEmpty(text2))
			{
				ReplaceMontageMap = entityAssetElement.MainAsset.SetupReplaceMontage(text2);
			}
		}
	}

	public static void RegisterDebugCube(AStaticMeshActor cube)
	{
		AllDebugCubes.Add(cube);
		((AActor)cube).SetActorHiddenInGame(!AllDebugCubesVisible);
	}

	public static void UnregisterDebugCube(AStaticMeshActor cube)
	{
		AllDebugCubes.Remove(cube);
	}

	public static void SetAllDebugCubesVisible(bool visible)
	{
		AllDebugCubesVisible = visible;
		foreach (AStaticMeshActor item in new List<AStaticMeshActor>(AllDebugCubes))
		{
			if (item != null && ((UnrealObject)item).IsValid())
			{
				((AActor)item).SetActorHiddenInGame(!visible);
			}
			else
			{
				AllDebugCubes.Remove(item);
			}
		}
	}

	public static void ApplyDebugCubeMaterial(UStaticMeshComponent meshComp)
	{
		if (DebugCubeMaterialCache == null)
		{
			DebugCubeMaterialCache = ResourceSystem.Instance.Load<UMaterialInterface>("/Game/Aki/UniverseEditor/Res/M_Sphere.M_Sphere", "js_undefined");
		}
		if (DebugCubeMaterialCache != null)
		{
			((UPrimitiveComponent)meshComp).SetMaterial(0, DebugCubeMaterialCache);
		}
	}

	public void ShowDebugLocationCube(bool enable)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		if (!enable)
		{
			ClearDebugLocationCube();
		}
		else
		{
			if (!GlobalData.IsPlayInEditor)
			{
				return;
			}
			AActor? actorInternal = ActorInternal;
			if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
			{
				AStaticMeshActor? debugPositionCube = DebugPositionCube;
				if (debugPositionCube == null || !((UnrealObject)debugPositionCube).IsValid())
				{
					DebugPositionCube = SpawnDebugCube(new FVectorDouble(0.6, 0.6, 0.6), new FVectorDouble(0.0, 0.0, 0.0), followRotation: false);
				}
				AStaticMeshActor? debugFootCube = DebugFootCube;
				if (debugFootCube == null || !((UnrealObject)debugFootCube).IsValid())
				{
					DebugFootCube = SpawnDebugCube(new FVectorDouble(0.3, 0.3, 0.3), new FVectorDouble(0.0, 0.0, (double)(0f - ScaledHalfHeight)), followRotation: false);
				}
				AStaticMeshActor? debugForwardCube = DebugForwardCube;
				if (debugForwardCube == null || !((UnrealObject)debugForwardCube).IsValid())
				{
					DebugForwardCube = SpawnDebugCube(new FVectorDouble(1.2, 0.2, 0.2), new FVectorDouble(80.0, 0.0, 0.0), followRotation: true);
				}
			}
		}
	}

	public void ClearDebugLocationCube()
	{
		AStaticMeshActor? debugPositionCube = DebugPositionCube;
		if (debugPositionCube != null && ((UnrealObject)debugPositionCube).IsValid())
		{
			UnregisterDebugCube(DebugPositionCube);
			((AActor)DebugPositionCube).K2_DestroyActor();
		}
		DebugPositionCube = null;
		AStaticMeshActor? debugFootCube = DebugFootCube;
		if (debugFootCube != null && ((UnrealObject)debugFootCube).IsValid())
		{
			UnregisterDebugCube(DebugFootCube);
			((AActor)DebugFootCube).K2_DestroyActor();
		}
		DebugFootCube = null;
		AStaticMeshActor? debugForwardCube = DebugForwardCube;
		if (debugForwardCube != null && ((UnrealObject)debugForwardCube).IsValid())
		{
			UnregisterDebugCube(DebugForwardCube);
			((AActor)DebugForwardCube).K2_DestroyActor();
		}
		DebugForwardCube = null;
	}

	private AStaticMeshActor? SpawnDebugCube(FVectorDouble scale, FVectorDouble relativeLocation, bool followRotation)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Spawn(AStaticMeshActor.StaticClass(), ActorTransform, (AActor)null);
		AStaticMeshActor val2 = (AStaticMeshActor)(object)((val is AStaticMeshActor) ? val : null);
		if (val2 == null)
		{
			return null;
		}
		UStaticMeshComponent staticMeshComponent = val2.StaticMeshComponent;
		if (staticMeshComponent != null)
		{
			((USceneComponent)staticMeshComponent).SetMobility((EComponentMobility)2);
			staticMeshComponent.SetStaticMesh(ResourceSystem.Instance.Load<UStaticMesh>("/Engine/BasicShapes/Cube.Cube", "js_undefined"));
			((USceneComponent)staticMeshComponent).SetHiddenInGame(false, false);
			ApplyDebugCubeMaterial(staticMeshComponent);
		}
		((AActor)val2).SetActorEnableCollision(false);
		((AActor)val2).SetActorHiddenInGame(false);
		((AActor)val2).D_SetActorScale3D(scale);
		EAttachmentRule val3 = (EAttachmentRule)((!followRotation) ? 1 : 2);
		((AActor)val2).K2_AttachToActor(ActorInternal, FName.NAME_None, (EAttachmentRule)2, val3, (EAttachmentRule)1, true, true);
		((AActor)val2).D_K2_SetActorRelativeLocation(relativeLocation, false, ref WorldGlobal.SweepHitResult, true);
		RegisterDebugCube(val2);
		return val2;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)(object)componentTemplate;
		if (baseActorComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (baseActorComponent.VehicleMoveComp == null)
		{
			VehicleMoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)VehicleMoveComp), "VehicleMoveComp"))
		{
			return false;
		}
		if (baseActorComponent.ActorInternal == null)
		{
			ActorInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorInternal), "ActorInternal"))
		{
			return false;
		}
		CachedActorTransform = baseActorComponent.CachedActorTransform;
		if (baseActorComponent.CachedActorLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorLocation), "CachedActorLocation"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorRotation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorRotation), "CachedActorRotation"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorScale != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorScale), "CachedActorScale"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorQuat != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorQuat), "CachedActorQuat"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorForward != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorForward), "CachedActorForward"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorRight != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorRight), "CachedActorRight"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorUp != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorUp), "CachedActorUp"))
		{
			return false;
		}
		if (baseActorComponent.CachedActorGravityDirect != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorGravityDirect), "CachedActorGravityDirect"))
		{
			return false;
		}
		CachedActorInitNotStandardGravity = baseActorComponent.CachedActorInitNotStandardGravity;
		if (baseActorComponent.CachedActorInitGravityRotation == null)
		{
			CachedActorInitGravityRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorInitGravityRotation), "CachedActorInitGravityRotation"))
		{
			return false;
		}
		CachedLocationTime = baseActorComponent.CachedLocationTime;
		CachedForwardTime = baseActorComponent.CachedForwardTime;
		CachedScaleTime = baseActorComponent.CachedScaleTime;
		CachedRotationTime = baseActorComponent.CachedRotationTime;
		CachedTransformTime = baseActorComponent.CachedTransformTime;
		CachedRightTime = baseActorComponent.CachedRightTime;
		CachedUpTime = baseActorComponent.CachedUpTime;
		CachedVelocityTime = baseActorComponent.CachedVelocityTime;
		if (baseActorComponent.CachedActorVelocity != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedActorVelocity), "CachedActorVelocity"))
		{
			return false;
		}
		CachedGravityDirectTime = baseActorComponent.CachedGravityDirectTime;
		if (baseActorComponent.CachedDesiredActorLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CachedDesiredActorLocation), "CachedDesiredActorLocation"))
		{
			return false;
		}
		IsChangingLocation = baseActorComponent.IsChangingLocation;
		if (baseActorComponent.CreatureDataInternal == null)
		{
			CreatureDataInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataInternal), "CreatureDataInternal"))
		{
			return false;
		}
		if (baseActorComponent.DebugMovementComp == null)
		{
			DebugMovementComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugMovementComp), "DebugMovementComp"))
		{
			return false;
		}
		LogicAutonomous = baseActorComponent.LogicAutonomous;
		MoveAutonomous = baseActorComponent.MoveAutonomous;
		IsInSequenceBinding = baseActorComponent.IsInSequenceBinding;
		ActorHandleForCommon = baseActorComponent.ActorHandleForCommon;
		CollisionHandleForCommon = baseActorComponent.CollisionHandleForCommon;
		TickHandleForCommon = baseActorComponent.TickHandleForCommon;
		ActorHandleForEntityDisable = baseActorComponent.ActorHandleForEntityDisable;
		CollisionHandleForEntityDisable = baseActorComponent.CollisionHandleForEntityDisable;
		if (baseActorComponent.LastActorLocation == null)
		{
			LastActorLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastActorLocation), "LastActorLocation"))
		{
			return false;
		}
		if (baseActorComponent.LastActorRotation == null)
		{
			LastActorRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastActorRotation), "LastActorRotation"))
		{
			return false;
		}
		if (baseActorComponent.SimulatedVelocity == null)
		{
			SimulatedVelocity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SimulatedVelocity), "SimulatedVelocity"))
		{
			return false;
		}
		SimulatedRotYawSpeed = baseActorComponent.SimulatedRotYawSpeed;
		if (baseActorComponent.Handle == null)
		{
			Handle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Handle), "Handle"))
		{
			return false;
		}
		IsRoleAndCtrlByMe = baseActorComponent.IsRoleAndCtrlByMe;
		RadiusInternal = baseActorComponent.RadiusInternal;
		HalfHeightInternal = baseActorComponent.HalfHeightInternal;
		DefaultRadiusInternal = baseActorComponent.DefaultRadiusInternal;
		DefaultHalfHeightInternal = baseActorComponent.DefaultHalfHeightInternal;
		if (baseActorComponent.ForbidSettingLocSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EForbidSettingLocAndRotReason>(ForbidSettingLocSet), "ForbidSettingLocSet"))
		{
			return false;
		}
		if (baseActorComponent.ForbidSettingRotSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<EForbidSettingLocAndRotReason>(ForbidSettingRotSet), "ForbidSettingRotSet"))
		{
			return false;
		}
		if (baseActorComponent.OwnedBasePlatform == null)
		{
			OwnedBasePlatform = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OwnedBasePlatform), "OwnedBasePlatform"))
		{
			return false;
		}
		if (baseActorComponent.ReplaceEffectMap == null)
		{
			ReplaceEffectMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReplaceEffectMap), "ReplaceEffectMap"))
		{
			return false;
		}
		if (baseActorComponent.ReplaceMontageMap == null)
		{
			ReplaceMontageMap = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ReplaceMontageMap), "ReplaceMontageMap"))
		{
			return false;
		}
		if (baseActorComponent.DebugPositionCube == null)
		{
			DebugPositionCube = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugPositionCube), "DebugPositionCube"))
		{
			return false;
		}
		if (baseActorComponent.DebugFootCube == null)
		{
			DebugFootCube = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugFootCube), "DebugFootCube"))
		{
			return false;
		}
		if (baseActorComponent.DebugForwardCube == null)
		{
			DebugForwardCube = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DebugForwardCube), "DebugForwardCube"))
		{
			return false;
		}
		return true;
	}
}
