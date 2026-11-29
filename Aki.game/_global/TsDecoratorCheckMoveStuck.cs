using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckMoveStuck.TsDecoratorCheckMoveStuck_C")]
public class TsDecoratorCheckMoveStuck : UBTDecorator_BlueprintBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private float TsMinMoveSpeedRate;

	private float TsStuckDuration;

	private double LastSampleTime;

	private readonly Vector LastSampleLocation = Vector.Create();

	private double LowSpeedDuration;

	private bool HasSample;

	private readonly HashSet<ECharMoveState> RealGroundStates = new HashSet<ECharMoveState>
	{
		ECharMoveState.Walk,
		ECharMoveState.WalkStop,
		ECharMoveState.Run,
		ECharMoveState.RunStop,
		ECharMoveState.Sprint,
		ECharMoveState.SprintStop,
		ECharMoveState.Dodge
	};

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckMoveStuck.TsDecoratorCheckMoveStuck_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MinMoveSpeedRate;

	private static int __PropertyOffset_StuckDuration;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinMoveSpeedRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinMoveSpeedRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinMoveSpeedRate) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float StuckDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StuckDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StuckDuration) = value;
		}
	}

	private void ResetSampleState()
	{
		HasSample = false;
		LastSampleTime = 0.0;
		LowSpeedDuration = 0.0;
	}

	private void InitTsVariables()
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsMinMoveSpeedRate = MinMoveSpeedRate;
			TsStuckDuration = StuckDuration;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override bool PerformConditionCheckAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckMoveStuck) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("PerformConditionCheckAI"), StaticClass(), ref num, ref num2))
		{
			return PerformConditionCheckAI_Implementation(ownerController, controlledPawn);
		}
		__PerformConditionCheckAI_FunctionParams* ptr = (__PerformConditionCheckAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__PerformConditionCheckAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__PerformConditionCheckAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		bool _Result = ((__PerformConditionCheckAI_FunctionParams)ptr).__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected virtual bool PerformConditionCheckAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		CharacterActorComponent characterActorComponent = ((ownerController as TsAiController)?.AiController)?.CharActorComp;
		if (characterActorComponent == null || !((EntityComponent)characterActorComponent).Valid)
		{
			return false;
		}
		InitTsVariables();
		if (TsStuckDuration <= 0f || TsMinMoveSpeedRate <= 0f)
		{
			return true;
		}
		double worldTime = Time.Instance.WorldTime;
		if (!HasSample)
		{
			LastSampleTime = worldTime;
			LastSampleLocation.DeepCopy(characterActorComponent.ActorLocationProxy);
			HasSample = true;
			return true;
		}
		double num = worldTime - LastSampleTime;
		if (num <= 0.0)
		{
			return true;
		}
		Vector safeActorVelocityProxy = characterActorComponent.SafeActorVelocityProxy;
		if (safeActorVelocityProxy == null)
		{
			return false;
		}
		ECharMoveState? eCharMoveState = ((EntityComponent)characterActorComponent).Entity.GetComponent<BaseUnifiedStateComponent>()?.MoveState;
		bool num2 = eCharMoveState.HasValue && RealGroundStates.Contains(eCharMoveState.Value);
		double num3 = num * 0.0010000000474974513;
		double num4 = (num2 ? GravityUtils.Instance.GetPlanarSizeSquared2dForActor(characterActorComponent, safeActorVelocityProxy) : safeActorVelocityProxy.SizeSquared());
		double num5 = (num2 ? GravityUtils.Instance.GetDistSquared2dForActor(characterActorComponent, characterActorComponent.ActorLocationProxy, LastSampleLocation) : Vector.DistSquared(characterActorComponent.ActorLocationProxy, LastSampleLocation)) / (num3 * num3);
		LastSampleLocation.DeepCopy(characterActorComponent.ActorLocationProxy);
		LastSampleTime = worldTime;
		double num6 = num4 * (double)TsMinMoveSpeedRate * (double)TsMinMoveSpeedRate;
		if (num5 < num6)
		{
			LowSpeedDuration += num;
			if (LowSpeedDuration >= (double)TsStuckDuration)
			{
				return false;
			}
		}
		else
		{
			LowSpeedDuration = 0.0;
		}
		return true;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveExecutionFinishAI(AAIController? ownerController, APawn? controlledPawn, EBTNodeResult nodeResult)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckMoveStuck) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecutionFinishAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveExecutionFinishAI_Implementation(ownerController, controlledPawn, nodeResult);
			return;
		}
		__ReceiveExecutionFinishAI_FunctionParams* ptr = (__ReceiveExecutionFinishAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveExecutionFinishAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveExecutionFinishAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		((__ReceiveExecutionFinishAI_FunctionParams)ptr).NodeResult = (TEnumAsByte<EBTNodeResult>)(byte)nodeResult;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveExecutionFinishAI_Implementation(AAIController? ownerController, APawn? controlledPawn, EBTNodeResult nodeResult)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Controller", ((ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null) ?? "Unknown");
		buffer[1] = ("Result", nodeResult);
		instance.Info((ELogModule)27, (ELogAuthor)116, "[CheckMoveStuck] ReceiveExecutionFinishAI", (ReadOnlySpan<(string, object)>)buffer);
		ResetSampleState();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveObserverDeactivatedAI(AAIController? ownerController, APawn? controlledPawn)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsDecoratorCheckMoveStuck) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveObserverDeactivatedAI"), StaticClass(), ref num, ref num2))
		{
			ReceiveObserverDeactivatedAI_Implementation(ownerController, controlledPawn);
			return;
		}
		__ReceiveObserverDeactivatedAI_FunctionParams* ptr = (__ReceiveObserverDeactivatedAI_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveObserverDeactivatedAI_FunctionParams)ptr).OwnerController = ((ownerController != null) ? ((UnrealObject)ownerController).NativePtr : 0);
		((__ReceiveObserverDeactivatedAI_FunctionParams)ptr).ControlledPawn = ((controlledPawn != null) ? ((UnrealObject)controlledPawn).NativePtr : 0);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveObserverDeactivatedAI_Implementation(AAIController? ownerController, APawn? controlledPawn)
	{
		Log instance = Log.Instance;
		(string, object) reference = ("Controller", ((ownerController != null) ? ((UnrealUObject)ownerController).GetName() : null) ?? "Unknown");
		instance.Info((ELogModule)27, (ELogAuthor)116, "[CheckMoveStuck] ReceiveObserverDeactivatedAI", new ReadOnlySpan<(string, object)>(in reference));
		ResetSampleState();
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Decorator/TsDecoratorCheckMoveStuck.TsDecoratorCheckMoveStuck_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsDecoratorCheckMoveStuck()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsDecoratorCheckMoveStuck(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsDecoratorCheckMoveStuck(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_PerformConditionCheckAI_Implementation(__PerformConditionCheckAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__PerformConditionCheckAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__PerformConditionCheckAI_FunctionParams)__Params).ControlledPawn);
		((__PerformConditionCheckAI_FunctionParams)__Params).__Result = PerformConditionCheckAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecutionFinishAI_Implementation(__ReceiveExecutionFinishAI_FunctionParams* __Params)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecutionFinishAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecutionFinishAI_FunctionParams)__Params).ControlledPawn);
		EBTNodeResult nodeResult = TEnumAsByte<EBTNodeResult>.op_Implicit(((__ReceiveExecutionFinishAI_FunctionParams)__Params).NodeResult);
		ReceiveExecutionFinishAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2, nodeResult);
	}

	protected unsafe virtual void __CPPCALL_ReceiveObserverDeactivatedAI_Implementation(__ReceiveObserverDeactivatedAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveObserverDeactivatedAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveObserverDeactivatedAI_FunctionParams)__Params).ControlledPawn);
		ReceiveObserverDeactivatedAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
