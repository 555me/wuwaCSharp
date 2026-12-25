using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelGamePlay.FollowShooterHack;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.Render;
using UnrealEngine;
using UnrealEngine.Extension;

public class CharacterActorComponent : BaseCharacterComponent, IStaticVariableResetter
{
	private const string INIT_LOCATION_KEY = "InitLocation";

	private const int MAX_NO_ROTATER_ANGLE = 10;

	private const int PHYSIC_STREAMING_CHECK_PERIOD = 500;

	private const int PHYSIC_STREAMING_CHECK_RANGE = 1000;

	public const int FIX_SPAWN_TRACE_HEIGHT = -60;

	private const int FIX_SWITCH_SPAWN_TRACE_HEIGHT = -80;

	[StaticVariableRuleIgnore]
	private static readonly HashSet<int> FIX_LOCATION_CUSTOM_MOVEMENT_MODES;

	[StaticVariableRuleIgnore]
	private static readonly FName[] oldLockOnPartNames;

	[StaticVariableRuleIgnore]
	private static readonly Quat TmpQuat;

	[StaticVariableRuleIgnore]
	private static bool XRaySkipTranslucentDisabled;

	private AController? DefaultControllerInternal;

	private readonly Vector InputDirectInternal = Vector.Create(0.0, 0.0, 0.0);

	private EInputDirectSpace InputDirectSpaceInternal;

	private readonly Rotator InputRotatorInternal = Rotator.Create(0f, 0f, 0f);

	private readonly Quat InputQuatInternal = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector InputFacingInternal = Vector.Create(1.0, 0.0, 0.0);

	public bool UseControllerRotation;

	protected ENewestInputFacingType NewestInputFacingType;

	public float? OverrideTurnSpeed = 0f;

	private int? DisableKey;

	public bool IsSummonsAndCtrlByMe;

	private readonly Vector FloorLocationInternal = Vector.Create(0.0, 0.0, 0.0);

	private bool IsDefaultCapsuleInternal = true;

	private int CurrentCapsuleSizeHandle;

	private bool IsBossInternal;

	private bool MoveControlledInternal;

	private double MoveControlledRemainTime;

	private bool EnableVoxelDetectionInteral = true;

	private EWanderDirectionType WanderDirectionTypeInternal = EWanderDirectionType.EWanderDirectionType_MAX;

	private TimerHandle? PhysicStreamingWaitTimerId;

	private USkeletalMeshComponent[]? ExtraSkeletalMeshComponents;

	private bool IsCharacterReady;

	public bool IsChangingMeshAnim;

	public bool ShowDebug;

	[StaticVariableRuleIgnore]
	private static readonly Stat StatOnHitEffectLoaded;

	private FunctionRequestProxy<FunctionRequestWithPriority<ESetRotationPriority>>? SetRotationRequestProxy;

	private readonly Vector InputDirectConvertedInternal = Vector.Create(0.0, 0.0, 0.0);

	protected bool IsPartHitInternal;

	private bool FixedBornLocation;

	public bool NeedFixBornLocation = true;

	private static Dictionary<string, Stat>? GetStatMap;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector;

	private readonly Dictionary<string, SPartHitEffect> MapPartHitConf = new Dictionary<string, SPartHitEffect>();

	private readonly Dictionary<string, UPrimitiveComponent> MapPartCollision = new Dictionary<string, UPrimitiveComponent>();

	private BP_PartHitEffect_C? PartHitConf;

	public readonly Dictionary<string, AimPart> AimParts = new Dictionary<string, AimPart>();

	public readonly Dictionary<string, LockOnPart> LockOnParts = new Dictionary<string, LockOnPart>();

	public LockOnConfig? LockOnConfig;

	public CameraLockOnConfig? CameraLockOnConfig;

	public OcclusionDitherConfig? OcclusionDitherConfig;

	public float StartHideDistance;

	public float CompleteHideDistance;

	public float StartDitherValue;

	private readonly List<UPrimitiveComponent> HitEnabledPartComponents = new List<UPrimitiveComponent>();

	private bool HitEnabledPartComponentsDirty = true;

	private readonly Dictionary<string, bool> PartComponentsEnable = new Dictionary<string, bool>();

	private (bool, double) LastInputForwardRight = (false, 0.0);

	public DisableEntityHandle? DisableMeshCollisionEnabledHandle;

	private int? MeshHandleForCollisionEnabled;

	public DisableEntityHandle? DisableMeshCollisionObjectTypeHandle;

	public int? MeshHandleForCollisionType;

	public bool EnableVoxelDetection => EnableVoxelDetectionInteral;

	public bool IsBoss => IsBossInternal;

	public Vector InputDirectProxy => InputDirectInternal;

	public FVectorDouble InputDirect
	{
		get
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			return InputDirectInternal.ToUeVector(false);
		}
	}

	public EInputDirectSpace InputDirectSpace => InputDirectSpaceInternal;

	public Rotator InputRotatorProxy
	{
		get
		{
			if (NewestInputFacingType == ENewestInputFacingType.Facing)
			{
				if (MoveComp == null || MoveComp.IsStandardGravity)
				{
					InputRotatorInternal.Set((float)(Math.Asin(InputFacingInternal.Z) * 57.295780181884766), (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)InputFacingInternal), 0f);
				}
				else
				{
					MoveComp.GravityDirect.Multiply(-1.0, TmpVector);
					MathUtils.Instance.LookRotationForwardFirst(InputFacingInternal, TmpVector, (object)TmpQuat);
					TmpQuat.Rotator(InputRotatorInternal);
				}
				NewestInputFacingType = ENewestInputFacingType.All;
			}
			return InputRotatorInternal;
		}
	}

	public Quat InputQuatProxy
	{
		get
		{
			InputRotatorProxy.Quaternion(InputQuatInternal);
			return InputQuatInternal;
		}
	}

	public Vector InputFacingProxy
	{
		get
		{
			if (NewestInputFacingType == ENewestInputFacingType.Rotator)
			{
				if (MoveComp == null || MoveComp.IsStandardGravity)
				{
					double num = InputRotatorInternal.Pitch * ((float)Math.PI / 180f);
					InputFacingInternal.Z = Math.Sin(num);
					double num2 = Math.Cos(num);
					double num3 = InputRotatorInternal.Yaw * ((float)Math.PI / 180f);
					InputFacingInternal.X = Math.Cos(num3) * num2;
					InputFacingInternal.Y = Math.Sin(num3) * num2;
				}
				else
				{
					InputRotatorInternal.Quaternion(TmpQuat);
					TmpQuat.RotateVector(Vector.ForwardVectorProxy, InputFacingInternal);
				}
				NewestInputFacingType = ENewestInputFacingType.All;
			}
			return InputFacingInternal;
		}
	}

	public bool IsPartHit => IsPartHitInternal;

	public AController? DefaultController => DefaultControllerInternal;

	public bool IsActorMoveInfoCache
	{
		get
		{
			if (CachedLocationTime >= Time.Instance.Frame && CachedRotationTime >= Time.Instance.Frame)
			{
				return CachedVelocityTime >= Time.Instance.Frame;
			}
			return false;
		}
	}

	public bool IsDefaultCapsule => IsDefaultCapsuleInternal;

	public Vector FloorLocation
	{
		get
		{
			FloorLocationInternal.FromUeVector(ActorLocationProxy);
			GravityUtils.Instance.AddZnInGravityForActor(this, FloorLocationInternal, 0f - ScaledHalfHeight);
			return FloorLocationInternal;
		}
	}

	public EWanderDirectionType WanderDirectionType
	{
		get
		{
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (WanderDirectionTypeInternal == EWanderDirectionType.EWanderDirectionType_MAX)
			{
				SMovementSetting_State sMovementSetting_State = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>()?.MovementData;
				WanderDirectionTypeInternal = (((UnrealScriptStructProxy)(object)sMovementSetting_State != (UnrealScriptStructProxy)null) ? TEnumAsByte<EWanderDirectionType>.op_Implicit(sMovementSetting_State.WanderDirection) : EWanderDirectionType.FBLR);
			}
			return WanderDirectionTypeInternal;
		}
	}

	public override Vector ActorLocationProxy
	{
		get
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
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
					MoveComp?.ResetCharTraceHeight();
					Vector cachedActorLocation = CachedActorLocation;
					FTransformDouble val = ActorInternal.D_GetTransformWithUpdate();
					FVectorDouble location = val.GetLocation();
					cachedActorLocation.FromUeVector(ref location);
				}
			}
			return CachedActorLocation;
		}
	}

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	static CharacterActorComponent()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		FIX_LOCATION_CUSTOM_MOVEMENT_MODES = new HashSet<int> { 4, 8, 12, 9, 15, 16, 17, 18 };
		oldLockOnPartNames = new FName[10]
		{
			new FName("ViceAimingCase0"),
			new FName("ViceAimingCase1"),
			new FName("ViceAimingCase2"),
			new FName("ViceAimingCase3"),
			new FName("ViceAimingCase4"),
			new FName("ViceAimingCase5"),
			new FName("ViceAimingCase6"),
			new FName("ViceAimingCase7"),
			new FName("ViceAimingCase8"),
			new FName("ViceAimingCase9")
		};
		TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);
		XRaySkipTranslucentDisabled = false;
		StatOnHitEffectLoaded = Stat.Create("OnHitEffectLoaded", "", "");
		GetStatMap = null;
		TmpVector = Vector.Create();
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public void SetEnableVoxelDetection(bool enable, string reason)
	{
		EnableVoxelDetectionInteral = enable;
	}

	public Vector GetInputDirect(EInputDirectSpace space)
	{
		if (space == InputDirectSpaceInternal)
		{
			return InputDirectInternal;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("request", space);
		buffer[1] = ("cached", InputDirectSpaceInternal);
		instance.Warn((ELogModule)29, (ELogAuthor)6, "GetInputDirect 请求坐标系与当前缓存不一致,已进行转换", (ReadOnlySpan<(string, object)>)buffer);
		if (space == EInputDirectSpace.World)
		{
			ActorQuatProxy.RotateVector(InputDirectInternal, InputDirectConvertedInternal);
		}
		else
		{
			ActorQuatProxy.UnRotateVector(InputDirectInternal, InputDirectConvertedInternal);
		}
		return InputDirectConvertedInternal;
	}

	public override bool HasMesh()
	{
		USkeletalMeshComponent? skeletalMesh = SkeletalMesh;
		if (((skeletalMesh != null) ? ((USkinnedMeshComponent)skeletalMesh).SkeletalMesh : null) != null)
		{
			return true;
		}
		return false;
	}

	public void SetInputDirect(OneOf<Vector, FVectorDouble, FVector> value, bool clearGravityDirect = false, EInputDirectSpace space = EInputDirectSpace.World)
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		if (value.IsT1)
		{
			if (!MathUtils.Instance.IsValidVector((IVector)(object)value.AsT1, 100000000))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("x", value.AsT1.X);
				buffer[1] = ("y", value.AsT1.Y);
				buffer[2] = ("z", value.AsT1.Z);
				instance.Error((ELogModule)29, (ELogAuthor)6, "SetInputDirect has NaN", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			TmpVector.DeepCopy(value.AsT1);
			BaseMoveComponent? moveComp = MoveComp;
			if (moveComp != null && moveComp.HasInputMoveLimit())
			{
				MoveComp.GetFixInputMoveDirection((IVector)(object)value.AsT1, TmpVector);
			}
		}
		else if (value.IsT2)
		{
			if (!MathUtils.Instance.IsValidVector((IVector)(object)value.AsT2, 100000000))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("x", value.AsT2.X);
				buffer2[1] = ("y", value.AsT2.Y);
				buffer2[2] = ("z", value.AsT2.Z);
				instance2.Error((ELogModule)29, (ELogAuthor)6, "SetInputDirect has NaN", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
			Vector tmpVector = TmpVector;
			FVectorDouble asT = value.AsT2;
			tmpVector.DeepCopy(ref asT);
			BaseMoveComponent? moveComp2 = MoveComp;
			if (moveComp2 != null && moveComp2.HasInputMoveLimit())
			{
				MoveComp.GetFixInputMoveDirection((IVector)(object)value.AsT2, TmpVector);
			}
		}
		else if (value.IsT3)
		{
			if (!MathUtils.Instance.IsValidVector((IVector)(object)value.AsT3, 100000000))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
				buffer3[0] = ("x", value.AsT3.X);
				buffer3[1] = ("y", value.AsT3.Y);
				buffer3[2] = ("z", value.AsT3.Z);
				instance3.Error((ELogModule)29, (ELogAuthor)6, "SetInputDirect has NaN", (ReadOnlySpan<(string, object)>)buffer3);
				return;
			}
			Vector tmpVector2 = TmpVector;
			FVector asT2 = value.AsT3;
			FVectorDouble asT = FVectorDouble.op_Implicit(ref asT2);
			tmpVector2.DeepCopy(ref asT);
			BaseMoveComponent? moveComp3 = MoveComp;
			if (moveComp3 != null && moveComp3.HasInputMoveLimit())
			{
				MoveComp.GetFixInputMoveDirection((IVector)(object)value.AsT3, TmpVector);
			}
		}
		InputDirectSpaceInternal = space;
		if (clearGravityDirect)
		{
			if (MoveComp == null || MoveComp.IsStandardGravity)
			{
				InputDirectInternal.DeepCopy(TmpVector);
				InputDirectInternal.Z = 0.0;
			}
			else
			{
				Vector.VectorPlaneProject(TmpVector, MoveComp.GravityDirect, InputDirectInternal);
			}
		}
		else
		{
			InputDirectInternal.DeepCopy(TmpVector);
		}
	}

	public void SetInputDirectByNumber(double x, double y, double z, EInputDirectSpace space = EInputDirectSpace.World)
	{
		if (!MathUtils.Instance.IsValidNumbers(x, y, z, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("x", x);
			buffer[1] = ("y", y);
			buffer[2] = ("z", z);
			instance.Error((ELogModule)29, (ELogAuthor)6, "SetInputDirect has NaN", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			InputDirectSpaceInternal = space;
			InputDirectInternal.X = x;
			InputDirectInternal.Y = y;
			InputDirectInternal.Z = z;
		}
	}

	public void SetInputRotator(IRotator value)
	{
		SetInputRotatorByNumber(value.Pitch, value.Yaw, value.Roll);
	}

	public void SetInputRotatorByNumber(float pitch, float yaw, float roll)
	{
		InputRotatorInternal.Pitch = pitch;
		InputRotatorInternal.Yaw = yaw;
		InputRotatorInternal.Roll = roll;
		NewestInputFacingType = ENewestInputFacingType.Rotator;
	}

	public void SetInputFacing(OneOf<IVector, FVector> facing, bool clearGravityDirect = false)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (facing.IsT1)
		{
			InputFacingInternal.DeepCopy(facing.AsT1);
		}
		else if (facing.IsT2)
		{
			Vector inputFacingInternal = InputFacingInternal;
			FVector asT = facing.AsT2;
			FVectorDouble val = FVectorDouble.op_Implicit(ref asT);
			inputFacingInternal.DeepCopy(ref val);
		}
		if (clearGravityDirect)
		{
			if (MoveComp == null || MoveComp.IsStandardGravity)
			{
				InputFacingInternal.Z = 0.0;
			}
			else
			{
				Vector.VectorPlaneProject(InputFacingInternal, MoveComp.GravityDirect, TmpVector);
				InputFacingInternal.DeepCopy(TmpVector);
			}
		}
		if (!InputFacingInternal.Normalize(9.99999993922529E-09))
		{
			InputFacingInternal.DeepCopy(ActorForwardProxy);
		}
		NewestInputFacingType = ENewestInputFacingType.Facing;
	}

	public void SetOverrideTurnSpeed(float? value)
	{
		OverrideTurnSpeed = value;
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		base.OnInitData(args);
		SetRotationRequestProxy = new FunctionRequestProxy<FunctionRequestWithPriority<ESetRotationPriority>>();
		DisableMeshCollisionEnabledHandle = new DisableEntityHandle("SetMeshCollisionEnabled");
		DisableMeshCollisionObjectTypeHandle = new DisableEntityHandle("SetMeshCollisionObjectType");
		if (!InitCreatureData())
		{
			return false;
		}
		return true;
	}

	private static Stat? CreateStat(string prefix)
	{
		if (GetStatMap == null)
		{
			GetStatMap = new Dictionary<string, Stat>();
		}
		Stat val = GetStatMap.GetValueOrDefault(prefix);
		if (val == null)
		{
			val = Stat.Create(prefix, "", "");
			GetStatMap[prefix] = val;
		}
		return val;
	}

	protected override bool OnInit()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected I4, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_034f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_064c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0651: Unknown result type (might be due to invalid IL or missing references)
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		((EntityComponent)this).OnInit();
		EntityType = CreatureData.GetEntityType();
		SubEntityType = CreatureData.GetSubEntityType();
		int modelId = CreatureDataInternal.GetModelId();
		AActor val = InitActorNew(modelId);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ModelId", modelId);
			buffer[2] = ("PbDataId", CreatureData.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)3, "[CharacterActorComponent.OnInit] 加载actor失败。", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!((UnrealUObject)val).IsA(TsBaseCharacter.StaticClass()))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("Name", ((UnrealUObject)val).GetName());
			buffer2[1] = ("Class", ((UnrealUObject)ClassExtension.ToClass(((UnrealUObject)val).GetClass())).GetName());
			buffer2[2] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer2[3] = ("ModelId", modelId);
			buffer2[4] = ("PbDataId", CreatureData.GetPbDataId());
			instance2.Error((ELogModule)29, (ELogAuthor)6, "[CharacterActorComponent.OnInit] Actor不是TsBaseCharacter", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		TsBaseCharacter tsBaseCharacter = val as TsBaseCharacter;
		((AActor)tsBaseCharacter).SetPrimitiveBlueprintTypeName(new FName(CreatureDataInternal.EntityPbModelConfigId));
		SetCamp(tsBaseCharacter);
		tsBaseCharacter.CharacterActorComponent = this;
		tsBaseCharacter.SetEntityId(((ObjectBase)((EntityComponent)this).Entity).Id);
		InitDefaultController((ACharacter)(object)((val is ACharacter) ? val : null));
		ActorInternal = val;
		ActorInternal.OnDestroyed.Add((Action<AActor>)OnActorDestroy);
		IsRoleAndCtrlByMe = false;
		USkeletalMeshComponent mesh = ((ACharacter)tsBaseCharacter).Mesh;
		EEntityType entityType = EntityType;
		switch ((int)entityType)
		{
		case 0:
			if (CreatureModel.Instance.GetPlayerId() == CreatureDataInternal.GetPlayerId())
			{
				tsBaseCharacter.RenderType = ECharacterRenderingType.LocalPlayer;
				IsRoleAndCtrlByMe = true;
			}
			else
			{
				tsBaseCharacter.RenderType = ECharacterRenderingType.RemotePlayer;
			}
			break;
		case 1:
		{
			tsBaseCharacter.RenderType = ECharacterRenderingType.Npc;
			TArray<UActorComponent> val2 = ((AActor)Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
			for (int i = 0; i < val2.Num(); i++)
			{
				UActorComponent val3 = val2.Get(i);
				USkeletalMeshComponent val4 = (USkeletalMeshComponent)(object)((val3 is USkeletalMeshComponent) ? val3 : null);
				if (val4 != null)
				{
					val4.SetEnableOverrideSkeletalMeshScreenSizeCullRatio(true);
					val4.SetSkeletalMeshScreenSizeCullRatio(0.001f);
				}
			}
			break;
		}
		case 2:
			tsBaseCharacter.RenderType = ECharacterRenderingType.Monster;
			if (CreatureModel.Instance.GetPlayerId() == CreatureDataInternal.GetSummonerPlayerId())
			{
				IsSummonsAndCtrlByMe = true;
			}
			if (mesh != null)
			{
				BaseInfoComponent? baseInfo = CreatureData.GetBaseInfo();
				if ((baseInfo != null && baseInfo.Category.MonsterMatchType == (Nullable)0) || CreatureData.GetPbDataId() == 611000008 || CreatureData.GetPbDataId() == 611000009 || CreatureData.GetPbDataId() == 611000010)
				{
					mesh.SetEnableOverrideSkeletalMeshScreenSizeCullRatio(true);
					mesh.SetSkeletalMeshScreenSizeCullRatio(0.004f);
					break;
				}
			}
			if (mesh == null)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
				buffer4[0] = ("Name", ((UnrealUObject)val).GetName());
				buffer4[1] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
				buffer4[2] = ("ModelId", modelId);
				instance4.Error((ELogModule)29, (ELogAuthor)25, "[CharacterActorComponent.OnInit] Monster Actor.Mesh不是SkeletalMeshComponent", (ReadOnlySpan<(string, object)>)buffer4);
			}
			break;
		case 7:
			tsBaseCharacter.RenderType = ECharacterRenderingType.Pet;
			if (CreatureModel.Instance.GetPlayerId() == CreatureDataInternal.GetSummonerPlayerId())
			{
				IsSummonsAndCtrlByMe = true;
			}
			break;
		case 8:
		{
			if (mesh != null)
			{
				mesh.SetEnableOverrideSkeletalMeshScreenSizeCullRatio(true);
				mesh.SetSkeletalMeshScreenSizeCullRatio(0.005f);
				break;
			}
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("Name", ((UnrealUObject)val).GetName());
			buffer3[1] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer3[2] = ("ModelId", modelId);
			instance3.Error((ELogModule)29, (ELogAuthor)25, "[CharacterActorComponent.OnInit] Animal Actor.Mesh不是SkeletalMeshComponent", (ReadOnlySpan<(string, object)>)buffer3);
			break;
		}
		default:
			tsBaseCharacter.RenderType = ECharacterRenderingType.Default;
			break;
		}
		SetActorVisible(visible: false, "[CharacterActorComponent.OnInit] 默认隐藏");
		SetCollisionEnable(enable: false, "[CharacterActorComponent.OnInit] 默认关闭碰撞");
		SetTickEnable(enable: false, "[CharacterActorComponent.OnInit] 默认关闭Tick");
		UCharacterMovementComponent characterMovement = ((ACharacter)Actor).CharacterMovement;
		if (characterMovement != null)
		{
			((UActorComponent)characterMovement).SetKuroOnlyTickOutside(true);
		}
		tsBaseCharacter.FightManager = GlobalData.BpFightManager;
		if (tsBaseCharacter.CharRenderingComponent == null)
		{
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer5 = default;
			buffer5[0] = ("Name", ((UnrealUObject)val).GetName());
			buffer5[1] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer5[2] = ("ModelId", modelId);
			instance5.Error((ELogModule)29, (ELogAuthor)3, "[CharacterActorComponent.OnInit] CharRenderingComponent为空", (ReadOnlySpan<(string, object)>)buffer5);
			return false;
		}
		tsBaseCharacter.CharRenderingComponent.Init(tsBaseCharacter.RenderType);
		if (tsBaseCharacter.RenderType == ECharacterRenderingType.Npc)
		{
			tsBaseCharacter.CharRenderingComponent.UpdateNpcDitherComponent();
		}
		((APawn)tsBaseCharacter).AutoPossessAI = (EAutoPossessAI)3;
		SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorForwardProxy));
		Vector initLocation = CreatureDataInternal.GetInitLocation();
		if (initLocation != null)
		{
			SetInitLocation(OneOf<Vector, FVectorDouble>.op_Implicit(initLocation));
		}
		else
		{
			SetInitLocation(OneOf<Vector, FVectorDouble>.op_Implicit(ActorLocation));
		}
		InitSizeInternal();
		return true;
	}

	public void InitDefaultController(ACharacter actor)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		DefaultControllerInternal = ((APawn)actor).GetController();
		if ((int)EntityType != 0 && (int)EntityType != 7 && (int)EntityType != 1)
		{
			if ((int)EntityType == 8)
			{
				SetDefaultMovementMode(actor);
			}
			return;
		}
		if (DefaultController == null)
		{
			CreateDefaultController(actor);
			return;
		}
		if (!(DefaultController is AAIController))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureData", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ConfigType", CreatureDataInternal.GetEntityConfigType());
			buffer[2] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer[3] = ("DefaultController", ((UnrealUObject)DefaultController).GetName());
			instance.Warn((ELogModule)29, (ELogAuthor)58, "Character初始化的默认Controller基类为非AiController", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (DefaultController is APlayerController)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureData", CreatureDataInternal.GetCreatureDataId());
			buffer2[1] = ("ConfigType", CreatureDataInternal.GetEntityConfigType());
			buffer2[2] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			instance2.Warn((ELogModule)29, (ELogAuthor)58, "Character初始化的默认Controller基类为PlayerController,下场的人将会导致Movement不执行", (ReadOnlySpan<(string, object)>)buffer2);
			if ((object)DefaultController.Pawn == actor)
			{
				DefaultController.Pawn.DetachFromControllerPendingDestroy();
			}
			DefaultControllerInternal = null;
			CreateDefaultController(actor);
		}
	}

	public void SetDefaultMovementMode(ACharacter actor)
	{
		actor.CharacterMovement.SetDefaultMovementMode();
	}

	public void CreateDefaultController(ACharacter actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((APawn)actor).AIControllerClass = TSubclassOf<AController>.op_Implicit(AKuroAIController.StaticClass());
		((APawn)actor).SpawnDefaultController();
		DefaultControllerInternal = ((APawn)actor).GetController();
	}

	private void OnActorDestroy(AActor? actor)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (CreatureDataInternal != null && !CreatureDataInternal.GetRemoveState())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureData", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ConfigType", CreatureDataInternal.GetEntityConfigType());
			buffer[2] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "Entity还没销毁，Actor已经被销毁了，需检查造物点是否会使生成的实体掉出边界外", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public override bool SetActorRotation(FRotator value, string context, bool sweep = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		if (!MathUtils.Instance.IsValidRotator((IRotator)(object)value, 100000000))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)31, "SetActorRotation NaN", default(ReadOnlySpan<(string, object)>));
			return result;
		}
		result = base.SetActorRotation(value, context, sweep);
		CachedActorRotation.DeepCopy(ref value);
		CachedRotationTime = Time.Instance.Frame;
		CachedActorRotation.Quaternion(CachedActorQuat);
		return result;
	}

	public bool SetActorRotationWithPriority(FRotator value, string module, ESetRotationPriority priority, bool clearMeshRotationBuffer = false, bool sweep = false)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		FunctionRequestWithPriority<ESetRotationPriority> functionRequestWithPriority = new FunctionRequestWithPriority<ESetRotationPriority>();
		functionRequestWithPriority.ModuleName = module;
		functionRequestWithPriority.Priority = priority;
		if (SetRotationRequestProxy.DecideCall(functionRequestWithPriority))
		{
			if (ShowDebug)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
				buffer[1] = ("module", module);
				buffer[2] = ("rotation", value);
				buffer[3] = ("oldRotation", ActorRotationProxy);
				instance.Info((ELogModule)9, (ELogAuthor)58, "[CharacterActorComponent.SetActorRotationWithPriority] 修改Rotation", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (clearMeshRotationBuffer)
			{
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.RequestClearMeshRotationBuffer);
			}
			SetActorRotation(value, module, sweep);
			return true;
		}
		return false;
	}

	public override bool SetActorLocationAndRotation(FVectorDouble location, FRotator rotation, string context, bool sweep = false, ESetRotationPriority? priority = null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (!MathUtils.Instance.IsValidVector((IVector)(object)location, 100000000) || !MathUtils.Instance.IsValidRotator((IRotator)(object)rotation, 100000000))
		{
			Log.Instance.Error((ELogModule)9, (ELogAuthor)31, "SetActorLocationAndRotation NaN", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (priority.HasValue)
		{
			FunctionRequestWithPriority<ESetRotationPriority> functionRequestWithPriority = new FunctionRequestWithPriority<ESetRotationPriority>();
			functionRequestWithPriority.ModuleName = context;
			functionRequestWithPriority.Priority = priority.Value;
			flag = (SetRotationRequestProxy.DecideCall(functionRequestWithPriority) ? base.SetActorLocationAndRotation(location, rotation, context, sweep) : base.SetActorLocation(location, context, sweep));
		}
		else
		{
			flag = base.SetActorLocationAndRotation(location, rotation, context, sweep);
		}
		ResetTransformCachedTime();
		OnTeleport();
		return flag;
	}

	public override bool SetActorTransform(FTransformDouble value, string context, bool sweep = true, ESetRotationPriority? priority = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (priority.HasValue)
		{
			FunctionRequestWithPriority<ESetRotationPriority> functionRequestWithPriority = new FunctionRequestWithPriority<ESetRotationPriority>();
			functionRequestWithPriority.ModuleName = context;
			functionRequestWithPriority.Priority = priority.Value;
			if (!SetRotationRequestProxy.DecideCall(functionRequestWithPriority))
			{
				FRotator actorRotation = ActorRotation;
				FQuat val = actorRotation.Quaternion();
				value.SetRotation(ref val);
			}
		}
		return base.SetActorTransform(value, context, sweep);
	}

	public bool SetActorTransformExceptMesh(FTransformDouble value, string context, bool sweep = true, ESetRotationPriority? priority = null)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Vector cachedDesiredActorLocation = CachedDesiredActorLocation;
		FVectorDouble location = value.GetLocation();
		cachedDesiredActorLocation.FromUeVector(ref location);
		IsChangingLocation = true;
		bool result = ((ABaseCharacter)Actor).SetActorTransformExceptSkelMesh(ref value, sweep, ref WorldGlobal.SweepHitResult, true, true);
		IsChangingLocation = false;
		CheckIsForbidSettingLocAndRot(Loc: true, Rot: true);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorTransformExceptMesh", (EKDMRecordType)1);
		}
		ResetTransformCachedTime();
		OnTeleport();
		return result;
	}

	public bool SetActorLocationAndRotationExceptMesh(FVectorDouble location, FRotator rotation, string context, bool sweep = true, ESetRotationPriority? priority = null)
	{
		CachedDesiredActorLocation.FromUeVector(ref location);
		IsChangingLocation = true;
		bool result = ((ABaseCharacter)Actor).SetActorLocationAndRotationExceptSkelMesh(ref location, ref rotation, sweep, ref WorldGlobal.SweepHitResult, true, true);
		IsChangingLocation = false;
		CheckIsForbidSettingLocAndRot(Loc: true, Rot: true);
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".SetActorLocationAndRotationExceptMesh", (EKDMRecordType)1);
		}
		ResetTransformCachedTime();
		return result;
	}

	public void KuroMoveAlongFloor(FVector velocity, float deltaSeconds, string context = "unknown")
	{
		if (!CheckIsForbidSettingLocAndRot(Loc: true))
		{
			((ACharacter)Actor).CharacterMovement.KuroMoveAlongFloor(ref velocity, deltaSeconds);
			ResetLocationCachedTime();
			if (DebugMovementComp != null)
			{
				DebugMovementComp.MarkDebugRecord(context + ".KuroMoveAlongFloor", (EKDMRecordType)1);
			}
		}
	}

	public override void AddActorWorldOffset(FVectorDouble offset, string context = "unknown", bool sweep = true)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (CheckIsForbidSettingLocAndRot(Loc: true))
		{
			return;
		}
		if (!sweep)
		{
			base.AddActorWorldOffset(offset, context, sweep);
			return;
		}
		((ACharacter)Actor).CharacterMovement.D_MoveAdjust(ref offset);
		ResetLocationCachedTime();
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffset", (EKDMRecordType)1);
		}
	}

	public void AddActorWorldOffsetWithReset(FVectorDouble offset, string context = "unknown", bool sweep = true)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (CheckIsForbidSettingLocAndRot(Loc: true))
		{
			return;
		}
		if (!sweep)
		{
			base.AddActorWorldOffset(offset, context, sweep);
			return;
		}
		if (DebugMovementComp != null)
		{
			DebugMovementComp.MarkDebugRecord(context + ".AddActorWorldOffsetWithReset", (EKDMRecordType)1);
		}
		((ACharacter)Actor).CharacterMovement.D_MoveAdjust(ref offset);
		ResetLocationCachedTime();
	}

	protected override bool OnStart()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		AoiController.Instance.AddMonsterSizeTag(((EntityComponent)this).Entity);
		TsBaseCharacter actor = Actor;
		DebugMovementComp = ((EntityComponent)this).Entity.GetComponent<ActorDebugMovementComponent>();
		if (actor == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[2] = ("PlayerId", CreatureDataInternal.GetPlayerId());
			buffer[3] = ("PbDataId", CreatureData.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)3, "[CharacterActorComponent.OnInit] 加载actor失败。", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		Nullable roleConfig = CreatureData.GetRoleConfig();
		object type;
		if (!roleConfig.HasValue)
		{
			type = null;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			type = valueOrDefault.RoleBody;
		}
		int? bodyTagFromBodyType = GetBodyTagFromBodyType((string?)type);
		if (bodyTagFromBodyType.HasValue)
		{
			((EntityComponent)this).Entity.GetComponent<BaseTagComponent>()?.AddTag(bodyTagFromBodyType);
		}
		SetIsBoss();
		((AActor)actor).SetPrimitiveEntityType((uint)RenderConfig.GetEntityRenderPriority(IsBoss, EntityType));
		if (GlobalData.IsPlayInEditor)
		{
			TsCharacterDebugComponent tsCharacterDebugComponent = actor.TsCharacterDebugComponent;
			if (tsCharacterDebugComponent != null)
			{
				tsCharacterDebugComponent.DebugCreatureId = CreatureDataInternal.GetOwnerId();
				tsCharacterDebugComponent.DebugEntityId = ((ObjectBase)((EntityComponent)this).Entity).Id;
			}
		}
		LoadPartHitConf();
		if (SundryModel.Instance.RoleMoveDebugLogOn && IsRoleAndCtrlByMe)
		{
			((AActor)actor).RootComponent.bKuroMoveDebugLog = true;
		}
		CameraController.Instance.LoadCharacterCameraConfig(actor.DtCameraConfig);
		EventSystem.Instance.Add(EEventName.FixBornLocation, (Action)FixBornLocationHandle);
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		bool actorVisible = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().ActorVisible;
		SetActorVisible(actorVisible, "[CharacterActorComponent.OnActivate] Visible");
		SetCollisionEnable(actorVisible, "[CharacterActorComponent.OnActivate] Visible");
		SetTickEnable(enable: true, "[CharacterActorComponent.OnActivate] Visible");
		base.OnActivate();
		InitDataInternal();
		WorldController.Instance.SetActorDataByCreature(CreatureDataInternal, ActorInternal);
		ClearInput();
		((EntityComponent)this).Entity.IsEncloseSpace = WorldController.Instance.IsEncloseSpace(CreatureData.GetPbDataId(), ActorLocation, EntityType, CreatureData.GetEntityConfigType(), IsSummonsAndCtrlByMe);
		if (((EntityComponent)this).Entity.IsEncloseSpace)
		{
			if ((int)WorldModel.Instance.CurEnvironmentInfo.GlobalCaveMode == 3)
			{
				WaitForPhysicStreaming(ActorLocation);
			}
			else
			{
				CharacterReady();
			}
			EventSystem.Instance.Add(EEventName.OnEncloseSpaceTypeChange, (Delegate)new Action<EStreamingHandleType>(OnEncloseSpaceTypeChange));
		}
		else
		{
			CharacterReady();
		}
		if (CreatureData.PbHackedByEntities.HasValue)
		{
			FollowShooterHackController.Instance.AddRelationship(CreatureData.PbHackedByEntities.Value, CreatureData.GetCreatureDataId());
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.CharBasePlatformChanged, OnBasePlatformChanged);
	}

	protected override void OnTick(float delta)
	{
		((EntityComponent)this).OnTick(delta);
		if (GameModeModel.Instance.IsMulti && (MoveControlledInternal || (IsAutonomousProxy && !IsMoveAutonomousProxy)))
		{
			MoveControlledRemainTime -= delta * 0.001f;
			if (MoveControlledRemainTime <= 0.0)
			{
				ResetMoveControlled("控制超时");
			}
		}
		Actor.DitherEffectController?.Update(delta);
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.Emit<Entity>(EEventName.CharOnEndPlay, ((EntityComponent)this).Entity);
		IsInSequenceBinding = false;
		CameraController.Instance.UnloadCharacterCameraConfig(Actor.DtCameraConfig);
		if (EventSystem.Instance.HasWithTarget(((EntityComponent)this).Entity, EEventName.CharBasePlatformChanged, OnBasePlatformChanged))
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.CharBasePlatformChanged, OnBasePlatformChanged);
		}
		EventSystem.Instance.Remove(EEventName.FixBornLocation, (Action)FixBornLocationHandle);
		if (((EntityComponent)this).Entity.IsEncloseSpace)
		{
			if (PhysicStreamingWaitTimerId != null)
			{
				TimerSystem.Instance.Remove(PhysicStreamingWaitTimerId);
				PhysicStreamingWaitTimerId = null;
			}
			EventSystem.Instance.Remove(EEventName.OnEncloseSpaceTypeChange, (Delegate)new Action<EStreamingHandleType>(OnEncloseSpaceTypeChange));
		}
		Actor.CharRenderingComponent?.Destroy();
		return base.OnEnd();
	}

	protected override bool OnClear()
	{
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		base.OnClear();
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			ActorInternal.OnDestroyed.Remove((Action<AActor>)OnActorDestroy);
			if (ActorInternal is TsBaseCharacter tsBaseCharacter)
			{
				AController controller = ((APawn)tsBaseCharacter).Controller;
				if (controller != null && ((UnrealObject)controller).IsValid() && (object)((APawn)tsBaseCharacter).Controller.Pawn == ActorInternal)
				{
					if ((object)((APawn)tsBaseCharacter).Controller == Global.CharacterController)
					{
						((APawn)tsBaseCharacter).Controller.UnPossess();
					}
					else
					{
						((APawn)tsBaseCharacter).DetachFromControllerPendingDestroy();
					}
				}
				tsBaseCharacter.DitherEffectController?.Clear();
				tsBaseCharacter.DitherEffectController = null;
				tsBaseCharacter.CharacterActorComponent = null;
			}
		}
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			TsBaseCharacter actor = Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				USkeletalMeshComponent mesh = ((ACharacter)Actor).Mesh;
				if (mesh != null)
				{
					((USkinnedMeshComponent)mesh).SetSkeletalMesh(((USkinnedMeshComponent)((ACharacter)ClassDefaultObject).Mesh).SkeletalMesh, true);
				}
				USkeletalMeshComponent mesh2 = ((ACharacter)Actor).Mesh;
				if (mesh2 != null)
				{
					mesh2.SetAnimClass(TSubclassOf<UAnimInstance>.op_Implicit(((ACharacter)ClassDefaultObject).Mesh.AnimClass));
				}
			}
		}), (Stat)null, (string)null);
		SetInputDirectByNumber(0.0, 0.0, 0.0);
		SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)Vector.ForwardVectorProxy));
		DisableMeshCollisionEnabledHandle.Clear();
		DisableMeshCollisionObjectTypeHandle.Clear();
		ExtraSkeletalMeshComponents = null;
		return true;
	}

	protected override void OnEnable()
	{
		OnSetActorActive(active: true);
		ResetAllCachedTime();
	}

	protected override void OnDisable(string reason)
	{
		OnSetActorActive(active: false, reason);
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		double num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		ActorInternal.CustomTimeDilation = (float)((double)timeDilation * num);
	}

	private void SetActorToGameBudget()
	{
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Invalid comparison between Unknown and I4
		if (ActorInternal == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)this).Entity).Id);
			buffer[1] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[2] = ("PlayerId", CreatureDataInternal.GetPlayerId());
			buffer[3] = ("PbDataId", CreatureData.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)25, "[CharacterActorComponent.OnActivate] 没有找到Actor", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (GameBudgetInterfaceController.IsOpen)
		{
			if (((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
			{
				UKuroGameBudgetAllocatorCSharpInterface.UpdateActor(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, ActorInternal);
				UpdateGameBudgetFightingState();
			}
			else
			{
				((EntityComponent)this).Entity.RegisterToGameBudgetController(ActorInternal);
				((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>()?.RegisterPerceptionEvent();
			}
			if ((int)EntityType == 0 || (int)EntityType == 7 || IsSummonsAndCtrlByMe)
			{
				UKuroGameBudgetAllocatorCSharpInterface.SetActorCavernMode(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, (EActorCavernMode)3);
			}
			else
			{
				UKuroGameBudgetAllocatorCSharpInterface.SetActorCavernMode(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, (EActorCavernMode)((!((EntityComponent)this).Entity.IsEncloseSpace) ? 1 : 2));
			}
		}
		UKuroJsModelFunctionLibrary.UpdateEntityActor(((ObjectBase)((EntityComponent)this).Entity).Id, ActorInternal);
	}

	protected override void OnSetActorActive(bool active, string? reason = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		base.OnSetActorActive(active, reason);
		if (active)
		{
			MoveComp?.StopMove(!active);
		}
		TsBaseCharacter actor = Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		UActorComponent componentByClass = ((AActor)Actor).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UNavigationInvokerComponent.StaticClass()));
		if (componentByClass != null)
		{
			componentByClass.SetActive(active, false);
		}
		TArray<AActor> val = new TArray<AActor>();
		((AActor)Actor).GetAttachedActors(ref val, true);
		for (int i = 0; i < val.Num(); i++)
		{
			AActor val2 = val.Get(i);
			if (active && val2 is TsBaseCharacter tsBaseCharacter)
			{
				CharacterActorComponent characterActorComponent = tsBaseCharacter.CharacterActorComponent;
				if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
				{
					if (!((EntityComponent)characterActorComponent).Entity.Active)
					{
						continue;
					}
					DisableEntityHandle? disableActorHandle = characterActorComponent.DisableActorHandle;
					if (disableActorHandle == null || !disableActorHandle.Empty)
					{
						continue;
					}
				}
			}
			val2.SetActorHiddenInGame(!active);
		}
		CharacterDitherEffectController ditherEffectController = Actor.DitherEffectController;
		if (ditherEffectController != null)
		{
			if (active)
			{
				ditherEffectController.SetIsDisable(isDisable: false, ECharacterDitherType.Fight);
			}
			else
			{
				ditherEffectController.SetIsDisable(isDisable: true);
			}
		}
		SetActorXRayState(enable: false);
	}

	private void InitMeshCollision(bool hasHitPart)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		FCollisionResponseContainer collisionResponseContainer = CollisionUtils.Instance.GetCollisionResponseContainer();
		collisionResponseContainer.Pawn = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)1);
		collisionResponseContainer.GameTraceChannel5 = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)1);
		collisionResponseContainer.GameTraceChannel8 = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)1);
		((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.Bullet, (ECollisionResponse)1);
		((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.BulletSpecial, (ECollisionResponse)1);
		if (hasHitPart)
		{
			((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).KuroAddPassiveProxyChannel(KuroCollisionChannel.Bullet);
			((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).KuroAddPassiveProxyChannel(KuroCollisionChannel.BulletSpecial);
		}
		IsPartHitInternal = hasHitPart;
		SetCollisionObjectType((UPrimitiveComponent)(object)((ACharacter)Actor).CapsuleComponent);
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionObjectType(KuroCollisionChannel.PhysicsBody);
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionResponseToChannels(ref collisionResponseContainer);
	}

	public void TeleportAndFindStandLocation(Vector target, bool bUseTeleportTo = true)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (!NeedFixBornLocation || !FixBornLocation("传送到目前位置", showLog: true, target, bUseTeleportTo))
		{
			TeleportTo(target.ToUeVector(false), ActorRotationProxy.ToUeRotator(), "传送到目前位置失败,直接设置位置");
		}
	}

	private void FixBornLocationHandle()
	{
		if (!FixedBornLocation && NeedFixBornLocation)
		{
			FixedBornLocation = true;
			FixBornLocationByMovementMode();
		}
	}

	private void FixBornLocationByMovementMode()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		EMovementMode val = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)Actor).CharacterMovement.DefaultLandMovementMode);
		if ((int)val <= 3)
		{
			FixBornLocation("实体初始化.地面修正");
			return;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
		buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
		buffer[2] = ("DefaultLandMovementMode", ((ACharacter)Actor).CharacterMovement.DefaultLandMovementMode);
		instance.Info((ELogModule)9, (ELogAuthor)19, "[CharacterActorComponent.FixBornLocationByMovementMode] 实体地面修正:当前处于不可修正的移动状态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public bool FixBornLocation(string context = "unknown.FixBornLocation", bool showLog = true, Vector? target = null, bool bUseTeleportTo = false, bool ignoreHalfHeight = false, bool bTryTwice = true)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected I4, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		EMovementMode val = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)Actor).CharacterMovement.MovementMode);
		switch ((int)val)
		{
		case 6:
			if (!FIX_LOCATION_CUSTOM_MOVEMENT_MODES.Contains(((ACharacter)Actor).CharacterMovement.CustomMovementMode))
			{
				flag = true;
			}
			break;
		default:
			flag = true;
			break;
		case 0:
		case 1:
		case 2:
		case 3:
		case 7:
			break;
		}
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer[2] = ("MovementMode", ((ACharacter)Actor).CharacterMovement.MovementMode);
			buffer[3] = ("Context", context);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:无需修正", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		(bool, Vector) tuple = FixActorLocation(-60f, showLog, target, context, bTryTwice, ignoreHalfHeight);
		if (tuple.Item1)
		{
			if (bUseTeleportTo)
			{
				TeleportTo(tuple.Item2.ToUeVector(false), ActorRotationProxy.ToUeRotator(), context);
			}
			else
			{
				SetActorLocation(tuple.Item2.ToUeVector(false), context, sweep: false);
			}
			if (showLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
				buffer2[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
				buffer2[2] = ("K2_GetActorLocation", ((AActor)Actor).D_K2_GetActorLocation());
				buffer2[3] = ("Context", context);
				instance2.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:后", (ReadOnlySpan<(string, object)>)buffer2);
			}
			return true;
		}
		return false;
	}

	public bool FixSwitchLocation(string context = "unknown.FixSwitchLocation", bool showLog = true, bool ignoreHalfHeight = false, float additionTraceHeight = 0f)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		(bool, Vector) tuple = FixActorLocation(-80f + additionTraceHeight, showLog, null, context, bTryTwice: false, ignoreHalfHeight);
		if (tuple.Item1)
		{
			SetActorLocation(tuple.Item2.ToUeVector(false), context, sweep: false);
			if (showLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
				buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
				buffer[2] = ("K2_GetActorLocation", ((AActor)Actor).D_K2_GetActorLocation());
				buffer[3] = ("Context", context);
				instance.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixSwitchLocation] 实体地面修正:后", (ReadOnlySpan<(string, object)>)buffer);
			}
			return true;
		}
		return false;
	}

	public void RestoreDefaultController()
	{
		if (DefaultController == null)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)58, "[CharacterActorComponent.RestoreDefaultController] 没有DefaultController,将导致这个实体部分功能失效比如移动,查看OnStart 有无正常初始化DefaultController", new ReadOnlySpan<(string, object)>(("Id", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
		DefaultController.Possess((APawn)(object)Actor);
	}

	public void SetActorVelocity(Vector v)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (((AActor)Actor).RootComponent == null)
		{
			return;
		}
		if (!MathUtils.Instance.IsValidVector((IVector)(object)v, 100000000))
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "Set Invalid Velocity", new ReadOnlySpan<(string, object)>(("v", (object)v)));
			return;
		}
		FVector val = v.ToUeVectorOld();
		((AActor)Actor).RootComponent.ComponentVelocity = val;
		if (((ACharacter)Actor).CharacterMovement != null)
		{
			((UMovementComponent)((ACharacter)Actor).CharacterMovement).Velocity = val;
		}
		CachedActorVelocity.DeepCopy(v);
		((EntityComponent)this).Entity.GetComponent<UeMovementTickManageComponent>()?.CacheVelocityInfo("SetActorVelocity");
		GravityUtils.Instance.GetZnInGravityForActor(this, v);
		_ = -10000.0;
	}

	public override float GetRadius()
	{
		return RadiusInternal;
	}

	public int SetRadiusAndHalfHeight(float radius, float halfHeight, bool bUpdateOverlaps = true, bool bFixLocation = false)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Invalid comparison between Unknown and I4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		CurrentCapsuleSizeHandle++;
		if (CurrentCapsuleSizeHandle == 0)
		{
			CurrentCapsuleSizeHandle = 1;
		}
		int currentCapsuleSizeHandle = CurrentCapsuleSizeHandle;
		double num = HalfHeightInternal;
		double num2 = Radius;
		UCharacterMovementComponent characterMovement = ((ACharacter)Actor).CharacterMovement;
		Nullable val = TEnumAsByte<EMovementMode>.op_Implicit(((characterMovement != null) ? new Nullable(characterMovement.MovementMode) : ((Nullable)null)).Value);
		IsDefaultCapsuleInternal = radius == DefaultRadius && halfHeight == DefaultHalfHeight;
		RadiusInternal = radius;
		HalfHeightInternal = halfHeight;
		((ACharacter)Actor).CapsuleComponent.SetCapsuleRadius(radius, bUpdateOverlaps);
		((ACharacter)Actor).CapsuleComponent.SetCapsuleHalfHeight(halfHeight, bUpdateOverlaps);
		EventSystem.Instance.Emit<Entity, float, float, bool>(EEventName.OnCharacterCapsuleChanged, ((EntityComponent)this).Entity, radius, halfHeight, bUpdateOverlaps);
		EventSystem.Instance.EmitWithTarget<Entity, float, float, bool>(((EntityComponent)this).Entity, EEventName.OnCharacterCapsuleChanged, ((EntityComponent)this).Entity, radius, halfHeight, bUpdateOverlaps);
		if (bFixLocation && (num != (double)halfHeight || num2 != (double)radius) && ((int)val.GetValueOrDefault() == 1 || (int)val.GetValueOrDefault() == 2 || val == (Nullable)0))
		{
			double num3 = Math.Min(0.0, (double)halfHeight - num);
			(bool, Vector) tuple = FixActorLocation((float)num3);
			if (tuple.Item1)
			{
				SetActorLocation(tuple.Item2.ToUeVector(false), "修改胶囊体后地面修正", sweep: false);
				Log.Instance.Info((ELogModule)9, (ELogAuthor)68, "[CharacterActorComponent.SetRadiusAndHalfHeight] 地面修正:后", new ReadOnlySpan<(string, object)>(("K2_GetActorLocation", (object)((AActor)Actor).D_K2_GetActorLocation())));
			}
		}
		return currentCapsuleSizeHandle;
	}

	public void ResetCapsuleRadiusAndHeight(bool bFixLocationOnSet = false, int? handle = null)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between Unknown and I4
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (handle.HasValue && handle != CurrentCapsuleSizeHandle)
		{
			return;
		}
		SetRadiusAndHalfHeight(DefaultRadiusInternal, DefaultHalfHeightInternal, bUpdateOverlaps: true, bFixLocationOnSet);
		IsDefaultCapsuleInternal = true;
		if (bFixLocationOnSet)
		{
			return;
		}
		bool flag = false;
		EMovementMode val = TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)Actor).CharacterMovement.MovementMode);
		if ((int)val > 3)
		{
			if ((int)val == 6)
			{
				if (!FIX_LOCATION_CUSTOM_MOVEMENT_MODES.Contains(((ACharacter)Actor).CharacterMovement.CustomMovementMode))
				{
					flag = true;
				}
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			buffer[2] = ("MovementMode", ((ACharacter)Actor).CharacterMovement.MovementMode);
			instance.Info((ELogModule)9, (ELogAuthor)3, "[CharacterActorComponent.FixBornLocation] 实体地面修正:无需修正", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			Vector actorLocationProxy = ActorLocationProxy;
			Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
			commonStartLocation.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z + (double)Math.Max(0f, ScaledHalfHeight - ScaledRadius));
			Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
			commonEndLocation.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z - (double)Math.Max(0f, ScaledHalfHeight - ScaledRadius));
			FixBornLocationInternal(actorLocationProxy, commonStartLocation, commonEndLocation, allowStartPenetrating: true, showLog: true, "CharacterActorComponent.ResetCapsuleRadiusAndHeight");
		}
	}

	public void SetDefaultRadiusAndHalfHeight(float radius, float halfHeight)
	{
		DefaultRadiusInternal = radius;
		DefaultHalfHeightInternal = halfHeight;
		IsDefaultCapsuleInternal = radius == RadiusInternal && halfHeight == HalfHeightInternal;
	}

	public void ChangeMeshAnim(USkeletalMesh meshClass, TSubclassOf<UAnimInstance> animBlueprintClass)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected Obj, but got Unknown
		CreatureController.Instance.ChangeMeshAnim(((ACharacter)Actor).Mesh, meshClass, animBlueprintClass.Get());
		Actor.CharRenderingComponent.Init(Actor.RenderType);
		IsChangingMeshAnim = true;
		TimerSystem.Instance.Next((TTimerAction)((float _) =>
		{
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharChangeMeshAnim);
			IsChangingMeshAnim = false;
		}), (Stat)null, (string)null);
	}

	public bool IsWorldOwner()
	{
		if (CreatureDataInternal == null)
		{
			return false;
		}
		return (long)CreatureModel.Instance.GetWorldOwner() == CreatureDataInternal.GetPlayerId();
	}

	public bool IsMyRoleAndCtrlByMe()
	{
		if (CreatureDataInternal == null)
		{
			return false;
		}
		if (IsRoleAndCtrlByMe)
		{
			return !CreatureDataInternal.IsAutoRole();
		}
		return false;
	}

	public bool IsMySummonsAndCtrlByMe()
	{
		if (IsSummonsAndCtrlByMe)
		{
			long? num = CreatureDataInternal?.GetSummonerId();
			if (num.HasValue && num != 0)
			{
				CreatureModel instance = CreatureModel.Instance;
				object obj;
				if (instance == null)
				{
					obj = null;
				}
				else
				{
					EntityHandle? entity = instance.GetEntity(num.Value);
					if (entity == null)
					{
						obj = null;
					}
					else
					{
						WorldEntity? entity2 = entity.Entity;
						obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterActorComponent>() : null);
					}
				}
				CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
				if (characterActorComponent != null)
				{
					return characterActorComponent.IsMyRoleAndCtrlByMe();
				}
			}
		}
		return false;
	}

	public long GetSummonerId()
	{
		long? num = CreatureDataInternal?.GetSummonerId();
		if (num.HasValue && num != 0)
		{
			WorldEntity worldEntity = CreatureModel.Instance?.GetEntity(num.Value)?.Entity;
			if (worldEntity != null)
			{
				return ((ObjectBase)worldEntity).Id;
			}
		}
		return 0L;
	}

	public void ClearInput(bool onlyMove = false, bool clearInputModel = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVector));
		SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)ActorForwardProxy));
		SetOverrideTurnSpeed(0f);
		if (Info.Instance.AxisInputOptimize)
		{
			CharacterInputComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterInputComponent>();
			if (component != null)
			{
				component.ClearInputAxis(nextFrame: false, onlyMove);
				component.InterruptAutoMoving("ActorComp.ClearInput");
			}
			if (clearInputModel)
			{
				InputModel.Instance?.TemporaryClearAxisValues();
			}
		}
	}

	private void LoadPartHitConf()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		UClassStackOnlyPtr val = ((UnrealUObject)Actor).GetClass();
		TSoftClassPtr<UObject> val2 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val);
		string characterResourcePath = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val2);
		SCharacterFightInfo? characterFightInfo = WorldConfig.Instance.GetCharacterFightInfo(characterResourcePath);
		string text = ((characterFightInfo != null) ? ((FSoftObjectPtr)characterFightInfo.PartHitEffect).ToAssetPathName() : null);
		bool isValid = text != null && text.Length > 0 && text != "None";
		if (isValid)
		{
			ResourceSystem.Instance.LoadAsync<BP_PartHitEffect_C>(text, (Action<BP_PartHitEffect_C, string>)((BP_PartHitEffect_C? res, string _) =>
			{
				//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
				//IL_0110: Unknown result type (might be due to invalid IL or missing references)
				//IL_011e: Unknown result type (might be due to invalid IL or missing references)
				//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
				//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
				//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
				TsBaseCharacter actor = Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					PartHitConf = res;
					HitEnabledPartComponentsDirty = true;
					BP_PartHitEffect_C? partHitConf = PartHitConf;
					isValid = partHitConf != null && ((UnrealObject)partHitConf).IsValid();
					if (isValid && Actor != null)
					{
						int num = PartHitConf.PartCollision.Num();
						for (int i = 0; i < num; i++)
						{
							SPartHitEffect sPartHitEffect = PartHitConf.PartCollision.Get(i);
							MapPartHitConf[sPartHitEffect.BoneName] = sPartHitEffect;
						}
						isValid = false;
						num = ((USceneComponent)((ACharacter)Actor).Mesh).GetNumChildrenComponents();
						for (int j = 0; j < num; j++)
						{
							USceneComponent childComponent = ((USceneComponent)((ACharacter)Actor).Mesh).GetChildComponent(j);
							UPrimitiveComponent val3 = (UPrimitiveComponent)(object)((childComponent is UPrimitiveComponent) ? childComponent : null);
							if (val3 != null)
							{
								string name = ((UnrealUObject)val3).GetName();
								if (((UnrealUObject)val3).IsA(UCapsuleComponent.StaticClass()) || ((UnrealUObject)val3).IsA(UBoxComponent.StaticClass()))
								{
									SPartHitEffect valueOrDefault = MapPartHitConf.GetValueOrDefault(name);
									MapPartCollision[name] = val3;
									if (!((UnrealScriptStructProxy)(object)valueOrDefault == (UnrealScriptStructProxy)null))
									{
										isValid = true;
										val3.bGenerateOverlapEvents = true;
										if (!valueOrDefault.IsBlockPawn)
										{
											SetPartPassiveCollision(val3, updateOverlaps: false);
										}
										SetPartCollisionSwitch(name, valueOrDefault.IsBlockPawn, valueOrDefault.IsBulletDetect, valueOrDefault.IsBlockCamera, valueOrDefault.IsActiveOcclusionDither, valueOrDefault.IsIgnoreAllChannel);
									}
								}
							}
						}
						num = PartHitConf.AimParts.Num();
						AimParts.Clear();
						for (int k = 0; k < num; k++)
						{
							AimPart aimPart = new AimPart(this);
							aimPart.Init(PartHitConf.AimParts.Get(k));
							AimParts[aimPart.BoneNameString] = aimPart;
						}
						num = PartHitConf.LockOnParts.Num();
						LockOnParts.Clear();
						for (int l = 0; l < num; l++)
						{
							LockOnPart lockOnPart = new LockOnPart(PartHitConf.LockOnParts.Get(l));
							LockOnParts[lockOnPart.BoneNameString] = lockOnPart;
						}
						FName[] array = oldLockOnPartNames;
						for (int m = 0; m < array.Length; m++)
						{
							FName val4 = array[m];
							if (LockOnParts.GetValueOrDefault(((object)val4/*cast due to constrained. prefix*/).ToString()) == null && ((USceneComponent)((ACharacter)Actor).Mesh).DoesSocketExist(val4))
							{
								LockOnPart lockOnPart2 = new LockOnPart(val4);
								LockOnParts[lockOnPart2.BoneNameString] = lockOnPart2;
							}
						}
						StartHideDistance = PartHitConf.StartHideDistance;
						CompleteHideDistance = PartHitConf.CompleteHideDistance;
						StartDitherValue = PartHitConf.StartDitherValue;
						LockOnConfig = new LockOnConfig(PartHitConf.LockOnConfig);
						CameraLockOnConfig = new CameraLockOnConfig(PartHitConf.CameraLockOnConfig);
						OcclusionDitherConfig = new OcclusionDitherConfig(PartHitConf.OcclusionDitherConfig);
					}
					((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).CanCharacterStepUpOn = TEnumAsByte<ECanBeCharacterBase>.op_Implicit((ECanBeCharacterBase)0);
					InitMeshCollision(isValid);
				}
			}), 100, "js_undefined");
		}
		else
		{
			((UPrimitiveComponent)((ACharacter)Actor).CapsuleComponent).CanCharacterStepUpOn = TEnumAsByte<ECanBeCharacterBase>.op_Implicit((ECanBeCharacterBase)0);
			InitMeshCollision(isValid);
		}
	}

	public FVectorDouble GetBoneLocation(string boneName)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent? valueOrDefault = MapPartCollision.GetValueOrDefault(boneName);
		if (valueOrDefault == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Character", ((UnrealUObject)Actor).GetName());
			buffer[1] = ("Bone", boneName);
			instance.Error((ELogModule)29, (ELogAuthor)21, "GetBoneLocation", (ReadOnlySpan<(string, object)>)buffer);
		}
		return ((USceneComponent)valueOrDefault).D_K2_GetComponentLocation();
	}

	private void SetCapsuleDither()
	{
		SModelConfig modelConfig = CreatureDataInternal.GetModelConfig();
		if (!((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null) && modelConfig != null && modelConfig.IsHiddenWithCamera)
		{
			Actor.CharRenderingComponent.SetCapsuleDither(1f);
		}
	}

	public override void SetMoveControlled(bool controlled, double maxControlTime = 2.0, string reason = "")
	{
		MoveControlledInternal = true;
		MoveControlledRemainTime = maxControlTime;
		if (IsMoveAutonomousProxy != controlled)
		{
			SetMoveAutonomous(controlled, reason);
			((EntityComponent)this).Entity.GetComponent<CharacterAnimationSyncComponent>()?.ClearOrders();
		}
	}

	public override void ResetMoveControlled(string reason = "")
	{
		MoveControlledInternal = false;
		MoveControlledRemainTime = 0.0;
		SetMoveAutonomous(IsAutonomousProxy, reason);
	}

	public override void SetAutonomous(bool logicAutonomous, bool? moveAutonomous = null)
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Control, ((EntityComponent)this).Entity, "设置逻辑主控", ("v", (object)logicAutonomous));
		base.SetAutonomous(logicAutonomous, moveAutonomous);
	}

	protected override void SetMoveAutonomous(bool moveAutonomous, string reason = "")
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Control, ((EntityComponent)this).Entity, "设置移动主控", (reason, (object)moveAutonomous));
		bool moveControlledInternal = MoveControlledInternal;
		base.SetMoveAutonomous(moveAutonomous);
		CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
		if (component != null)
		{
			UAnimInstance? mainAnimInstance = component.MainAnimInstance;
			if (mainAnimInstance != null)
			{
				mainAnimInstance.SetStateMachineNetMode(!moveAutonomous);
			}
			UAnimInstance? specialAnimInstance = component.SpecialAnimInstance;
			if (specialAnimInstance != null)
			{
				specialAnimInstance.SetStateMachineNetMode(!moveAutonomous);
			}
		}
		if (moveAutonomous == moveControlledInternal)
		{
			return;
		}
		if (IsAutonomousProxy)
		{
			BaseMoveComponent moveComp = MoveComp;
			if (moveComp != null)
			{
				moveComp.StopAllAddMove();
				moveComp.SetAddMoveOffset(null);
				moveComp.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
			}
			((EntityComponent)this).Entity.GetComponent<CharacterMovementSyncComponent>()?.ClearReplaySamples();
		}
		((EntityComponent)this).Entity.GetComponent<CharacterAnimationSyncComponent>()?.ClearOrders();
	}

	public Dictionary<string, UPrimitiveComponent> GetMapPartCollision()
	{
		return MapPartCollision;
	}

	public SPartHitEffect? GetPartHitConf(string partName)
	{
		return MapPartHitConf.GetValueOrDefault(partName);
	}

	public List<UPrimitiveComponent> GetHitEnabledPartComponents()
	{
		if (HitEnabledPartComponentsDirty)
		{
			HitEnabledPartComponentsDirty = false;
			HitEnabledPartComponents.Clear();
			foreach (KeyValuePair<string, UPrimitiveComponent> item in MapPartCollision)
			{
				if ((UnrealScriptStructProxy)(object)GetPartHitConf(item.Key) != (UnrealScriptStructProxy)null && IsPartComponentEnable(item.Key))
				{
					HitEnabledPartComponents.Add(item.Value);
				}
			}
		}
		return HitEnabledPartComponents;
	}

	private void SetIsBoss()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between I4 and Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Invalid comparison between I4 and Unknown
		if ((int)EntityType == 2)
		{
			BaseInfoComponent? obj = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetBaseInfo();
			Nullable val;
			if (obj == null)
			{
				val = null;
			}
			else
			{
				IEntityCategory category = obj.Category;
				val = ((category != null) ? category.MonsterMatchType : ((Nullable)null));
			}
			Nullable val2 = val;
			if (val2.HasValue && (3 == (int)val2.GetValueOrDefault() || 2 == (int)val2.GetValueOrDefault()))
			{
				IsBossInternal = true;
			}
		}
	}

	public void SetPartPassiveCollision(UPrimitiveComponent component, bool updateOverlaps = true)
	{
		component.bKuroPassiveCollisionUpdateOverlapsWhenEnterOverlap = true;
		component.KuroSetPassiveCollision(true, updateOverlaps);
	}

	public bool IsPartComponentEnable(string compName)
	{
		return PartComponentsEnable.GetValueOrDefault(compName, defaultValue: true);
	}

	public void SetPartCollisionSwitch(string compName, bool isBlockPawn, bool isBulletDetect, bool isBlockCamera, bool isActiveOcclusionDither, bool isIgnoreAllChannel = false)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		UPrimitiveComponent valueOrDefault = MapPartCollision.GetValueOrDefault(compName);
		if (valueOrDefault == null || !((UnrealObject)valueOrDefault).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("name", compName);
			buffer[1] = ("character name", ((UnrealUObject)Actor).GetName());
			instance.Error((ELogModule)29, (ELogAuthor)21, "碰撞体不存在", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SetCollisionObjectType(valueOrDefault);
		if (isActiveOcclusionDither)
		{
			int num = ((UActorComponent)valueOrDefault).ComponentTags.FindIndex(ref CameraCollision.TagIgnoreOcclusionDither);
			if (num != -1)
			{
				((UActorComponent)valueOrDefault).ComponentTags.RemoveAt(num);
			}
		}
		else
		{
			((UActorComponent)valueOrDefault).ComponentTags.Add(CameraCollision.TagIgnoreOcclusionDither);
		}
		PartComponentsEnable[compName] = isBulletDetect;
		HitEnabledPartComponentsDirty = true;
		if (isIgnoreAllChannel)
		{
			valueOrDefault.SetCollisionResponseToAllChannels((ECollisionResponse)0);
			return;
		}
		FCollisionResponseContainer collisionResponseContainer = CollisionUtils.Instance.GetCollisionResponseContainer();
		FCollisionResponseContainer val = collisionResponseContainer;
		FCollisionResponseContainer val2 = collisionResponseContainer;
		TEnumAsByte<ECollisionResponse> val3 = (collisionResponseContainer.GameTraceChannel8 = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)((!isBlockPawn) ? 1 : 2)));
		TEnumAsByte<ECollisionResponse> pawn = (val2.GameTraceChannel5 = val3);
		val.Pawn = pawn;
		collisionResponseContainer.Camera = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)((!isBlockCamera) ? 1 : 2));
		FCollisionResponseContainer val6 = collisionResponseContainer;
		pawn = (collisionResponseContainer.GameTraceChannel16 = TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)(isBulletDetect ? 1 : 0)));
		val6.GameTraceChannel6 = pawn;
		valueOrDefault.SetCollisionResponseToChannels(ref collisionResponseContainer);
	}

	public SPartHitEffect? GetPartConf(string compName)
	{
		return MapPartHitConf.GetValueOrDefault(compName);
	}

	private void InitDataInternal()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Invalid comparison between Unknown and I4
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		Nullable val = component?.GetEntityType();
		BaseTagComponent tagComponent = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (!val.HasValue)
		{
			return;
		}
		EEntityType valueOrDefault = val.GetValueOrDefault();
		if ((int)valueOrDefault != 2 && (int)valueOrDefault != 8)
		{
			return;
		}
		if ((int)val.GetValueOrDefault() == 2)
		{
			LockOnConfig? lockOnConfig = LockOnConfig;
			if (lockOnConfig != null && lockOnConfig.IsOpened)
			{
				BaseLockOnComponent.EnhancedEntityIds.Add(((ObjectBase)((EntityComponent)this).Entity).Id);
				int[] lockOnEnhancedTags = BaseLockOnComponent.lockOnEnhancedTags;
				foreach (int value in lockOnEnhancedTags)
				{
					tagComponent?.AddTag(value);
				}
			}
		}
		object obj;
		if (component == null)
		{
			obj = null;
		}
		else
		{
			MonsterComponent? monsterComponent = component.GetMonsterComponent();
			obj = ((monsterComponent != null) ? monsterComponent.InitGasTag : null);
		}
		List<string> tags = (List<string>)obj;
		object tags2;
		if (component == null)
		{
			tags2 = null;
		}
		else
		{
			AnimalComponent? animalComponent = component.GetAnimalComponent();
			tags2 = ((animalComponent != null) ? animalComponent.InitGameplayTags : null);
		}
		AddTags(tags);
		AddTags((List<string>?)tags2);
		void AddTags(List<string>? list)
		{
			if (list == null)
			{
				return;
			}
			foreach (string item in list)
			{
				int tagIdByName = GameplayTagUtils.GetTagIdByName(item);
				tagComponent?.AddTag(tagIdByName);
			}
		}
	}

	private void SetCollisionObjectType(UPrimitiveComponent primitiveComponent)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if ((int)EntityType == 0 || (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetEntityCamp()).Value == ECamp.Player)
		{
			primitiveComponent.SetCollisionObjectType(KuroCollisionChannel.PawnPlayer);
		}
		else if ((((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetEntityCamp()).Value == ECamp.Monster)
		{
			primitiveComponent.SetCollisionObjectType(KuroCollisionChannel.PawnMonster);
		}
		else
		{
			primitiveComponent.SetCollisionObjectType(KuroCollisionChannel.Pawn);
		}
	}

	public void SetInitLocation(OneOf<Vector, FVectorDouble> location)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (location.IsT1)
		{
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "InitLocation", location.AsT1.X, location.AsT1.Y, location.AsT1.Z);
		}
		else if (location.IsT2)
		{
			BlackboardController.Instance.SetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "InitLocation", (float)location.AsT2.X, (float)location.AsT2.Y, (float)location.AsT2.Z);
		}
	}

	public Vector? GetInitLocation()
	{
		return BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "InitLocation");
	}

	public Vector GetWanderDirection(Vector targetDirection, Vector relativeDirect, EMoveDirection directionType)
	{
		TmpVector.DeepCopy(targetDirection);
		if (directionType == EMoveDirection.Backward)
		{
			TmpVector.MultiplyEqual(-1.0);
		}
		if (WanderDirectionType != EWanderDirectionType.LR)
		{
			return TmpVector;
		}
		if (Math.Abs(Math.Abs(MathUtils.Instance.WrapAngle(MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector) - (double)ActorRotationProxy.Yaw)) - 90.0) < 10.0)
		{
			return TmpVector;
		}
		TmpVector.CrossProduct(ActorUpProxy, TmpVector);
		if (relativeDirect.Y > 0.0)
		{
			TmpVector.MultiplyEqual(-1.0);
		}
		return TmpVector;
	}

	public Vector GetNearestDirection(Vector targetDirection, EMoveDirection directionType)
	{
		TmpVector.DeepCopy(targetDirection);
		if (WanderDirectionType == EWanderDirectionType.LR && Math.Abs(Math.Abs(MathUtils.Instance.WrapAngle(MathUtils.Instance.GetAngleByVector2D((IVector)(object)TmpVector) - (double)ActorRotationProxy.Yaw)) - 90.0) < 10.0)
		{
			return ActorForwardProxy;
		}
		switch (directionType)
		{
		case EMoveDirection.Backward:
			TmpVector.UnaryNegation(TmpVector);
			break;
		case EMoveDirection.Right:
			TmpVector.CrossProduct(ActorUpProxy, TmpVector);
			break;
		case EMoveDirection.Left:
			TmpVector.MultiplyEqual(-1.0);
			TmpVector.CrossProduct(ActorUpProxy, TmpVector);
			break;
		}
		return TmpVector;
	}

	public void InputWanderDirection(Vector targetDirection, Vector relativeDirect)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		if (targetDirection.IsNearlyZero(9.999999747378752E-05))
		{
			SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(Vector.ZeroVector));
			return;
		}
		if (WanderDirectionType == EWanderDirectionType.FBLR)
		{
			SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(targetDirection));
			return;
		}
		bool flag = true;
		if (Time.Instance.Now - LastInputForwardRight.Item2 < 1000.0)
		{
			flag = LastInputForwardRight.Item1;
		}
		else
		{
			if (WanderDirectionType == EWanderDirectionType.FB)
			{
				flag = relativeDirect.X > 0.0;
			}
			else
			{
				if (WanderDirectionType != EWanderDirectionType.LR)
				{
					return;
				}
				flag = relativeDirect.Y > 0.0;
			}
			if (LastInputForwardRight.Item1 != flag)
			{
				LastInputForwardRight.Item1 = flag;
				LastInputForwardRight.Item2 = Time.Instance.Now;
			}
		}
		switch (WanderDirectionType)
		{
		case EWanderDirectionType.FB:
			if (flag)
			{
				SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(ActorForwardProxy));
				break;
			}
			TmpVector.DeepCopy(ActorForwardProxy);
			TmpVector.MultiplyEqual(-1.0);
			SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
			break;
		case EWanderDirectionType.LR:
			if (flag)
			{
				SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(ActorRightProxy));
				break;
			}
			TmpVector.DeepCopy(ActorRightProxy);
			TmpVector.MultiplyEqual(-1.0);
			SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(TmpVector));
			break;
		}
	}

	public int SetOtherMeshCollisionEnabled(ECollisionEnabled newType, string reason)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int result = DisableMeshCollisionEnabledHandle.Disable(reason, ((object)this).GetType().Name);
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return result;
		}
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionEnabled(newType);
		return result;
	}

	public bool ResetMeshEnableCollision(int handle)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DisableMeshCollisionEnabledHandle.Enable(handle, ((object)this).GetType().Name);
		if (!flag)
		{
			return flag;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return flag;
		}
		if ((int)TEnumAsByte<ECollisionEnabled>.op_Implicit(((UPrimitiveComponent)((ACharacter)Actor).Mesh).GetCollisionEnabled()) == 0)
		{
			return flag;
		}
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionEnabled((ECollisionEnabled)0);
		return flag;
	}

	public bool SetMeshCollisionEnabled(ECollisionEnabled newType, string reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if ((int)newType != 0)
		{
			if (MeshHandleForCollisionEnabled.HasValue)
			{
				return false;
			}
			MeshHandleForCollisionEnabled = SetOtherMeshCollisionEnabled(newType, reason);
			return true;
		}
		if (!MeshHandleForCollisionEnabled.HasValue)
		{
			return false;
		}
		ResetMeshEnableCollision(MeshHandleForCollisionEnabled.Value);
		MeshHandleForCollisionEnabled = null;
		return true;
	}

	public int SetOtherMeshCollisionObjectType(ECollisionChannel newType, string reason)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		int result = DisableMeshCollisionObjectTypeHandle.Disable(reason, ((object)this).GetType().Name);
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return result;
		}
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionObjectType(newType);
		return result;
	}

	public bool ResetMeshCollisionObjectType(int handle)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DisableMeshCollisionObjectTypeHandle.Enable(handle, ((object)this).GetType().Name);
		if (!flag)
		{
			return flag;
		}
		AActor? actorInternal = ActorInternal;
		if (actorInternal == null || !((UnrealObject)actorInternal).IsValid())
		{
			return flag;
		}
		if (((UPrimitiveComponent)((ACharacter)Actor).Mesh).GetCollisionObjectType() == TEnumAsByte<ECollisionChannel>.op_Implicit((ECollisionChannel)2))
		{
			return flag;
		}
		((UPrimitiveComponent)((ACharacter)Actor).Mesh).SetCollisionObjectType((ECollisionChannel)2);
		return flag;
	}

	public bool SetMeshCollisionObjectType(ECollisionChannel newType, string reason)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if ((int)newType != 2)
		{
			if (MeshHandleForCollisionType.HasValue)
			{
				return false;
			}
			MeshHandleForCollisionType = SetOtherMeshCollisionObjectType(newType, reason);
			return true;
		}
		if (!MeshHandleForCollisionType.HasValue)
		{
			return false;
		}
		ResetMeshCollisionObjectType(MeshHandleForCollisionType.Value);
		MeshHandleForCollisionType = null;
		return true;
	}

	private void UpdateGameBudgetFightingState()
	{
		if (GameBudgetInterfaceController.IsOpen && ((EntityComponent)this).Entity.GameBudgetConfig != null && ((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
		{
			bool? flag = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>()?.IsInFighting;
			bool flag2 = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>()?.BasePlatform != null;
			UKuroGameBudgetAllocatorCSharpInterface.MarkActorInFighting(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, (flag == true) | flag2);
		}
	}

	public override FTransformDouble GetSocketTransform(FName socketName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Entity.IsInit)
		{
			return CreatureData.D_GetTransform();
		}
		if (!FNameUtil.IsNothing(socketName))
		{
			TsBaseCharacter actor = Actor;
			if (((USceneComponent)((ACharacter)actor).Mesh).DoesSocketExist(socketName))
			{
				return ((USceneComponent)((ACharacter)actor).Mesh).D_GetSocketTransform(socketName, (ERelativeTransformSpace)0);
			}
		}
		return ActorTransform;
	}

	public override FVectorDouble GetSocketLocation(FName socketName)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).Entity.IsInit)
		{
			return CreatureData.GetLocation();
		}
		if (!FNameUtil.IsNothing(socketName))
		{
			USkeletalMeshComponent mesh = ((ACharacter)Actor).Mesh;
			if (((USceneComponent)mesh).DoesSocketExist(socketName))
			{
				return ((USceneComponent)mesh).D_GetSocketLocation(socketName);
			}
		}
		return ActorLocation;
	}

	public void SetActorXRayState(bool enable)
	{
		if (!IsRoleAndCtrlByMe)
		{
			return;
		}
		USkeletalMeshComponent mesh = ((ACharacter)Actor).Mesh;
		if (mesh != null)
		{
			mesh.SetRenderInKuroXRayPass(enable);
		}
		if (ExtraSkeletalMeshComponents != null)
		{
			USkeletalMeshComponent[] extraSkeletalMeshComponents = ExtraSkeletalMeshComponents;
			foreach (USkeletalMeshComponent obj in extraSkeletalMeshComponents)
			{
				if (obj != null)
				{
					obj.SetRenderInKuroXRayPass(enable);
				}
			}
		}
		if (XRaySkipTranslucentDisabled != enable)
		{
			XRaySkipTranslucentDisabled = enable;
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, enable ? "r.KuroXRay.SkipTranslucent 0" : "r.KuroXRay.SkipTranslucent 1", (APlayerController)null);
		}
	}

	public void SetActorXRayColor(FLinearColor color)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsRoleAndCtrlByMe)
		{
			return;
		}
		USkeletalMeshComponent mesh = ((ACharacter)Actor).Mesh;
		if (mesh != null)
		{
			mesh.SetKuroXRayColor(color);
		}
		if (ExtraSkeletalMeshComponents == null)
		{
			return;
		}
		USkeletalMeshComponent[] extraSkeletalMeshComponents = ExtraSkeletalMeshComponents;
		foreach (USkeletalMeshComponent obj in extraSkeletalMeshComponents)
		{
			if (obj != null)
			{
				obj.SetKuroXRayColor(color);
			}
		}
	}

	public void SetSceneTrailState(bool enable)
	{
		if (SkeletalMesh != null)
		{
			((UPrimitiveComponent)SkeletalMesh).SetRenderKuroTrail(enable);
		}
	}

	public void AddExtraSkeletalMeshComponent(USkeletalMeshComponent skeletalMeshComponent)
	{
		if (ExtraSkeletalMeshComponents == null)
		{
			ExtraSkeletalMeshComponents = new USkeletalMeshComponent[0];
		}
		USkeletalMeshComponent[] extraSkeletalMeshComponents = ExtraSkeletalMeshComponents;
		ExtraSkeletalMeshComponents = new USkeletalMeshComponent[extraSkeletalMeshComponents.Length + 1];
		extraSkeletalMeshComponents.CopyTo(ExtraSkeletalMeshComponents, 0);
		ExtraSkeletalMeshComponents[extraSkeletalMeshComponents.Length] = skeletalMeshComponent;
	}

	public USkeletalMeshComponent[]? GetExtraSkeletalMeshComponent()
	{
		return ExtraSkeletalMeshComponents;
	}

	private void WaitForPhysicStreaming(Nullable location)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		if (!UObjectGlobals.GetWorld((UObject)(object)GlobalData.World).K2_GetWorldSettings().bEnableWorldPartition)
		{
			CharacterReady();
			return;
		}
		if (!location.HasValue)
		{
			Log.Instance.Error((ELogModule)29, (ELogAuthor)7, "[WaitForPhysicStreaming]location参数无效,无法生成实体", new ReadOnlySpan<(string, object)>(("PbDataId", (object)CreatureData.GetPbDataId())));
			return;
		}
		UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UWorldPartitionSubsystem.StaticClass()));
		UWorldPartitionSubsystem worldPartitionSubsystem = (UWorldPartitionSubsystem)(object)((subsystem is UWorldPartitionSubsystem) ? subsystem : null);
		FWorldPartitionStreamingQuerySource val = new FWorldPartitionStreamingQuerySource();
		FVectorDouble value = location.Value;
		val.Location = FVectorDouble.op_Implicit(ref value);
		val.Radius = 1000f;
		val.bUseGridLoadingRange = false;
		val.bEnableDataLayerTest = false;
		val.bDataLayersOnly = false;
		val.bSpatialQuery = true;
		FWorldPartitionStreamingQuerySource val2 = val;
		TArray<FWorldPartitionStreamingQuerySource> querySources = new TArray<FWorldPartitionStreamingQuerySource>();
		querySources.Add(val2);
		if (PhysicStreamingWaitTimerId != null)
		{
			TimerSystem.Instance.Remove(PhysicStreamingWaitTimerId);
		}
		PhysicStreamingWaitTimerId = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			if (worldPartitionSubsystem.IsStreamingCompletedWithPhysicsReady((EWorldPartitionRuntimeCellState)1, ref querySources))
			{
				Entity entity = ((EntityComponent)this).Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					TimerSystem.Instance.Remove(PhysicStreamingWaitTimerId);
					PhysicStreamingWaitTimerId = null;
					if (!IsCharacterReady)
					{
						CharacterReady();
					}
					else
					{
						SetActorToGameBudget();
					}
				}
			}
		}), 500f, 1f, (Stat)null, (string)null, true);
	}

	public void RefreshCurrentFloor()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		FFindFloorResult currentFloor = ((ACharacter)Actor).CharacterMovement.CurrentFloor;
		((ACharacter)Actor).CharacterMovement.D_K2_FindFloor(ActorLocation, ref currentFloor);
		((ACharacter)Actor).CharacterMovement.CurrentFloor = currentFloor;
	}

	private void CharacterReady()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Invalid comparison between Unknown and I4
		SetActorToGameBudget();
		EventSystem.Instance.EmitWithTarget<int, EMovementMode, EMovementMode, byte, byte>(((EntityComponent)this).Entity, EEventName.CharMovementModeChanged, ((ObjectBase)((EntityComponent)this).Entity).Id, TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)Actor).CharacterMovement.DefaultLandMovementMode), TEnumAsByte<EMovementMode>.op_Implicit(((ACharacter)Actor).CharacterMovement.MovementMode), 0, 0);
		bool flag = NeedFixBornLocation;
		if ((int)GameModeModel.Instance.InstanceType == 1 && !GameModeModel.Instance.RenderAssetDone)
		{
			flag = false;
		}
		if (flag)
		{
			FixedBornLocation = true;
			FixBornLocationByMovementMode();
			if (IsRoleAndCtrlByMe)
			{
				Actor.KuroSetMovementMode(new SetMovementModeInfo
				{
					Mode = (EMovementMode)1,
					Context = "[CharacterActorComponent.CharacterReady]"
				});
			}
		}
		((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>()?.SetLoadCompletePlayer(CreatureModel.Instance.GetPlayerId());
		if ((int)EntityType == 0 || (int)EntityType == 7)
		{
			SetSceneTrailState(enable: true);
		}
		SetCapsuleDither();
		IsCharacterReady = true;
		EventSystem.Instance.Emit(EEventName.CharBornFinished, ((ObjectBase)((EntityComponent)this).Entity).Id);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharBornFinished, ((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	private void OnBasePlatformChanged()
	{
		UpdateGameBudgetFightingState();
	}

	private void OnEncloseSpaceTypeChange(EStreamingHandleType mode)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		if (mode == EStreamingHandleType.EnterEncloseSpace && IsCharacterReady)
		{
			((EntityComponent)this).Entity.UnregisterFromGameBudgetController();
			WaitForPhysicStreaming(ActorLocation);
		}
		else if (mode == EStreamingHandleType.FinishExitEncloseSpace && PhysicStreamingWaitTimerId != null)
		{
			TimerSystem.Instance.Remove(PhysicStreamingWaitTimerId);
			PhysicStreamingWaitTimerId = null;
			if (IsCharacterReady)
			{
				SetActorToGameBudget();
			}
			else
			{
				CharacterReady();
			}
		}
	}

	protected int? GetBodyTagFromBodyType(string? type)
	{
		return type switch
		{
			"FemaleS" => (int?)GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.FemaleS"], 
			"FemaleM" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.FemaleM"], 
			"FemaleXL" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.FemaleXL"], 
			"FemaleMS" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.FemaleMS"], 
			"MaleS" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.MaleS"], 
			"MaleM" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.MaleM"], 
			"MaleXL" => GameplayTagDefine.EGameplayTagId["角色.Common.角色体型.MaleXL"], 
			_ => null, 
		};
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		GetStatMap = null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)(object)componentTemplate;
		if (characterActorComponent.DefaultControllerInternal == null)
		{
			DefaultControllerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultControllerInternal), "DefaultControllerInternal"))
		{
			return false;
		}
		if (characterActorComponent.InputDirectInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputDirectInternal), "InputDirectInternal"))
		{
			return false;
		}
		InputDirectSpaceInternal = characterActorComponent.InputDirectSpaceInternal;
		if (characterActorComponent.InputRotatorInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputRotatorInternal), "InputRotatorInternal"))
		{
			return false;
		}
		if (characterActorComponent.InputQuatInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputQuatInternal), "InputQuatInternal"))
		{
			return false;
		}
		if (characterActorComponent.InputFacingInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputFacingInternal), "InputFacingInternal"))
		{
			return false;
		}
		UseControllerRotation = characterActorComponent.UseControllerRotation;
		NewestInputFacingType = characterActorComponent.NewestInputFacingType;
		OverrideTurnSpeed = characterActorComponent.OverrideTurnSpeed;
		DisableKey = characterActorComponent.DisableKey;
		IsSummonsAndCtrlByMe = characterActorComponent.IsSummonsAndCtrlByMe;
		if (characterActorComponent.FloorLocationInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloorLocationInternal), "FloorLocationInternal"))
		{
			return false;
		}
		IsDefaultCapsuleInternal = characterActorComponent.IsDefaultCapsuleInternal;
		CurrentCapsuleSizeHandle = characterActorComponent.CurrentCapsuleSizeHandle;
		IsBossInternal = characterActorComponent.IsBossInternal;
		MoveControlledInternal = characterActorComponent.MoveControlledInternal;
		MoveControlledRemainTime = characterActorComponent.MoveControlledRemainTime;
		EnableVoxelDetectionInteral = characterActorComponent.EnableVoxelDetectionInteral;
		WanderDirectionTypeInternal = characterActorComponent.WanderDirectionTypeInternal;
		if (characterActorComponent.PhysicStreamingWaitTimerId == null)
		{
			PhysicStreamingWaitTimerId = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PhysicStreamingWaitTimerId), "PhysicStreamingWaitTimerId"))
		{
			return false;
		}
		if (characterActorComponent.ExtraSkeletalMeshComponents == null)
		{
			ExtraSkeletalMeshComponents = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExtraSkeletalMeshComponents), "ExtraSkeletalMeshComponents"))
		{
			return false;
		}
		IsCharacterReady = characterActorComponent.IsCharacterReady;
		IsChangingMeshAnim = characterActorComponent.IsChangingMeshAnim;
		ShowDebug = characterActorComponent.ShowDebug;
		if (characterActorComponent.SetRotationRequestProxy == null)
		{
			SetRotationRequestProxy = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SetRotationRequestProxy), "SetRotationRequestProxy"))
		{
			return false;
		}
		if (characterActorComponent.InputDirectConvertedInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputDirectConvertedInternal), "InputDirectConvertedInternal"))
		{
			return false;
		}
		IsPartHitInternal = characterActorComponent.IsPartHitInternal;
		FixedBornLocation = characterActorComponent.FixedBornLocation;
		NeedFixBornLocation = characterActorComponent.NeedFixBornLocation;
		if (characterActorComponent.MapPartHitConf != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MapPartHitConf), "MapPartHitConf"))
		{
			return false;
		}
		if (characterActorComponent.MapPartCollision != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MapPartCollision), "MapPartCollision"))
		{
			return false;
		}
		if (characterActorComponent.PartHitConf == null)
		{
			PartHitConf = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartHitConf), "PartHitConf"))
		{
			return false;
		}
		if (characterActorComponent.AimParts != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AimParts), "AimParts"))
		{
			return false;
		}
		if (characterActorComponent.LockOnParts != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LockOnParts), "LockOnParts"))
		{
			return false;
		}
		if (characterActorComponent.LockOnConfig == null)
		{
			LockOnConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LockOnConfig), "LockOnConfig"))
		{
			return false;
		}
		if (characterActorComponent.CameraLockOnConfig == null)
		{
			CameraLockOnConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CameraLockOnConfig), "CameraLockOnConfig"))
		{
			return false;
		}
		if (characterActorComponent.OcclusionDitherConfig == null)
		{
			OcclusionDitherConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OcclusionDitherConfig), "OcclusionDitherConfig"))
		{
			return false;
		}
		StartHideDistance = characterActorComponent.StartHideDistance;
		CompleteHideDistance = characterActorComponent.CompleteHideDistance;
		StartDitherValue = characterActorComponent.StartDitherValue;
		if (characterActorComponent.HitEnabledPartComponents != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitEnabledPartComponents), "HitEnabledPartComponents"))
		{
			return false;
		}
		HitEnabledPartComponentsDirty = characterActorComponent.HitEnabledPartComponentsDirty;
		if (characterActorComponent.PartComponentsEnable != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartComponentsEnable), "PartComponentsEnable"))
		{
			return false;
		}
		LastInputForwardRight = characterActorComponent.LastInputForwardRight;
		if (characterActorComponent.DisableMeshCollisionEnabledHandle == null)
		{
			DisableMeshCollisionEnabledHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableMeshCollisionEnabledHandle), "DisableMeshCollisionEnabledHandle"))
		{
			return false;
		}
		MeshHandleForCollisionEnabled = characterActorComponent.MeshHandleForCollisionEnabled;
		if (characterActorComponent.DisableMeshCollisionObjectTypeHandle == null)
		{
			DisableMeshCollisionObjectTypeHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DisableMeshCollisionObjectTypeHandle), "DisableMeshCollisionObjectTypeHandle"))
		{
			return false;
		}
		MeshHandleForCollisionType = characterActorComponent.MeshHandleForCollisionType;
		return true;
	}
}
