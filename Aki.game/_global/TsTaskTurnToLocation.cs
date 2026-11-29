using System;
using Aki.Protocol;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToLocation.TsTaskTurnToLocation_C")]
public class TsTaskTurnToLocation : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const string CURRENT_PLAYER = "_currentPlayer";

	private bool IsInitTsVariables;

	private string TsLocationKey = "";

	private string TsDirectionKey = "";

	private float TsTurnSpeed;

	public bool TsContinuously;

	public Vector? TmpVector;

	public Vector? TmpVector2;

	public Vector? TmpVector3;

	public Rotator? TmpRotator;

	public Rotator? TmpRotator2;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToLocation.TsTaskTurnToLocation_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_LocationKey;

	private static int __PropertyOffset_DirectionKey;

	private static int __PropertyOffset_Continuously;

	private static int __PropertyOffset_TurnSpeed;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string LocationKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LocationKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string DirectionKey
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionKey));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionKey), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool Continuously
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Continuously);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Continuously) = value;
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

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsLocationKey = LocationKey;
			TsDirectionKey = DirectionKey;
			TsTurnSpeed = TurnSpeed;
			TsContinuously = Continuously;
			TmpVector = Vector.Create();
			TmpVector2 = Vector.Create();
			TmpVector3 = Vector.Create();
			TmpRotator = Rotator.Create();
			TmpRotator2 = Rotator.Create();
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
		if (((object)this).GetType() == typeof(TsTaskTurnToLocation) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		InitTsVariables();
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController?.CharActorComp == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)6, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (TsLocationKey != "")
		{
			if (TsLocationKey == "_currentPlayer")
			{
				Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
				if (val2 != null)
				{
					TmpVector3.DeepCopy(val2);
				}
			}
			else
			{
				Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsLocationKey);
				if (vectorValueByEntity != null)
				{
					TmpVector3.DeepCopy((IVector)(object)vectorValueByEntity);
				}
			}
			if (!TmpVector3.IsNearlyZero(9.999999747378752E-05))
			{
				TmpVector3.SubtractionEqual(charActorComp.ActorLocationProxy);
			}
		}
		if (TsDirectionKey != "")
		{
			Vector vectorValueByEntity2 = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsDirectionKey);
			if (vectorValueByEntity2 != null)
			{
				TmpVector3.DeepCopy((IVector)(object)vectorValueByEntity2);
			}
		}
		TmpVector2.DeepCopy(charActorComp.ActorGravityDirectProxy);
		TmpVector2.UnaryNegation(TmpVector2);
		Vector.VectorPlaneProject(TmpVector3, TmpVector2, TmpVector);
		if (TmpVector.IsNearlyZero(9.999999747378752E-05))
		{
			((UBTTask_BlueprintBase)this).FinishExecute(true);
			return;
		}
		TmpVector.Normalize(9.99999993922529E-09);
		MathUtils.Instance.LookRotationForwardFirst(TmpVector, TmpVector2, (object)TmpRotator);
		if (TsContinuously)
		{
			MathUtils.Instance.RotatorInterpConstantTo(charActorComp.ActorRotationProxy, TmpRotator, deltaSeconds, TsTurnSpeed, TmpRotator2);
			charActorComp.SetActorRotation(TmpRotator2.ToUeRotator(), "TsTaskTurnToLocation", sweep: false);
			if (charActorComp.ActorRotationProxy.Equals2((IRotator)(object)TmpRotator, 0.0001f))
			{
				((UBTTask_BlueprintBase)this).FinishExecute(true);
			}
		}
		else
		{
			charActorComp.SetActorRotation(TmpRotator.ToUeRotator(), "TsTaskTurnToLocation", sweep: false);
			((UBTTask_BlueprintBase)this).FinishExecute(true);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskTurnToLocation.TsTaskTurnToLocation_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskTurnToLocation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskTurnToLocation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskTurnToLocation(nint NativeObjectPtr)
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
