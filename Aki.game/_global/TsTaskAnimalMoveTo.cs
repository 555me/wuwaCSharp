using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalMoveTo.TsTaskAnimalMoveTo_C")]
public class TsTaskAnimalMoveTo : TsTaskAbortImmediatelyBase, IStaticVariableResetter, IUnrealUObject, IUnrealObject
{
	private const int DEFAULT_DISTANCE_ERROR_THRESHOLD = 100;

	private bool IsInitTsVariables;

	private double TsLimitTime;

	private float TsTurnSpeed;

	private ECharMoveState TsMoveState = ECharMoveState.Walk;

	private bool TsNavigationOn;

	private string TsTargetLocation = "";

	private bool TsRootMotion;

	private float TsDistanceErrorThreshold;

	private AnimalMoveToController? AnimalMoveToController;

	private FVectorDouble TargetCache;

	private double EndTime;

	private static bool StaticVariablesInited;

	private static HashSet<ECharMoveState>? AnimalValidMoveState;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalMoveTo.TsTaskAnimalMoveTo_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_MoveState;

	private static int __PropertyOffset_NavigationOn;

	private static int __PropertyOffset_TargetLocation;

	private static int __PropertyOffset_TurnSpeed;

	private static int __PropertyOffset_LimitTime;

	private static int __PropertyOffset_RootMotion;

	private static int __PropertyOffset_DistanceErrorThreshold;

	private static int __PropertyOffset_IsFly;

	private static int __PropertyOffset_EnablePitchRotation;

	private static int __PropertyOffset_CheckWater;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe ECharState MoveState
	{
		get
		{
			return *(ECharState*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState);
		}
		set
		{
			*(ECharState*)(((UnrealObject)this).NativePtr + __PropertyOffset_MoveState) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool NavigationOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NavigationOn) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe string TargetLocation
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLocation));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetLocation), value);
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
	public unsafe int LimitTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LimitTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_LimitTime) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool RootMotion
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RootMotion);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_RootMotion) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe int DistanceErrorThreshold
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceErrorThreshold);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DistanceErrorThreshold) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsFly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFly) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool EnablePitchRotation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePitchRotation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnablePitchRotation) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool CheckWater
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckWater);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CheckWater) = value;
		}
	}

	static TsTaskAnimalMoveTo()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		AnimalValidMoveState = new HashSet<ECharMoveState>();
		AnimalValidMoveState.Add(ECharMoveState.Walk);
		AnimalValidMoveState.Add(ECharMoveState.Run);
		AnimalValidMoveState.Add(ECharMoveState.NormalSwim);
		AnimalValidMoveState.Add(ECharMoveState.Flying);
		StaticVariablesInited = true;
	}

	public static void ResetStaticDefaultValue()
	{
		StaticVariablesInited = false;
		AnimalValidMoveState = null;
	}

	private static void InitStaticVariables()
	{
		AnimalValidMoveState = new HashSet<ECharMoveState>();
		AnimalValidMoveState.Add(ECharMoveState.Walk);
		AnimalValidMoveState.Add(ECharMoveState.Run);
		AnimalValidMoveState.Add(ECharMoveState.NormalSwim);
		AnimalValidMoveState.Add(ECharMoveState.Flying);
		StaticVariablesInited = true;
	}

	private void InitTsVariables(Entity entity)
	{
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			TsMoveState = (ECharMoveState)MoveState;
			TsNavigationOn = NavigationOn;
			TsTargetLocation = TargetLocation;
			TsLimitTime = LimitTime * TimeUtil.Instance.InverseMillisecond;
			TsTurnSpeed = TurnSpeed;
			TsRootMotion = RootMotion;
			TsDistanceErrorThreshold = ((TsMoveState == ECharMoveState.NormalSwim || IsFly) ? ((float)((DistanceErrorThreshold > 0) ? DistanceErrorThreshold : 100)) : ((float)Math.Max(100, DistanceErrorThreshold)));
			IsInitTsVariables = true;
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
		if (((object)this).GetType() == typeof(TsTaskAnimalMoveTo) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		if (!StaticVariablesInited)
		{
			InitStaticVariables();
		}
		AiController aiController = (ownerController as TsAiController)?.AiController;
		UClassStackOnlyPtr val;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)30, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		if (aiController.CharActorComp == null)
		{
			Log instance2 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference2 = ("Type", val.GetName());
			instance2.Error((ELogModule)27, (ELogAuthor)30, "错误的Controller类型: 无CharActorComp", new ReadOnlySpan<(string, object)>(in reference2));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		CharacterActorComponent? charActorComp = aiController.CharActorComp;
		Entity val2 = ((charActorComp != null) ? ((EntityComponent)charActorComp).Entity : null);
		if (val2 == null || !((ObjectBase)val2).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables(val2);
		if (!IsFly && !AnimalValidMoveState.Contains(TsMoveState))
		{
			Log instance3 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference3 = ("Type", val.GetName());
			instance3.Error((ELogModule)27, (ELogAuthor)30, "错误的移动状态", new ReadOnlySpan<(string, object)>(in reference3));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		Vector vectorValueByEntity = BlackboardController.Instance.GetVectorValueByEntity(((ObjectBase)val2).Id, TsTargetLocation);
		if (vectorValueByEntity == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		TargetCache = new FVectorDouble((double)vectorValueByEntity.X, (double)vectorValueByEntity.Y, (double)vectorValueByEntity.Z);
		if (CheckWater && !AiWaterHelper.IsInWater(in TargetCache))
		{
			Log instance4 = Log.Instance;
			val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference4 = ("Type", val.GetName());
			instance4.Warn((ELogModule)27, (ELogAuthor)30, "目标不在水里", new ReadOnlySpan<(string, object)>(in reference4));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		ECharMoveState moveState = (AnimalValidMoveState.Contains(TsMoveState) ? TsMoveState : ECharMoveState.Flying);
		AnimalMoveToController = new AnimalMoveToController(val2);
		AnimalMoveToController.Init(moveState, TsRootMotion, IsFly, EnablePitchRotation);
		AnimalMoveToController.Start(TargetCache, TsNavigationOn, TsTurnSpeed, TsDistanceErrorThreshold);
		EndTime = double.MaxValue;
		if (TsLimitTime > 0.0)
		{
			EndTime = Time.Instance.WorldTime + TsLimitTime;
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
		if (((object)this).GetType() == typeof(TsTaskAnimalMoveTo) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTickAI"), StaticClass(), ref num, ref num2))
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (CheckWater)
		{
			CharacterActorComponent characterActorComponent = (ownerController as TsAiController)?.AiController?.CharActorComp;
			if (characterActorComponent == null || !AiWaterHelper.IsInWater(characterActorComponent.ActorLocation))
			{
				Log instance = Log.Instance;
				UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
				(string, object) reference = ("Type", val.GetName());
				instance.Warn((ELogModule)27, (ELogAuthor)30, "自身坐标不在水里", new ReadOnlySpan<(string, object)>(in reference));
				Finish(bSuccess: false);
				return;
			}
		}
		if (TsLimitTime > 0.0 && EndTime < Time.Instance.WorldTime)
		{
			AnimalMoveToController.Stop();
			Finish(bSuccess: true);
			return;
		}
		switch (AnimalMoveToController.Update(deltaSeconds))
		{
		case EAnimalMoveToState.Success:
			Finish(bSuccess: true);
			break;
		case EAnimalMoveToState.Failure:
			Finish(bSuccess: false);
			break;
		}
	}

	protected override void OnClear()
	{
		AnimalMoveToController?.Finish();
		AnimalMoveToController = null;
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/Animal/TsTaskAnimalMoveTo.TsTaskAnimalMoveTo_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskAnimalMoveTo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskAnimalMoveTo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskAnimalMoveTo(nint NativeObjectPtr)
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
