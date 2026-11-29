using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSwitchGazeAwareness.TsTaskSwitchGazeAwareness_C")]
public class TsTaskSwitchGazeAwareness : TsTaskAbortImmediatelyBase, IUnrealUObject, IUnrealObject
{
	private bool IsInitTsVariables;

	private bool TsIsEnable = true;

	private float TsAwarenessAngle;

	private float TsAwarenessDistance;

	private float TsAwarenessHeight;

	private float TsPlayerGazeAngle;

	private bool TsEnableDebugDraw;

	public new const string __ObjectPath = "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSwitchGazeAwareness.TsTaskSwitchGazeAwareness_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_IsEnable;

	private static int __PropertyOffset_AwarenessAngle;

	private static int __PropertyOffset_AwarenessDistance;

	private static int __PropertyOffset_AwarenessHeight;

	private static int __PropertyOffset_PlayerGazeAngle;

	private static int __PropertyOffset_EnableDebugDraw;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe bool IsEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnable) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AwarenessAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessAngle) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AwarenessDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float AwarenessHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AwarenessHeight) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float PlayerGazeAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerGazeAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerGazeAngle) = value;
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
		if (!IsInitTsVariables || GlobalData.IsPlayInEditor)
		{
			IsInitTsVariables = true;
			TsIsEnable = IsEnable;
			TsAwarenessAngle = AwarenessAngle;
			TsAwarenessDistance = AwarenessDistance;
			TsPlayerGazeAngle = PlayerGazeAngle;
			TsAwarenessHeight = AwarenessHeight;
			TsEnableDebugDraw = EnableDebugDraw;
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
		if (((object)this).GetType() == typeof(TsTaskSwitchGazeAwareness) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveExecuteAI"), StaticClass(), ref num, ref num2))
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		AiController aiController = (ownerController as TsAiController)?.AiController;
		if (aiController == null)
		{
			Log instance = Log.Instance;
			UClassStackOnlyPtr val = ((UnrealUObject)ownerController).GetClass();
			(string, object) reference = ("Type", val.GetName());
			instance.Error((ELogModule)27, (ELogAuthor)104, "错误的Controller类型", new ReadOnlySpan<(string, object)>(in reference));
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		InitTsVariables();
		CharacterActorComponent charActorComp = aiController.CharActorComp;
		if (charActorComp == null || !((EntityComponent)charActorComp).Valid)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		IdlePerformModel instance2 = IdlePerformModel.Instance;
		if (instance2 == null)
		{
			((UBTTask_BlueprintBase)this).FinishExecute(false);
			return;
		}
		int id = ((ObjectBase)((EntityComponent)charActorComp).Entity).Id;
		if (TsIsEnable)
		{
			instance2.StartGazeAwarenessCheckByEntityId(id, TsAwarenessAngle, TsAwarenessDistance, TsAwarenessHeight, TsPlayerGazeAngle, TsEnableDebugDraw);
		}
		else
		{
			instance2.StopGazeAwarenessCheckByEntityId(id);
		}
		((UBTTask_BlueprintBase)this).FinishExecute(true);
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/AI/BehaviorTree/Task/TsTaskSwitchGazeAwareness.TsTaskSwitchGazeAwareness_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsTaskSwitchGazeAwareness()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsTaskSwitchGazeAwareness(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsTaskSwitchGazeAwareness(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected unsafe virtual void __CPPCALL_ReceiveExecuteAI_Implementation(__ReceiveExecuteAI_FunctionParams* __Params)
	{
		AAIController orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(((__ReceiveExecuteAI_FunctionParams)__Params).OwnerController);
		APawn orCreateUObjectByNativePointer2 = BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(((__ReceiveExecuteAI_FunctionParams)__Params).ControlledPawn);
		ReceiveExecuteAI_Implementation(orCreateUObjectByNativePointer, orCreateUObjectByNativePointer2);
	}
}
