using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToNpcVehicle.TsTaskTurnToNpcVehicle_C")]
public class TsTaskTurnToNpcVehicle : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float TOLERANCE = 3f;

	private const float DEBUG_ARROW_LENGTH = 200f;

	private const float DEBUG_ARROW_SIZE = 60f;

	private const float DEBUG_DRAW_DURATION = 0f;

	private const float DEBUG_DRAW_THICKNESS = 2f;

	private static readonly FLinearColor CurrentRotationColor = new FLinearColor(1f, 0f, 0f, 1f);

	private static readonly FLinearColor TargetRotationColor = new FLinearColor(0f, 1f, 0f, 1f);

	private float TsTurnSpeed = 180f;

	private EMovementMode TsMovementMode = (EMovementMode)1;

	private CharacterActorComponent? Character;

	private readonly Vector TmpTargetDirection = Vector.Create();

	private readonly Vector TmpArrowEnd = Vector.Create();

	private EMovementMode OriginalMovementMode;

	private bool IsInitTsVariables;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToNpcVehicle.TsTaskTurnToNpcVehicle_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_MovementMode;

	private static int __PropertyOffset_EnableDebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float TurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MovementMode
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementMode);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnableDebugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableDebugDraw) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTurnSpeed = TurnSpeed;
			TsMovementMode = (EMovementMode)MovementMode;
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
		if (((object)this).GetType() == typeof(TsTaskTurnToNpcVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Entity entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)104, "执行转向骑乘载具时实体不存在:", new ReadOnlySpan<(string, object)>(("PbDataId", (object)component.GetPbDataId())));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Character = entity.GetComponent<CharacterActorComponent>();
		UCharacterMovementComponent val2 = entity.GetComponent<BaseMoveComponent>()?.CharacterMovement;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)104, "[TsTaskTurnToNpcVehicle]无效的CharacterMovement", new ReadOnlySpan<(string, object)>(("PbDataId", (object)component.GetPbDataId())));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		OriginalMovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val2.MovementMode);
		val2.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(TsMovementMode);
		int id = ((ObjectBase)entity).Id;
		int? ridingVehicle = NpcVehicleRiderController.Instance.GetRidingVehicle(id);
		if (!ridingVehicle.HasValue)
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)104, "[TsTaskTurnToNpcVehicle]NPC没有骑乘载具", new ReadOnlySpan<(string, object)>(("NpcEntityId", (object)id)));
			val2.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(OriginalMovementMode);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		MathUtils.Instance.CommonTempVector.Reset();
		if (!NpcVehicleRiderController.Instance.GetNpcRideFacingDirection(id, ridingVehicle.Value, MathUtils.Instance.CommonTempVector))
		{
			val2.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(OriginalMovementMode);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
		else
		{
			AiControllerLibrary.TurnToDirect(Character, MathUtils.Instance.CommonTempVector, TsTurnSpeed);
			TmpTargetDirection.DeepCopy(MathUtils.Instance.CommonTempVector);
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
		if (((object)this).GetType() == typeof(TsTaskTurnToNpcVehicle) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (EnableDebugDraw)
		{
			DrawDebugRotation();
		}
		if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(Character) < 3f)
		{
			((EntityComponent)Character).Entity.GetComponent<BaseMoveComponent>().CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(OriginalMovementMode);
			Finish(bSuccess: true);
		}
	}

	private void DrawDebugRotation()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent character = Character;
		if (character != null && ((EntityComponent)character).Valid)
		{
			Vector actorLocationProxy = character.ActorLocationProxy;
			TmpArrowEnd.DeepCopy(character.ActorForwardProxy);
			TmpArrowEnd.MultiplyEqual(200.0);
			TmpArrowEnd.AdditionEqual(actorLocationProxy);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, actorLocationProxy.ToUeVector(false), TmpArrowEnd.ToUeVector(false), 60f, CurrentRotationColor, 0f, 2f);
			TmpArrowEnd.DeepCopy(TmpTargetDirection);
			TmpArrowEnd.MultiplyEqual(200.0);
			TmpArrowEnd.AdditionEqual(actorLocationProxy);
			UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)this, actorLocationProxy.ToUeVector(false), TmpArrowEnd.ToUeVector(false), 60f, TargetRotationColor, 0f, 2f);
		}
	}

	protected override void OnClear()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		OriginalMovementMode = (EMovementMode)0;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToNpcVehicle.TsTaskTurnToNpcVehicle_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTurnToNpcVehicle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTurnToNpcVehicle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTurnToNpcVehicle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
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

	static TsTaskTurnToNpcVehicle()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
	}
}
