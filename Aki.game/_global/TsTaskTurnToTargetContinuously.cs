using System;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToTargetContinuously.TsTaskTurnToTargetContinuously_C")]
public class TsTaskTurnToTargetContinuously : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const float TOLERANCE_ANGLE = 5f;

	private const string CURRENT_PLAYER = "_currentPlayer";

	private bool IsInitTsVariables;

	private string TsBlackboardKeyActor = "";

	private float TsTurnSpeed;

	private bool TsEndAfterTurnToTarget;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToTargetContinuously.TsTaskTurnToTargetContinuously_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_BlackboardKeyActor;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_EndAfterTurnToTarget;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardKeyActor
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyActor));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardKeyActor), value);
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
	public unsafe bool EndAfterTurnToTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndAfterTurnToTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndAfterTurnToTarget) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsBlackboardKeyActor = BlackboardKeyActor;
			TsTurnSpeed = TurnSpeed;
			TsEndAfterTurnToTarget = EndAfterTurnToTarget;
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
		if (((object)this).GetType() == typeof(TsTaskTurnToTargetContinuously) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		EntityHandle? currentTarget = aiController.AiHateList.GetCurrentTarget();
		object obj;
		if (currentTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (TsBlackboardKeyActor == "_currentPlayer")
		{
			TsBaseCharacter? baseCharacter = Global.BaseCharacter;
			object obj2;
			if (baseCharacter == null)
			{
				obj2 = null;
			}
			else
			{
				CharacterActorComponent? characterActorComponent = baseCharacter.CharacterActorComponent;
				if (characterActorComponent == null)
				{
					obj2 = null;
				}
				else
				{
					Entity entity2 = ((EntityComponent)characterActorComponent).Entity;
					obj2 = ((entity2 != null) ? entity2.GetComponent<BaseActorComponent>() : null);
				}
			}
			baseActorComponent = (BaseActorComponent)obj2;
		}
		else if (TsBlackboardKeyActor != "")
		{
			int? entityIdByEntity = BlackboardController.Instance.GetEntityIdByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardKeyActor);
			if (entityIdByEntity.HasValue)
			{
				baseActorComponent = EntitySystem.Instance.GetComponent<BaseActorComponent>(entityIdByEntity.Value);
			}
		}
		if (baseActorComponent == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		AiControllerLibrary.TurnToTarget(charActorComp, baseActorComponent.ActorLocationProxy, TsTurnSpeed);
		if (TsEndAfterTurnToTarget && GravityUtils.Instance.GetAngleOffsetFromCurrentToInputAbs(charActorComp) < 5f)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToTargetContinuously.TsTaskTurnToTargetContinuously_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTurnToTargetContinuously()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTurnToTargetContinuously(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTurnToTargetContinuously(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveTickAI_Implementation(__ReceiveTickAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveTickAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveTickAI_FunctionParams)__Params).ControlledPawn);
		ReceiveTickAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, ((__ReceiveTickAI_FunctionParams)__Params).DeltaSeconds);
	}
}
