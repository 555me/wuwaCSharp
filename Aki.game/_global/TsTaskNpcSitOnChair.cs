using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Pawn.Component;
using CSharpScript.Game.NewWorld.Pawn.Controllers;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChair.TsTaskNpcSitOnChair_C")]
public class TsTaskNpcSitOnChair : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private enum ETaskPhase
	{
		None,
		Execute,
		MoveNearby,
		MoveClose,
		TurnTo,
		PlayMontage,
		MoveAway,
		Finish
	}

	private const int TOLERANCE = 10;

	private const int TURN_SPEED = 200;

	private const int NEARBY_CHAIR_OFFSET = 70;

	private const int MOVE_TO_CHAIR_SPEED = 70;

	private const int MOVE_TO_NEARBY_CHAIR_SPEED = 100;

	private const int MOVE_TO_CHAIR_DISTANCE_TOLERANCE = 5;

	private const int MODEL_BUFFER_SMOOTH_TIME = 200;

	private EMovementMode MovementMode;

	private int PlayingMontage = -1;

	private ETaskPhase PhaseInternal;

	private bool IsExecuteMoveNearby;

	private bool IsExecuteMoveClose;

	private bool IsExecuteTurnTo;

	private bool IsExecutePlayMontage;

	private bool NeedSetSeatMorph;

	private bool IsExecuteMoveAway;

	private Entity? Entity;

	private CharacterActorComponent? Character;

	private BaseMoveComponent? MoveComp;

	private CharacterAnimationComponent? AnimComp;

	private PawnChairController? ChairController;

	private bool IsInitTsVariables;

	private int TsChairEntityId;

	private string TsMontagePath = "";

	private float TsLoopDuration;

	private int TsRepeatTimes;

	private Vector? ChairNearbyPos;

	private Vector? ChairSitPos;

	private Vector? TempVec;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChair.TsTaskNpcSitOnChair_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_ChairEntityId;

	private static int __PropertyOffset_MontagePath;

	private static int __PropertyOffset_LoopDuration;

	private static int __PropertyOffset_RepeatTimes;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int ChairEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChairEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChairEntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string MontagePath
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontagePath), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float LoopDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LoopDuration) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RepeatTimes
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RepeatTimes) = value;
		}
	}

	private ETaskPhase Phase
	{
		get
		{
			return PhaseInternal;
		}
		set
		{
			if (PhaseInternal != value)
			{
				PhaseInternal = value;
			}
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsChairEntityId = ChairEntityId;
			TsMontagePath = MontagePath;
			TsLoopDuration = LoopDuration;
			TsRepeatTimes = RepeatTimes;
			ChairNearbyPos = Vector.Create();
			ChairSitPos = Vector.Create();
			TempVec = Vector.Create();
		}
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
		if (((object)this).GetType() == typeof(TsTaskNpcSitOnChair) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		Character = Entity.GetComponent<CharacterActorComponent>();
		MoveComp = Entity.GetComponent<BaseMoveComponent>();
		AnimComp = Entity.GetComponent<CharacterAnimationComponent>();
		BaseMoveComponent? moveComp = MoveComp;
		if (moveComp != null)
		{
			UCharacterMovementComponent? characterMovement = moveComp.CharacterMovement;
			if (((characterMovement != null) ? new bool?(((UnrealObject)characterMovement).IsValid()) : ((bool?)null)) == true)
			{
				EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(TsChairEntityId);
				object obj;
				if (entityByPbDataId == null)
				{
					obj = null;
				}
				else
				{
					WorldEntity? entity = entityByPbDataId.Entity;
					obj = ((entity == null) ? null : ((Entity)entity).GetComponent<PawnInteractNewComponent>()?.GetSubEntityInteractLogicController());
				}
				ChairController = obj as PawnChairController;
				if (ChairController == null || !ChairController.IsSceneInteractionLoadCompleted())
				{
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else if (TsMontagePath == "")
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					ref(string, object) reference2 = ref buffer[0];
					val = ((UnrealUObject)ownerController).GetClass();
					reference2 = ("Type", val.GetName());
					buffer[1] = ("PbDataId", Character.CreatureData.GetPbDataId());
					instance2.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskSitOnChair]无效的Montage路径", (ReadOnlySpan<(string, object)>)buffer);
					((UBTTask_BlueprintBase)this).FinishExecute(true);
				}
				else
				{
					Phase = ETaskPhase.Execute;
				}
				return;
			}
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		ref(string, object) reference3 = ref buffer2[0];
		val = ((UnrealUObject)ownerController).GetClass();
		reference3 = ("Type", val.GetName());
		buffer2[1] = ("PbDataId", Character.CreatureData.GetPbDataId());
		instance3.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskSitOnChair]MoveComp不合法", (ReadOnlySpan<(string, object)>)buffer2);
		((UBTTask_BlueprintBase)this).FinishExecute(true);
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
		if (((object)this).GetType() == typeof(TsTaskNpcSitOnChair) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		switch (Phase)
		{
		case ETaskPhase.Execute:
			Phase = ETaskPhase.MoveNearby;
			break;
		case ETaskPhase.MoveNearby:
			ExecuteMoveNearby();
			break;
		case ETaskPhase.MoveClose:
			ExecuteMoveClose();
			break;
		case ETaskPhase.TurnTo:
			ExecuteTurnTo();
			break;
		case ETaskPhase.PlayMontage:
			ExecutePlayMontage();
			break;
		case ETaskPhase.MoveAway:
			ExecuteMoveAway();
			break;
		case ETaskPhase.Finish:
			Finish(bSuccess: true);
			break;
		default:
			Log.Instance.Error((ELogModule)27, (ELogAuthor)51, "[TsTaskTurnAndSit] 阶段切换出错", new ReadOnlySpan<(string, object)>(("CurPhase", (object)Phase)));
			break;
		}
	}

	protected override void OnAbort()
	{
		if (Phase == ETaskPhase.MoveNearby || Phase == ETaskPhase.MoveClose || Phase == ETaskPhase.MoveAway)
		{
			MoveComp?.StopMoveNew();
		}
		else if (Phase == ETaskPhase.TurnTo)
		{
			Character?.ClearInput();
		}
		else
		{
			if (Phase != ETaskPhase.PlayMontage)
			{
				return;
			}
			if (NeedSetSeatMorph)
			{
				NeedSetSeatMorph = false;
				if (AnimComp != null && ChairController?.Entity != null)
				{
					AnimController.Instance.SetSeatMorph(ChairController.Entity, ((ObjectBase)((EntityComponent)AnimComp).Entity).Id, 0.0);
				}
			}
			Entity? entity = Entity;
			BasePerformComponent basePerformComponent = ((entity != null) ? entity.GetComponent<BasePerformComponent>() : null);
			if (PlayingMontage != -1)
			{
				basePerformComponent?.VolatileMontageStopByLoad(EPerformMode.Ecology, PlayingMontage, EStopMethod.BlendOut);
				PlayingMontage = -1;
			}
		}
	}

	protected override void OnClear()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		MovementMode = (EMovementMode)0;
		IsExecuteMoveNearby = false;
		IsExecuteMoveClose = false;
		IsExecuteTurnTo = false;
		IsExecutePlayMontage = false;
		IsExecuteMoveAway = false;
	}

	private void ExecuteMoveNearby()
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteMoveNearby)
		{
			IsExecuteMoveNearby = true;
			ChairController.Possess(Entity);
			Vector sitLocation = ChairController.GetSitLocation();
			ChairController.GetForwardDirection().Multiply(70.0, ChairNearbyPos);
			ChairNearbyPos.AdditionEqual(sitLocation);
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = 0,
				Position = ChairNearbyPos,
				MoveState = (EPatrolMoveState)1,
				MoveSpeed = 100f
			};
			List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
			MoveCharacterConfig config = new MoveCharacterConfig
			{
				Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
				Navigation = true,
				IsFly = false,
				DebugMode = true,
				Loop = false,
				Distance = 5f,
				Callback = (ELevelEventState result) =>
				{
					MoveComp?.StopMoveNew();
					Phase = ETaskPhase.MoveClose;
				},
				ReturnFalseWhenNavigationFailed = false
			};
			MoveComp.MoveAlongPath(config);
		}
	}

	private void ExecuteMoveClose()
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (!IsExecuteMoveClose)
		{
			IsExecuteMoveClose = true;
			ChairController.Possess(Entity);
			ChairController.IgnoreCollision();
			Vector actorLocationProxy = Character.ActorLocationProxy;
			Vector sitLocation = ChairController.GetSitLocation();
			ChairSitPos.Set(sitLocation.X, sitLocation.Y, actorLocationProxy.Z);
			MoveCharacterPoint item = new MoveCharacterPoint
			{
				Index = 0,
				Position = ChairSitPos,
				MoveState = (EPatrolMoveState)1,
				MoveSpeed = 70f
			};
			List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
			MoveCharacterConfig config = new MoveCharacterConfig
			{
				Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
				Navigation = true,
				IsFly = false,
				DebugMode = true,
				Loop = false,
				Distance = 5f,
				Callback = (ELevelEventState result) =>
				{
					MoveComp?.StopMoveNew();
					Phase = ETaskPhase.TurnTo;
				},
				ReturnFalseWhenNavigationFailed = false
			};
			MoveComp.MoveAlongPath(config);
		}
	}

	private void ExecuteTurnTo()
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecuteTurnTo)
		{
			if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(Character) < 10f)
			{
				MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
				Phase = ETaskPhase.PlayMontage;
			}
		}
		else
		{
			IsExecuteTurnTo = true;
			ChairController.GetForwardDirection().Multiply(200.0, TempVec);
			TempVec.AdditionEqual(ChairNearbyPos);
			MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MoveComp.CharacterMovement.MovementMode);
			MoveComp.CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
			AiControllerLibrary.TurnToTarget(Character, TempVec, 200f);
		}
	}

	private void ExecutePlayMontage()
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecutePlayMontage)
		{
			if (NeedSetSeatMorph && AnimComp != null && ChairController?.Entity != null)
			{
				UAnimInstance? animInstance = AnimComp.GetAnimInstance();
				float num = ((animInstance != null) ? animInstance.GetCurveValue(CharacterNameDefines.Instance.SEAT_MORPH) : 0f);
				AnimController.Instance.SetSeatMorph(ChairController.Entity, ((ObjectBase)((EntityComponent)AnimComp).Entity).Id, num);
			}
			return;
		}
		IsExecutePlayMontage = true;
		PawnChairController? chairController = ChairController;
		bool? flag;
		if (chairController == null)
		{
			flag = null;
		}
		else
		{
			Entity? entity = chairController.Entity;
			flag = ((entity == null) ? ((bool?)null) : entity.GetComponent<SceneItemProceduralMaterialComponent>()?.HasCustomType(SceneItemProceduralMaterialComponent.ECustomPrimitiveDataSceneItemType.Chair));
		}
		bool? flag2 = flag;
		NeedSetSeatMorph = flag2 == true && AnimComp != null;
		AnimComp?.SetLocationAndRotatorWithModelBuffer(ChairSitPos.ToUeVector(false), Character.ActorRotationProxy.ToUeRotator(), 200f, "TsTaskNpcSitOnChair.ExecuteTurnToFinish");
		BasePerformComponent component = Entity.GetComponent<BasePerformComponent>();
		PlayingMontage = component.VolatileMontagePlayByLoad(EPerformMode.Ecology, TsMontagePath, null, null, (UAnimMontage? montage, bool _) =>
		{
			if (montage != null)
			{
				Phase = ETaskPhase.MoveAway;
			}
			else
			{
				((UBTTask_BlueprintBase)this).FinishExecute(true);
			}
		}, TsLoopDuration, TsRepeatTimes, false, false, false);
	}

	private void ExecuteMoveAway()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (IsExecuteMoveAway)
		{
			return;
		}
		if (NeedSetSeatMorph)
		{
			NeedSetSeatMorph = false;
			if (AnimComp != null && ChairController?.Entity != null)
			{
				AnimController.Instance.SetSeatMorph(ChairController.Entity, ((ObjectBase)((EntityComponent)AnimComp).Entity).Id, 0.0);
			}
		}
		IsExecuteMoveAway = true;
		ChairController.UnPossess(Entity);
		MoveCharacterPoint item = new MoveCharacterPoint
		{
			Index = 0,
			Position = ChairNearbyPos,
			MoveState = (EPatrolMoveState)1,
			MoveSpeed = 70f
		};
		List<MoveCharacterPoint> list = new List<MoveCharacterPoint> { item };
		MoveCharacterConfig config = new MoveCharacterConfig
		{
			Points = OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>.op_Implicit((IList<MoveCharacterPoint>)list),
			Navigation = true,
			IsFly = false,
			DebugMode = true,
			Loop = false,
			Distance = 5f,
			Callback = (ELevelEventState result) =>
			{
				MoveComp.StopMoveNew();
				ChairController.ResetCollision();
				ChairController.UnPossess(Entity);
				Phase = ETaskPhase.Finish;
			},
			ReturnFalseWhenNavigationFailed = false
		};
		MoveComp.MoveAlongPath(config);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskNpcSitOnChair.TsTaskNpcSitOnChair_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskNpcSitOnChair()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskNpcSitOnChair(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskNpcSitOnChair(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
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
}
