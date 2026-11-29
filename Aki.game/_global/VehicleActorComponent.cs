using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Data.Fight.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;
using UnrealEngine.Extension;

public class VehicleActorComponent : BaseActorComponent
{
	public enum ENewestInputFacingType
	{
		All,
		Rotator,
		Facing
	}

	public VehicleInputComponent? InputComp;

	public bool ShowDebug;

	protected FunctionRequestProxy<FunctionRequestWithPriority<ESetRotationPriority>>? SetRotationRequestProxy;

	protected AController? DefaultControllerInternal;

	private BP_PartHitEffect_C? PartHitConf;

	public float StartHideDistance;

	public float CompleteHideDistance;

	public float StartDitherValue;

	[StaticVariableRuleIgnore]
	protected static Vector TmpVector = Vector.Create(0.0, 0.0, 0.0);

	[StaticVariableRuleIgnore]
	protected static Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector InputDirectInternal = Vector.Create(0.0, 0.0, 0.0);

	private EInputDirectSpace InputDirectSpaceInternal;

	private readonly Rotator InputRotatorInternal = Rotator.Create(0f, 0f, 0f);

	private readonly Vector InputFacingInternal = Vector.Create(1.0, 0.0, 0.0);

	protected ENewestInputFacingType NewestInputFacingType;

	public float? OverrideTurnSpeed = 0f;

	private readonly Vector InputDirectConvertedInternal = Vector.Create(0.0, 0.0, 0.0);

	public AController? DefaultController => DefaultControllerInternal;

	public TsBaseVehicle Actor => ActorInternal as TsBaseVehicle;

	public TsBaseVehicle? VehicleOwner => ActorInternal as TsBaseVehicle;

	public override USkeletalMeshComponent? SkeletalMesh => ((ACharacter)Actor).Mesh;

	public Vector InputDirectProxy => InputDirectInternal;

	public FVector InputDirect
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return InputDirectInternal.ToUeVectorOld();
		}
	}

	public EInputDirectSpace InputDirectSpace => InputDirectSpaceInternal;

	public Rotator InputRotatorProxy
	{
		get
		{
			if (NewestInputFacingType == ENewestInputFacingType.Facing)
			{
				if (VehicleMoveComp == null || VehicleMoveComp.IsStandardGravity)
				{
					InputRotatorInternal.Set((float)(Math.Asin(InputFacingInternal.Z) * 57.295780181884766), (float)MathUtils.Instance.GetAngleByVector2D((IVector)(object)InputFacingInternal), 0f);
				}
				else
				{
					TmpVector.Multiply(-1.0, TmpVector);
					MathUtils.Instance.LookRotationForwardFirst(InputFacingInternal, TmpVector, (object)TmpQuat);
					TmpQuat.Rotator(InputRotatorInternal);
				}
				NewestInputFacingType = ENewestInputFacingType.All;
			}
			return InputRotatorInternal;
		}
	}

	public Vector InputFacingProxy
	{
		get
		{
			if (NewestInputFacingType == ENewestInputFacingType.Rotator)
			{
				if (VehicleMoveComp == null || VehicleMoveComp.IsStandardGravity)
				{
					float num = InputRotatorInternal.Pitch * ((float)Math.PI / 180f);
					InputFacingInternal.Z = Math.Sin(num);
					double num2 = Math.Cos(num);
					float num3 = InputRotatorInternal.Yaw * ((float)Math.PI / 180f);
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

	public override Vector ActorGravityDirectProxy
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

	public override bool NeedCreateInternal => true;

	public override bool NeedInitInternal => true;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedChangeTimeDilationInternal => true;

	public UPrimitiveComponent GetPrimitiveComponent()
	{
		return (UPrimitiveComponent)(object)SkeletalMesh;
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

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		base.OnInitData(args);
		SetRotationRequestProxy = new FunctionRequestProxy<FunctionRequestWithPriority<ESetRotationPriority>>();
		if (!InitCreatureData())
		{
			return false;
		}
		return true;
	}

	protected override void InitSizeInternal()
	{
		RadiusInternal = ((ACharacter)Actor).CapsuleComponent.CapsuleRadius;
		HalfHeightInternal = ((ACharacter)Actor).CapsuleComponent.CapsuleHalfHeight;
		DefaultRadiusInternal = RadiusInternal;
		DefaultHalfHeightInternal = HalfHeightInternal;
	}

	protected override bool OnInit()
	{
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		((EntityComponent)this).OnInit();
		int modelId = CreatureDataInternal.GetModelId();
		if (modelId == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("PbDataId", CreatureData.GetPbDataId());
			instance.Error((ELogModule)29, (ELogAuthor)3, "[SceneItemActorComponent.OnInit] 加载actor失败，无法找到modelId", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		AActor actorInternal = InitActorNew(modelId);
		ActorInternal = actorInternal;
		if (ActorInternal == null || !((UnrealObject)ActorInternal).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer2[1] = ("PbDataId", CreatureData.GetPbDataId());
			instance2.Error((ELogModule)29, (ELogAuthor)3, "[VehicleActorComponent.OnInit] 加载actor失败。", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		if (!((UnrealUObject)ActorInternal).IsA(TsBaseVehicle.StaticClass()))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
			buffer3[0] = ("Name", ((UnrealUObject)ActorInternal).GetName());
			buffer3[1] = ("Class", ((UnrealUObject)ClassExtension.ToClass(((UnrealUObject)ActorInternal).GetClass())).GetName());
			buffer3[2] = ("CreatureDataId", CreatureDataInternal.GetCreatureDataId());
			buffer3[3] = ("ModelId", modelId);
			buffer3[4] = ("PbDataId", CreatureData.GetPbDataId());
			instance3.Error((ELogModule)29, (ELogAuthor)6, "[VehicleActorComponent.OnInit] Actor不是TsBaseVehicle", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (ActorInternal != null)
		{
			ActorInternal.OnDestroyed.Add((Action<AActor>)OnActorDestroy);
		}
		TsBaseVehicle tsBaseVehicle = ActorInternal as TsBaseVehicle;
		tsBaseVehicle.VehicleActorComponent = this;
		tsBaseVehicle.SetEntityId(((ObjectBase)((EntityComponent)this).Entity).Id);
		InitSizeInternal();
		AActor? actorInternal2 = ActorInternal;
		InitDefaultController((ACharacter)(object)((actorInternal2 is ACharacter) ? actorInternal2 : null));
		SetInputFacing(ActorForwardProxy);
		SetActorVisible(visible: false, "[VehicleActorComponent.OnInit] 默认隐藏");
		SetCollisionEnable(enable: false, "[VehicleActorComponent.OnInit] 默认关闭碰撞");
		SetTickEnable(enable: false, "[VehicleActorComponent.OnInit] 默认关闭Tick");
		LoadPartHitConf();
		tsBaseVehicle.CharRenderingComponent.Init(tsBaseVehicle.RenderType);
		ActorInternal.SetPrimitiveBlueprintTypeName(new FName(CreatureDataInternal.EntityPbModelConfigId));
		if (GameBudgetInterfaceController.IsOpen)
		{
			if (((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
			{
				UKuroGameBudgetAllocatorCSharpInterface.UpdateActor(ref ((EntityComponent)this).Entity.GameBudgetConfig.GroupName, ((EntityComponent)this).Entity.GameBudgetManagedToken, ActorInternal);
			}
			else
			{
				((EntityComponent)this).Entity.RegisterToGameBudgetController(ActorInternal);
			}
		}
		UKuroJsModelFunctionLibrary.UpdateEntityActor(((ObjectBase)((EntityComponent)this).Entity).Id, ActorInternal);
		return true;
	}

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		InputComp = ((EntityComponent)this).Entity.GetComponent<VehicleInputComponent>();
		VehicleMoveComp = ((EntityComponent)this).Entity.GetComponent<VehicleMoveComponent>();
		DebugMovementComp = ((EntityComponent)this).Entity.GetComponent<ActorDebugMovementComponent>();
		return true;
	}

	protected override void OnActivate()
	{
		base.OnActivate();
		SetActorVisible(visible: true, "[VehicleActorComponent.OnActivate] Visible");
		SetCollisionEnable(enable: true, "[VehicleActorComponent.OnActivate] Visible");
		SetTickEnable(enable: true, "[VehicleActorComponent.OnActivate] Visible");
		((AKuroBaseVehicle)Actor).VehicleMovementComponent.InitVehicleShapes();
		WorldController.Instance.SetActorDataByCreature(CreatureDataInternal, ActorInternal);
		bool flag = CreatureDataInternal.GetPlayerId() == CreatureModel.Instance.GetPlayerId();
		(int, MoveStateInfo)? entitySplineMoveInfo = VehiclePathMoveController.Instance.GetEntitySplineMoveInfo(((EntityComponent)this).Entity);
		SetAutonomous(flag || entitySplineMoveInfo.HasValue);
	}

	protected override bool OnClear()
	{
		AActor? actorInternal = ActorInternal;
		if (actorInternal != null && ((UnrealObject)actorInternal).IsValid())
		{
			ActorInternal.OnDestroyed.Remove((Action<AActor>)OnActorDestroy);
			if (ActorInternal is TsBaseVehicle { DitherEffectController: var ditherEffectController } tsBaseVehicle)
			{
				ditherEffectController?.Clear();
				tsBaseVehicle.DitherEffectController = null;
			}
			AActor? platformActor = Actor.PlatformActor;
			if (platformActor != null && ((UnrealObject)platformActor).IsValid())
			{
				Actor.PlatformActor.K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
			}
		}
		return base.OnClear();
	}

	protected override void OnDisable(string reason)
	{
		OnSetActorActive(active: false, reason);
	}

	protected override void OnEnable()
	{
		OnSetActorActive(active: true);
		ResetAllCachedTime();
	}

	protected AActor? InitActorNew(int modelId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent creatureDataInternal = CreatureDataInternal;
		FTransformDouble transform = creatureDataInternal.D_GetTransform();
		AActor result = null;
		CreatureDataInternal.SetModelConfig(modelId);
		SModelConfig modelConfig = CreatureDataInternal.GetModelConfig();
		if ((UnrealScriptStructProxy)(object)modelConfig == (UnrealScriptStructProxy)null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", creatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ModelId", modelId);
			instance.Error((ELogModule)29, (ELogAuthor)7, "[CharacterActorComponent.OnInit] 缺少ModelConfig配置", (ReadOnlySpan<(string, object)>)buffer);
			return result;
		}
		result = ActorUtils.LoadActorByModelConfig(modelConfig, transform);
		if (result == null || !((UnrealObject)result).IsValid())
		{
			return null;
		}
		if (result is TsBaseVehicle tsBaseVehicle)
		{
			ActorUtils.LoadAndChangeMeshAnim(((ACharacter)tsBaseVehicle).Mesh, modelConfig.网格体, modelConfig.动画蓝图);
		}
		return result;
	}

	protected override void OnChangeTimeDilation(float timeDilation)
	{
		float num = ((EntityComponent)this).Entity.GetComponent<PawnTimeScaleComponent>()?.CurrentTimeScale ?? 1f;
		ActorInternal.CustomTimeDilation = timeDilation * num;
	}

	protected override void SetMoveAutonomous(bool moveAutonomous, string reason = "")
	{
		CombatLog.Instance.Info(CombatLog.EDebugModule.Control, ((EntityComponent)this).Entity, "设置移动主控", (reason, (object)moveAutonomous));
		base.SetMoveAutonomous(moveAutonomous, reason);
		VehicleAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<VehicleAnimationComponent>();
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
	}

	protected void OnActorDestroy(AActor? aActor)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (!CreatureDataInternal.GetRemoveState())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureData", CreatureDataInternal.GetCreatureDataId());
			buffer[1] = ("ConfigType", CreatureDataInternal.GetEntityConfigType());
			buffer[2] = ("PbDataId", CreatureDataInternal.GetPbDataId());
			instance.Error((ELogModule)9, (ELogAuthor)3, "Entity还没销毁，Actor已经被销毁了，需检查造物点是否会使生成的实体掉出边界外", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void LoadPartHitConf()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UClassStackOnlyPtr val = ((UnrealUObject)Actor).GetClass();
		TSoftClassPtr<UObject> val2 = UKismetSystemLibrary.Conv_ClassToSoftClassReference(ref val);
		string characterResourcePath = UKismetSystemLibrary.Conv_SoftClassReferenceToString(ref val2);
		SCharacterFightInfo? characterFightInfo = WorldConfig.Instance.GetCharacterFightInfo(characterResourcePath);
		string text = ((characterFightInfo != null) ? ((FSoftObjectPtr)characterFightInfo.PartHitEffect).ToAssetPathName() : null);
		bool isValid = text != null && text.Length > 0 && text != "None";
		if (!isValid)
		{
			return;
		}
		ResourceSystem.Instance.LoadAsync<BP_PartHitEffect_C>(text, (Action<BP_PartHitEffect_C, string>)((BP_PartHitEffect_C? res, string _) =>
		{
			TsBaseVehicle actor = Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				PartHitConf = res;
				BP_PartHitEffect_C? partHitConf = PartHitConf;
				isValid = partHitConf != null && ((UnrealObject)partHitConf).IsValid();
				if (isValid && Actor != null)
				{
					StartHideDistance = PartHitConf.StartHideDistance;
					CompleteHideDistance = PartHitConf.CompleteHideDistance;
					StartDitherValue = PartHitConf.StartDitherValue;
				}
			}
		}), 100, "js_undefined");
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

	public void SetInputDirect(IVector value, bool clearGravityDirect = false, EInputDirectSpace space = EInputDirectSpace.World)
	{
		if (!MathUtils.Instance.IsValidVector(value, 100000000))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("x", ((IVector2D)value).X);
			buffer[1] = ("y", ((IVector2D)value).Y);
			buffer[2] = ("z", value.Z);
			instance.Error((ELogModule)29, (ELogAuthor)6, "SetInputDirect has NaN", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		InputDirectSpaceInternal = space;
		if (clearGravityDirect)
		{
			if (VehicleMoveComp == null || VehicleMoveComp.IsStandardGravity)
			{
				InputDirectInternal.DeepCopy(value);
				InputDirectInternal.Z = 0.0;
			}
			else
			{
				TmpVector.DeepCopy(value);
				Vector.VectorPlaneProject(TmpVector, VehicleMoveComp.GravityDirect, InputDirectInternal);
			}
		}
		else
		{
			InputDirectInternal.DeepCopy(value);
		}
	}

	public void SetInputDirectByNumber(float x, float y, float z, EInputDirectSpace space = EInputDirectSpace.World)
	{
		if (!MathUtils.Instance.IsValidNumbers((double)x, (double)y, (double)z, 100000000))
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

	public void SetInputFacing(Vector facing, bool clearGravityDirect = false)
	{
		InputFacingInternal.DeepCopy(facing);
		if (clearGravityDirect)
		{
			if (VehicleMoveComp == null || VehicleMoveComp.IsStandardGravity)
			{
				InputFacingInternal.Z = 0.0;
			}
			else
			{
				Vector.VectorPlaneProject(InputFacingInternal, VehicleMoveComp.GravityDirect, TmpVector);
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

	public void ClearInput()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SetInputDirect((IVector)(object)Vector.ZeroVector);
		SetInputFacing(ActorForwardProxy);
		SetOverrideTurnSpeed(0f);
	}

	public void InitDefaultController(ACharacter actor)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		DefaultControllerInternal = ((APawn)actor).GetController();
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

	public void CreateDefaultController(ACharacter actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		((APawn)actor).AIControllerClass = TSubclassOf<AController>.op_Implicit(AKuroAIController.StaticClass());
		((APawn)actor).SpawnDefaultController();
		DefaultControllerInternal = ((APawn)actor).GetController();
	}

	public void RestoreDefaultController()
	{
		if (DefaultController == null)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)58, "[VehicleActorComponent.RestoreDefaultController] 没有DefaultController,将导致这个实体部分功能失效比如移动,查看OnStart 有无正常初始化DefaultController", new ReadOnlySpan<(string, object)>(("Id", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
		}
		DefaultController.Possess((APawn)(object)Actor);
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

	public virtual bool SetActorTransformExceptMesh(FTransformDouble value, string context, bool sweep = true, ESetRotationPriority? priority = null)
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

	public virtual bool SetActorLocationAndRotationExceptMesh(FVectorDouble location, FRotator rotation, string context, bool sweep = true, ESetRotationPriority? priority = null)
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
		if (((AKuroBaseVehicle)Actor).VehicleMovementComponent != null)
		{
			((UMovementComponent)((AKuroBaseVehicle)Actor).VehicleMovementComponent).Velocity = val;
		}
		CachedActorVelocity.DeepCopy(v);
	}

	public void FixBornLocation(Vector? target = null, string context = "FixBornLocation")
	{
		((EntityComponent)this).Entity.GetComponent<BaseVehiclePerformComponent>()?.FixBornLocation(target, context);
	}

	public virtual void EnterFirstPersonMode()
	{
	}

	public virtual void ExitFirstPersonMode()
	{
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		VehicleActorComponent vehicleActorComponent = (VehicleActorComponent)(object)componentTemplate;
		if (vehicleActorComponent.InputComp == null)
		{
			InputComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputComp), "InputComp"))
		{
			return false;
		}
		ShowDebug = vehicleActorComponent.ShowDebug;
		if (vehicleActorComponent.SetRotationRequestProxy == null)
		{
			SetRotationRequestProxy = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SetRotationRequestProxy), "SetRotationRequestProxy"))
		{
			return false;
		}
		if (vehicleActorComponent.DefaultControllerInternal == null)
		{
			DefaultControllerInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultControllerInternal), "DefaultControllerInternal"))
		{
			return false;
		}
		if (vehicleActorComponent.PartHitConf == null)
		{
			PartHitConf = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PartHitConf), "PartHitConf"))
		{
			return false;
		}
		StartHideDistance = vehicleActorComponent.StartHideDistance;
		CompleteHideDistance = vehicleActorComponent.CompleteHideDistance;
		StartDitherValue = vehicleActorComponent.StartDitherValue;
		if (vehicleActorComponent.InputDirectInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputDirectInternal), "InputDirectInternal"))
		{
			return false;
		}
		InputDirectSpaceInternal = vehicleActorComponent.InputDirectSpaceInternal;
		if (vehicleActorComponent.InputRotatorInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputRotatorInternal), "InputRotatorInternal"))
		{
			return false;
		}
		if (vehicleActorComponent.InputFacingInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputFacingInternal), "InputFacingInternal"))
		{
			return false;
		}
		NewestInputFacingType = vehicleActorComponent.NewestInputFacingType;
		OverrideTurnSpeed = vehicleActorComponent.OverrideTurnSpeed;
		if (vehicleActorComponent.InputDirectConvertedInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputDirectConvertedInternal), "InputDirectConvertedInternal"))
		{
			return false;
		}
		return true;
	}
}
