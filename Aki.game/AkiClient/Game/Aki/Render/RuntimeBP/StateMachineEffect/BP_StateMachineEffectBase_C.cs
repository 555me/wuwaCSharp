using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.StateMachineEffect;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/StateMachineEffect/BP_StateMachineEffectBase.BP_StateMachineEffectBase_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_StateMachineEffectBase_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEffectState> TargetState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4120)]
	protected ref struct __CreateTransitionState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEffectState> TargetState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 168)]
	protected ref struct __UpdateParameters_FunctionParams
	{
		[FieldOffset(0)]
		public FName Name;

		[FieldOffset(12)]
		public bool IsFloat;

		[FieldOffset(16)]
		public float FloatValue;

		[FieldOffset(20)]
		public bool IsLinearColor;

		[FieldOffset(24)]
		public FLinearColor LinearColorValue;

		[FieldOffset(40)]
		public int Index;
	}

	[StructLayout(LayoutKind.Explicit, Size = 912)]
	protected ref struct __Init_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEffectState> TargetState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/StateMachineEffect/BP_StateMachineEffectBase.BP_StateMachineEffectBase_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_IsEditorTick;

	internal static int __PropertyOffset_CurrentState;

	internal static int __PropertyOffset_IsInit;

	internal static int __PropertyOffset_TargetState;

	internal static int __PropertyOffset_IsInTransition;

	internal static int __PropertyOffset_TransitionTargetState;

	internal static int __PropertyOffset_TransitionCounter;

	internal static int __PropertyOffset_TransitionTime;

	internal static int __PropertyOffset_TransitionFloatStartMap;

	private TMap<FName, float>? _TransitionFloatStartMap;

	internal static int __PropertyOffset_TransitionFloatEndMap;

	private TMap<FName, float>? _TransitionFloatEndMap;

	internal static int __PropertyOffset_TransitionLinearColorStartMap;

	private TMap<FName, FLinearColor>? _TransitionLinearColorStartMap;

	internal static int __PropertyOffset_TransitionLinearColorEndMap;

	private TMap<FName, FLinearColor>? _TransitionLinearColorEndMap;

	internal static int __PropertyOffset_IsInState;

	internal static int __PropertyOffset_IsStatePreLoop;

	internal static int __PropertyOffset_StateCounter;

	internal static int __PropertyOffset_StaticMeshComponents;

	private TArray<UStaticMeshComponent>? _StaticMeshComponents;

	internal static int __PropertyOffset_StaticMeshDMIs;

	private TArray<UMaterialInstanceDynamic>? _StaticMeshDMIs;

	internal static int __PropertyOffset_IsFirstTickInfo;

	internal static int __PropertyOffset_CurrentFloatMap;

	private TMap<FName, float>? _CurrentFloatMap;

	internal static int __PropertyOffset_CurrentLinearColorMap;

	private TMap<FName, FLinearColor>? _CurrentLinearColorMap;

	internal static int __PropertyOffset_InitState;

	internal static int __PropertyOffset_NiagaraComponents;

	private TArray<UNiagaraComponent>? _NiagaraComponents;

	private static nint __SetState_NativeFunctionPtr;

	private static nint __DEBUG重初始化_NativeFunctionPtr;

	private static nint __DEBUG进入状态5_NativeFunctionPtr;

	private static nint __DEBUG进入状态4_NativeFunctionPtr;

	private static nint __DEBUG进入状态3_NativeFunctionPtr;

	private static nint __DEBUG进入状态2_NativeFunctionPtr;

	private static nint __DEBUG进入状态1_NativeFunctionPtr;

	private static nint __CreateTransitionState_NativeFunctionPtr;

	private static nint __UpdateParameters_NativeFunctionPtr;

	private static nint __UpdateLoopState_NativeFunctionPtr;

	private static nint __UpdatePreLoopState_NativeFunctionPtr;

	private static nint __Update_Transition_State_NativeFunctionPtr;

	private static nint __Reset_NativeFunctionPtr;

	private static nint __Tick_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __EditorInit_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool IsEditorTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditorTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEditorTick) = value;
		}
	}

	public unsafe TEnumAsByte<EEffectState> CurrentState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState), value);
		}
	}

	public unsafe bool IsInit
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInit);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInit) = value;
		}
	}

	public unsafe TEnumAsByte<EEffectState> TargetState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetState), value);
		}
	}

	public unsafe bool IsInTransition
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInTransition);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInTransition) = value;
		}
	}

	public unsafe TEnumAsByte<EEffectState> TransitionTargetState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTargetState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTargetState), value);
		}
	}

	public unsafe float TransitionCounter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionCounter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionCounter) = value;
		}
	}

	public unsafe float TransitionTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionTime) = value;
		}
	}

	public TMap<FName, float> TransitionFloatStartMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TransitionFloatStartMap ?? (_TransitionFloatStartMap = new TMap<FName, float>(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionFloatStartMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, float>(TransitionFloatStartMap, value);
		}
	}

	public TMap<FName, float> TransitionFloatEndMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TransitionFloatEndMap ?? (_TransitionFloatEndMap = new TMap<FName, float>(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionFloatEndMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, float>(TransitionFloatEndMap, value);
		}
	}

	public TMap<FName, FLinearColor> TransitionLinearColorStartMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TransitionLinearColorStartMap ?? (_TransitionLinearColorStartMap = new TMap<FName, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionLinearColorStartMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FLinearColor>(TransitionLinearColorStartMap, value);
		}
	}

	public TMap<FName, FLinearColor> TransitionLinearColorEndMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TransitionLinearColorEndMap ?? (_TransitionLinearColorEndMap = new TMap<FName, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_TransitionLinearColorEndMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FLinearColor>(TransitionLinearColorEndMap, value);
		}
	}

	public unsafe bool IsInState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInState) = value;
		}
	}

	public unsafe bool IsStatePreLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStatePreLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsStatePreLoop) = value;
		}
	}

	public unsafe float StateCounter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateCounter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateCounter) = value;
		}
	}

	public TArray<UStaticMeshComponent> StaticMeshComponents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StaticMeshComponents ?? (_StaticMeshComponents = new TArray<UStaticMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMeshComponents, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UStaticMeshComponent>(StaticMeshComponents, value);
		}
	}

	public TArray<UMaterialInstanceDynamic> StaticMeshDMIs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _StaticMeshDMIs ?? (_StaticMeshDMIs = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMeshDMIs, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(StaticMeshDMIs, value);
		}
	}

	public unsafe bool IsFirstTickInfo
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFirstTickInfo);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsFirstTickInfo) = value;
		}
	}

	public TMap<FName, float> CurrentFloatMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CurrentFloatMap ?? (_CurrentFloatMap = new TMap<FName, float>(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentFloatMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, float>(CurrentFloatMap, value);
		}
	}

	public TMap<FName, FLinearColor> CurrentLinearColorMap
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CurrentLinearColorMap ?? (_CurrentLinearColorMap = new TMap<FName, FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentLinearColorMap, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<FName, FLinearColor>(CurrentLinearColorMap, value);
		}
	}

	public unsafe TEnumAsByte<EEffectState> InitState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitState), value);
		}
	}

	public TArray<UNiagaraComponent> NiagaraComponents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NiagaraComponents ?? (_NiagaraComponents = new TArray<UNiagaraComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraComponents, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UNiagaraComponent>(NiagaraComponents, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/StateMachineEffect/BP_StateMachineEffectBase.BP_StateMachineEffectBase_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_StateMachineEffectBase_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_StateMachineEffectBase_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetState(EEffectState TargetState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__SetState_FunctionParams* ptr = (__SetState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->TargetState, TEnumAsByte<EEffectState>.op_Implicit(TargetState));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG重初始化()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG重初始化_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG进入状态5()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG进入状态5_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG进入状态4()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG进入状态4_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG进入状态3()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG进入状态3_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG进入状态2()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG进入状态2_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DEBUG进入状态1()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DEBUG进入状态1_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CreateTransitionState(EEffectState TargetState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		__CreateTransitionState_FunctionParams* ptr = (__CreateTransitionState_FunctionParams*)(((long)stackalloc byte[4135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CreateTransitionState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->TargetState, TEnumAsByte<EEffectState>.op_Implicit(TargetState));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CreateTransitionState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateParameters(FName Name, bool IsFloat, float FloatValue, bool IsLinearColor, FLinearColor LinearColorValue, int Index)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		__UpdateParameters_FunctionParams* ptr = (__UpdateParameters_FunctionParams*)(((long)stackalloc byte[183] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateParameters_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Name, Name);
		ptr->IsFloat = IsFloat;
		ptr->FloatValue = FloatValue;
		ptr->IsLinearColor = IsLinearColor;
		Unsafe.Write(&ptr->LinearColorValue, LinearColorValue);
		ptr->Index = Index;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateParameters_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLoopState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLoopState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePreLoopState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePreLoopState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Update_Transition_State()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Update_Transition_State_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Reset()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Reset_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Tick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Tick_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init(EEffectState TargetState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		__Init_FunctionParams* ptr = (__Init_FunctionParams*)(((long)stackalloc byte[927] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Init_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->TargetState, TEnumAsByte<EEffectState>.op_Implicit(TargetState));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void EditorInit()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorInit_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorInit_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	protected BP_StateMachineEffectBase_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
