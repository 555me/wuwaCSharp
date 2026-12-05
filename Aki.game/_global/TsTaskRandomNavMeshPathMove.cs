using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Utils;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomNavMeshPathMove.TsTaskRandomNavMeshPathMove_C")]
public class TsTaskRandomNavMeshPathMove : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private const double NAVIGATION_COMPLETE_DISTANCE = 10.0;

	private Nullable SelectedTargetLocation;

	private bool FoundPath;

	private List<Vector>? NavigationPath;

	private int CurrentNavigationIndex;

	private bool IsInitTsVariables;

	private int TsMoveState;

	private string TsBlackboardLocation = "";

	private int TsSampling;

	private int TsRandomRange;

	private float TsEndDistance;

	private float TsTurnSpeed;

	private bool TsOpenDebugNode;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomNavMeshPathMove.TsTaskRandomNavMeshPathMove_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_BlackboardLocation;

	private static int __PropertyOffset_Sampling;

	private static int __PropertyOffset_RandomRange;

	private static int __PropertyOffset_EndDistance;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_OpenDebugNode;

	private static int __PropertyOffset_IsEditor;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int MoveState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string BlackboardLocation
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardLocation));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlackboardLocation), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int Sampling
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sampling);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Sampling) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int RandomRange
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomRange);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomRange) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float EndDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EndDistance) = value;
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
	public unsafe bool OpenDebugNode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenDebugNode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenDebugNode) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	private unsafe bool IsEditor
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditor);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditor) = value;
		}
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMoveState = MoveState;
			TsBlackboardLocation = BlackboardLocation;
			TsSampling = Sampling;
			TsRandomRange = RandomRange;
			TsEndDistance = EndDistance;
			TsTurnSpeed = TurnSpeed;
			TsOpenDebugNode = OpenDebugNode;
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
		if (((object)this).GetType() == typeof(TsTaskRandomNavMeshPathMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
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
		Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)((EntityComponent)aiController.CharAiDesignComp).Entity).Id, TsBlackboardLocation);
		if (vectorValueByEntity == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BehaviorTree", ((UBTNode)this).TreeAsset);
			buffer[1] = ("BlackboardLocation", TsBlackboardLocation);
			instance2.Error((ELogModule)27, (ELogAuthor)6, "TsTaskMoveToLocation没有获取到目标坐标", (ReadOnlySpan<(string, object)>)buffer);
			FoundPath = false;
			return;
		}
		SelectedTargetLocation = WorldGlobal.ToUeVector((IVector?)(object)vectorValueByEntity);
		FindRandomPath(ownerController, charActorComp.ActorLocation, SelectedTargetLocation.Value);
		FoundPath = NavigationPath.Count > 0;
		CurrentNavigationIndex = 1;
		CharacterAiComponent? charAiDesignComp = aiController.CharAiDesignComp;
		CharacterUnifiedStateComponent characterUnifiedStateComponent = ((charAiDesignComp != null) ? ((EntityComponent)charAiDesignComp).Entity.GetComponent<CharacterUnifiedStateComponent>() : null);
		if (characterUnifiedStateComponent != null && ((EntityComponent)characterUnifiedStateComponent).Valid)
		{
			switch (TsMoveState)
			{
			case 1:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Walk);
				break;
			case 2:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Run);
				break;
			case 3:
				characterUnifiedStateComponent.SetMoveState(ECharMoveState.Sprint);
				break;
			}
		}
		IsEditor = GlobalData.IsPlayInEditor;
	}

	private void FindRandomPath(AAIController controller, FVectorDouble startPoint, FVectorDouble endPoint)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		if (NavigationPath == null)
		{
			NavigationPath = new List<Vector>();
		}
		Vector val = Vector.Create((IVector)(object)startPoint);
		Vector val2 = Vector.Create((IVector)(object)endPoint);
		Vector val3 = Vector.Create((IVector)(object)endPoint);
		val3.Subtraction(val, val3);
		double num = Vector.Dist(val, val2);
		if (num < (double)TsRandomRange || TsSampling < 1)
		{
			FoundPath = AiControllerLibrary.NavigationFindPath((UObject)(object)controller, startPoint, endPoint, NavigationPath);
			return;
		}
		FVectorDouble val4 = startPoint;
		double num2 = num / (double)(TsSampling + 1);
		for (int i = 0; i < TsSampling; i++)
		{
			Vector val5 = Vector.Create();
			val3.Multiply((double)(i + 1) * num2, val5);
			val5.Addition(Vector.Create((IVector)(object)startPoint), val5);
			val5 = CalculateRandomPosition(val5);
			List<Vector> list = new List<Vector>();
			if (AiControllerLibrary.NavigationFindPath((UObject)(object)controller, val4, val5.ToUeVector(false), list))
			{
				NavigationPath.AddRange(list);
			}
			val4 = val5.ToUeVector(false);
		}
		List<Vector> list2 = new List<Vector>();
		if (AiControllerLibrary.NavigationFindPath((UObject)(object)controller, val4, endPoint, list2))
		{
			NavigationPath.AddRange(list2);
		}
	}

	private Vector CalculateRandomPosition(Vector point)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(0f, 360f);
		Vector val = Vector.Create((IVector)(object)Vector.ForwardVector);
		val.RotateAngleAxis((double)randomFloatNumber, Vector.UpVectorProxy, val);
		float randomFloatNumber2 = MathUtils.Instance.GetRandomFloatNumber(0f, (float)TsRandomRange);
		Vector val2 = val;
		val2.Multiply((double)randomFloatNumber2, val2).Addition(point, val2);
		return val2;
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
		if (((object)this).GetType() == typeof(TsTaskRandomNavMeshPathMove) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (!FoundPath || !(ownerController is TsAiController tsAiController))
		{
			Finish(bSuccess: false);
			return;
		}
		CharacterActorComponent charActorComp = tsAiController.AiController.CharActorComp;
		Vector val = NavigationPath[CurrentNavigationIndex];
		if (TsOpenDebugNode && IsEditor)
		{
			int num = 10;
			int num2 = 30;
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)this, val.ToUeVector(false), (float)num2, num, (Nullable)ColorUtils.LinearRed, 0f, 0f);
		}
		Vector val2 = Vector.Create((IVector)(object)val);
		val2.Subtraction(charActorComp.ActorLocationProxy, val2);
		val2.Z = 0.0;
		double num3 = val2.Size();
		if (CurrentNavigationIndex == NavigationPath.Count - 1 && num3 < (double)TsEndDistance)
		{
			Finish(bSuccess: true);
			return;
		}
		if (num3 < 10.0)
		{
			CurrentNavigationIndex++;
		}
		val2.DivisionEqual(num3);
		charActorComp.SetInputDirect(OneOf<Vector, FVectorDouble, FVector>.op_Implicit(val2), clearGravityDirect: true);
		AiControllerLibrary.TurnToDirect(charActorComp, val2, TsTurnSpeed);
	}

	protected override void OnClear()
	{
		if (((UBTTask_BlueprintBase)this).AIOwner is TsAiController tsAiController)
		{
			AiControllerLibrary.ClearInput(tsAiController);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskRandomNavMeshPathMove.TsTaskRandomNavMeshPathMove_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskRandomNavMeshPathMove()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskRandomNavMeshPathMove(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskRandomNavMeshPathMove(nint NativeObjectPtr)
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
