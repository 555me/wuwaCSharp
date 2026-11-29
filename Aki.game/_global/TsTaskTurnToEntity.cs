using System;
using System.Runtime.CompilerServices;
using CSharpScript.Game;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToEntity.TsTaskTurnToEntity_C")]
public class TsTaskTurnToEntity : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float TOLERANCE = 3f;

	private int TsTurnMode;

	private int TsTargetEntityId;

	private string TsTargetBlackboardKey = "";

	private Vector? TsTargetPos;

	private float TsTurnSpeed = 180f;

	private bool TsUseLookAtForSmallAngle;

	private CharacterActorComponent? Character;

	private EMovementMode MovementMode;

	private bool IsInitTsVariables;

	private Nullable SightTarget;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToEntity.TsTaskTurnToEntity_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_TurnMode;

	private static int __PropertyOffset_TargetEntityId;

	private static int __PropertyOffset_TargetBlackboardKey;

	private static int __PropertyOffset_TargetPos;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_UseLookAtForSmallAngle;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int TurnMode
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnMode);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnMode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int TargetEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetEntityId) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetBlackboardKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetBlackboardKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector TargetPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetPos), value);
		}
	}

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
	public unsafe bool UseLookAtForSmallAngle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLookAtForSmallAngle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseLookAtForSmallAngle) = value;
		}
	}

	private void InitTsVariables()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsTurnMode = TurnMode;
			TsTargetEntityId = TargetEntityId;
			TsTargetBlackboardKey = TargetBlackboardKey;
			TsTargetPos = Vector.Create((double)TargetPos.X, (double)TargetPos.Y, (double)TargetPos.Z);
			TsTurnSpeed = TurnSpeed;
			TsUseLookAtForSmallAngle = UseLookAtForSmallAngle;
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
		if (((object)this).GetType() == typeof(TsTaskTurnToEntity) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Entity entity = ((EntityComponent)aiController.CharAiDesignComp).Entity;
		CreatureDataComponent component = entity.GetComponent<CreatureDataComponent>();
		if (entity == null || !((ObjectBase)entity).Valid)
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)30, "执行转向动作时实体不存在:", new ReadOnlySpan<(string, object)>(("PbDataId", (object)component.GetPbDataId())));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		Character = entity.GetComponent<CharacterActorComponent>();
		UCharacterMovementComponent val2 = entity.GetComponent<BaseMoveComponent>()?.CharacterMovement;
		if (val2 == null || !((UnrealObject)val2).IsValid())
		{
			Log.Instance.Error((ELogModule)98, (ELogAuthor)51, "[TsTaskTurnToEntity]无效的CharacterMovement", new ReadOnlySpan<(string, object)>(("PbDataId", (object)component.GetPbDataId())));
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		MathUtils.Instance.CommonTempVector.Reset();
		SightTarget = null;
		if (!GetTurnToPosition(MathUtils.Instance.CommonTempVector))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		CommonNpcPerformComponent component2 = entity.GetComponent<CommonNpcPerformComponent>();
		bool flag = TsUseLookAtForSmallAngle && component2 != null && NpcTurnToLookAtUtils.ShouldUseLookAtForSmallAngle(Character, MathUtils.Instance.CommonTempVector);
		if (!flag)
		{
			MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(val2.MovementMode);
			val2.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)1);
		}
		if (NpcTurnToLookAtUtils.TurnToTargetOrLookAtForSmallAngle(entity, Character, MathUtils.Instance.CommonTempVector, TsTurnSpeed, containZ: false, 0f, flag, SightTarget ?? OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(Vector.Create((IVector)(object)MathUtils.Instance.CommonTempVector))) == ETurnToTargetResult.LookAt)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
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
		if (((object)this).GetType() == typeof(TsTaskTurnToEntity) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(Character) < 3f)
		{
			((EntityComponent)Character).Entity.GetComponent<BaseMoveComponent>().CharacterMovement.MovementMode = TEnumAsByte<EMovementMode>.op_Implicit(MovementMode);
			Finish(bSuccess: true);
		}
	}

	protected override void OnClear()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Character = null;
		MovementMode = (EMovementMode)0;
		SightTarget = null;
	}

	private bool GetTurnToPosition(Vector outPosition)
	{
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(TsTargetBlackboardKey))
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)Character).Entity).Id, TsTargetBlackboardKey);
			if (!entityIdByEntity.HasValue)
			{
				return false;
			}
			BaseActorComponent component = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityIdByEntity.Value);
			if (component == null || !((EntityComponent)component).Valid)
			{
				return false;
			}
			outPosition.DeepCopy(component.ActorLocationProxy);
			SightTarget = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(component);
			return true;
		}
		switch (TsTurnMode)
		{
		case 2:
		{
			EntityHandle entityHandle = CreatureModel.Instance?.GetEntityByPbDataId(TsTargetEntityId);
			if (entityHandle == null || !entityHandle.Valid)
			{
				return false;
			}
			BaseActorComponent component2 = ((Entity)entityHandle.Entity).GetComponent<BaseActorComponent>();
			outPosition.DeepCopy(component2.ActorLocationProxy);
			SightTarget = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(component2);
			break;
		}
		case 4:
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			CharacterActorComponent characterActorComponent = baseCharacter?.CharacterActorComponent;
			if (baseCharacter == null || !((UnrealObject)baseCharacter).IsValid() || characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
			{
				return false;
			}
			outPosition.DeepCopy(characterActorComponent.ActorLocationProxy);
			SightTarget = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit((BaseActorComponent)characterActorComponent);
			break;
		}
		case 3:
			outPosition.DeepCopy(TsTargetPos);
			SightTarget = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(Vector.Create((IVector)(object)outPosition));
			break;
		default:
			return false;
		}
		return true;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/NPC/LevelAiTask/TsTaskTurnToEntity.TsTaskTurnToEntity_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTurnToEntity()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTurnToEntity(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTurnToEntity(nint NativeObjectPtr)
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
