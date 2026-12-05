using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectSystem.BP_ScreenEffectSystem_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ScreenEffectSystem_C : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SetNiagaraFrameDeltaTime_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetEffectExtraState_FunctionParams
	{
		[FieldOffset(0)]
		public nint EffectScreenPlayData;

		[FieldOffset(8)]
		public int ExtraState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __TweenEffectParameter_FunctionParams
	{
		[FieldOffset(0)]
		public nint EffectScreenPlayData;

		[FieldOffset(8)]
		public float targetProgress;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __UpdateSEEnvironmentFactor_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;

		[FieldOffset(8)]
		public float EnvironmentFactor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __DestroyScreenEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __SpawnPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;

		[FieldOffset(8)]
		public nint OutputPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScreenEffectCoverLoadingRoot_FunctionParams
	{
		[FieldOffset(0)]
		public nint ScreenEffectCoverLoadingRoot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScreenEffectGeneralRoot_FunctionParams
	{
		[FieldOffset(0)]
		public nint ScreenEffectGeneralRoot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScreenEffectPlotRoot_FunctionParams
	{
		[FieldOffset(0)]
		public nint ScreenEffectPlotRoot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetScreenEffectFightRoot_FunctionParams
	{
		[FieldOffset(0)]
		public nint ScreenEffectFightRoot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetVisibilityOfSystem_FunctionParams
	{
		[FieldOffset(0)]
		public bool Visibility;

		[FieldOffset(1)]
		public bool bOverrideFadeSpeed;

		[FieldOffset(4)]
		public float OverrideFadeSpeed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __EndScreenEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __PlayScreenEffectNoPaused_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __PlayScreenEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;
	}

	[StructLayout(LayoutKind.Explicit, Size = 160)]
	protected ref struct __AddEffect_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;

		[FieldOffset(8)]
		public bool TickWhenPaused;

		[FieldOffset(16)]
		public nint EffectPlayer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectSystem.BP_ScreenEffectSystem_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_DebugData;

	internal static int __PropertyOffset_Effects;

	private TMap<EffectScreenPlayData_C, BP_ScreenEffectPlayer_C>? _Effects;

	internal static int __PropertyOffset_OrderDatas;

	private TArray<EffectScreenPlayData_C>? _OrderDatas;

	internal static int __PropertyOffset_IndependentDatas;

	private TArray<EffectScreenPlayData_C>? _IndependentDatas;

	internal static int __PropertyOffset_bEvaluateOrderEffects;

	internal static int __PropertyOffset_EditorScreenRoot;

	internal static int __PropertyOffset_ScreenEffectFightRoot;

	internal static int __PropertyOffset_ScreenEffectPlotRoot;

	internal static int __PropertyOffset_EnvironmentFactorDebug;

	internal static int __PropertyOffset_ScreenEffectGeneralRoot;

	internal static int __PropertyOffset_DebugExtraState;

	internal static int __PropertyOffset_ScreenEffectCoverLoadingRoot;

	internal static int __PropertyOffset_NiagaraFrameDeltaTime;

	private static nint __SetNiagaraFrameDeltaTime_NativeFunctionPtr;

	private static nint __SetEffectExtraStateDebug_NativeFunctionPtr;

	private static nint __SetEffectExtraState_NativeFunctionPtr;

	private static nint __TweenEffectParameter_NativeFunctionPtr;

	private static nint __UpdateEnvironmentFactorDebug_NativeFunctionPtr;

	private static nint __UpdateSEEnvironmentFactor_NativeFunctionPtr;

	private static nint __DestroyScreenEffect_NativeFunctionPtr;

	private static nint __SpawnPlayer_NativeFunctionPtr;

	private static nint __GetScreenEffectCoverLoadingRoot_NativeFunctionPtr;

	private static nint __Init_SECoverLoadingRoot_NativeFunctionPtr;

	private static nint __GetScreenEffectGeneralRoot_NativeFunctionPtr;

	private static nint __Init_SEGeneralRoot_NativeFunctionPtr;

	private static nint __GetScreenEffectPlotRoot_NativeFunctionPtr;

	private static nint __Init_SEPlotRoot_NativeFunctionPtr;

	private static nint __GetScreenEffectFightRoot_NativeFunctionPtr;

	private static nint __Init_SEFight_Root_NativeFunctionPtr;

	private static nint __UpdateLGUIMaterialParams_NativeFunctionPtr;

	private static nint __ClearSystem_NativeFunctionPtr;

	private static nint __SetVisibilityOfSystem_NativeFunctionPtr;

	private static nint __EndEffectDebug_NativeFunctionPtr;

	private static nint __EndScreenEffect_NativeFunctionPtr;

	private static nint __EvaluateOrderEffects_NativeFunctionPtr;

	private static nint __PlayScreenEffectNoPaused_NativeFunctionPtr;

	private static nint __PlayEffectDebug_NativeFunctionPtr;

	private static nint __PlayScreenEffect_NativeFunctionPtr;

	private static nint __AddEffect_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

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

	public unsafe EffectScreenPlayData_C? DebugData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectScreenPlayData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugData), (IUnrealUObject)(object)value);
		}
	}

	public TMap<EffectScreenPlayData_C, BP_ScreenEffectPlayer_C> Effects
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Effects ?? (_Effects = new TMap<EffectScreenPlayData_C, BP_ScreenEffectPlayer_C>(((UnrealObject)this).NativePtr + __PropertyOffset_Effects, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<EffectScreenPlayData_C, BP_ScreenEffectPlayer_C>(Effects, value);
		}
	}

	public TArray<EffectScreenPlayData_C> OrderDatas
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OrderDatas ?? (_OrderDatas = new TArray<EffectScreenPlayData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_OrderDatas, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<EffectScreenPlayData_C>(OrderDatas, value);
		}
	}

	public TArray<EffectScreenPlayData_C> IndependentDatas
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IndependentDatas ?? (_IndependentDatas = new TArray<EffectScreenPlayData_C>(((UnrealObject)this).NativePtr + __PropertyOffset_IndependentDatas, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<EffectScreenPlayData_C>(IndependentDatas, value);
		}
	}

	public unsafe bool bEvaluateOrderEffects
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEvaluateOrderEffects);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEvaluateOrderEffects) = value;
		}
	}

	public unsafe AUIContainerActor? EditorScreenRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorScreenRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorScreenRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AUIContainerActor? ScreenEffectFightRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectFightRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectFightRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AUIContainerActor? ScreenEffectPlotRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectPlotRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectPlotRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float EnvironmentFactorDebug
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnvironmentFactorDebug);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnvironmentFactorDebug) = value;
		}
	}

	public unsafe AUIContainerActor? ScreenEffectGeneralRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectGeneralRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectGeneralRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int DebugExtraState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugExtraState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugExtraState) = value;
		}
	}

	public unsafe AUIContainerActor? ScreenEffectCoverLoadingRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectCoverLoadingRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectCoverLoadingRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float NiagaraFrameDeltaTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraFrameDeltaTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraFrameDeltaTime) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectSystem.BP_ScreenEffectSystem_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ScreenEffectSystem_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ScreenEffectSystem_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetNiagaraFrameDeltaTime(float DeltaTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetNiagaraFrameDeltaTime_FunctionParams* ptr = (__SetNiagaraFrameDeltaTime_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetNiagaraFrameDeltaTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetNiagaraFrameDeltaTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetEffectExtraStateDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetEffectExtraStateDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetEffectExtraState(EffectScreenPlayData_C? EffectScreenPlayData, int ExtraState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetEffectExtraState_FunctionParams* ptr = (__SetEffectExtraState_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetEffectExtraState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EffectScreenPlayData = ((EffectScreenPlayData != null) ? ((UnrealObject)EffectScreenPlayData).NativePtr : IntPtr.Zero);
		ptr->ExtraState = ExtraState;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetEffectExtraState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TweenEffectParameter(EffectScreenPlayData_C? EffectScreenPlayData, float targetProgress)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TweenEffectParameter_FunctionParams* ptr = (__TweenEffectParameter_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TweenEffectParameter_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EffectScreenPlayData = ((EffectScreenPlayData != null) ? ((UnrealObject)EffectScreenPlayData).NativePtr : IntPtr.Zero);
		ptr->targetProgress = targetProgress;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TweenEffectParameter_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateEnvironmentFactorDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateEnvironmentFactorDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateSEEnvironmentFactor(EffectScreenPlayData_C? Data, float EnvironmentFactor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateSEEnvironmentFactor_FunctionParams* ptr = (__UpdateSEEnvironmentFactor_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateSEEnvironmentFactor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->EnvironmentFactor = EnvironmentFactor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateSEEnvironmentFactor_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DestroyScreenEffect(EffectScreenPlayData_C? Data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__DestroyScreenEffect_FunctionParams* ptr = (__DestroyScreenEffect_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DestroyScreenEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DestroyScreenEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SpawnPlayer(EffectScreenPlayData_C? Data, ref BP_ScreenEffectPlayer_C? OutputPlayer)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SpawnPlayer_FunctionParams* ptr = (__SpawnPlayer_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SpawnPlayer_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		BP_ScreenEffectPlayer_C? obj = OutputPlayer;
		ptr->OutputPlayer = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SpawnPlayer_NativeFunctionPtr, (void*)ptr);
		OutputPlayer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ScreenEffectPlayer_C>(ptr->OutputPlayer);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetScreenEffectCoverLoadingRoot(ref AUIContainerActor? ScreenEffectCoverLoadingRoot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetScreenEffectCoverLoadingRoot_FunctionParams* ptr = (__GetScreenEffectCoverLoadingRoot_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetScreenEffectCoverLoadingRoot_NativeFunctionPtr), (void*)ptr, 1);
		AUIContainerActor? obj = ScreenEffectCoverLoadingRoot;
		ptr->ScreenEffectCoverLoadingRoot = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetScreenEffectCoverLoadingRoot_NativeFunctionPtr, (void*)ptr);
		ScreenEffectCoverLoadingRoot = BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIContainerActor>(ptr->ScreenEffectCoverLoadingRoot);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_SECoverLoadingRoot()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_SECoverLoadingRoot_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetScreenEffectGeneralRoot(ref AUIContainerActor? ScreenEffectGeneralRoot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetScreenEffectGeneralRoot_FunctionParams* ptr = (__GetScreenEffectGeneralRoot_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetScreenEffectGeneralRoot_NativeFunctionPtr), (void*)ptr, 1);
		AUIContainerActor? obj = ScreenEffectGeneralRoot;
		ptr->ScreenEffectGeneralRoot = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetScreenEffectGeneralRoot_NativeFunctionPtr, (void*)ptr);
		ScreenEffectGeneralRoot = BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIContainerActor>(ptr->ScreenEffectGeneralRoot);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_SEGeneralRoot()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_SEGeneralRoot_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetScreenEffectPlotRoot(ref AUIContainerActor? ScreenEffectPlotRoot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetScreenEffectPlotRoot_FunctionParams* ptr = (__GetScreenEffectPlotRoot_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetScreenEffectPlotRoot_NativeFunctionPtr), (void*)ptr, 1);
		AUIContainerActor? obj = ScreenEffectPlotRoot;
		ptr->ScreenEffectPlotRoot = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetScreenEffectPlotRoot_NativeFunctionPtr, (void*)ptr);
		ScreenEffectPlotRoot = BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIContainerActor>(ptr->ScreenEffectPlotRoot);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_SEPlotRoot()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_SEPlotRoot_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetScreenEffectFightRoot(ref AUIContainerActor? ScreenEffectFightRoot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetScreenEffectFightRoot_FunctionParams* ptr = (__GetScreenEffectFightRoot_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetScreenEffectFightRoot_NativeFunctionPtr), (void*)ptr, 1);
		AUIContainerActor? obj = ScreenEffectFightRoot;
		ptr->ScreenEffectFightRoot = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetScreenEffectFightRoot_NativeFunctionPtr, (void*)ptr);
		ScreenEffectFightRoot = BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIContainerActor>(ptr->ScreenEffectFightRoot);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_SEFight_Root()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_SEFight_Root_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLGUIMaterialParams()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLGUIMaterialParams_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearSystem()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearSystem_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetVisibilityOfSystem(bool Visibility, bool bOverrideFadeSpeed, float OverrideFadeSpeed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetVisibilityOfSystem_FunctionParams* ptr = (__SetVisibilityOfSystem_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetVisibilityOfSystem_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Visibility = Visibility;
		ptr->bOverrideFadeSpeed = bOverrideFadeSpeed;
		ptr->OverrideFadeSpeed = OverrideFadeSpeed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetVisibilityOfSystem_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndEffectDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndEffectDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndScreenEffect(EffectScreenPlayData_C? Data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EndScreenEffect_FunctionParams* ptr = (__EndScreenEffect_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EndScreenEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndScreenEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void EvaluateOrderEffects()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EvaluateOrderEffects_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayScreenEffectNoPaused(EffectScreenPlayData_C? Data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__PlayScreenEffectNoPaused_FunctionParams* ptr = (__PlayScreenEffectNoPaused_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayScreenEffectNoPaused_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayScreenEffectNoPaused_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayEffectDebug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayEffectDebug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayScreenEffect(EffectScreenPlayData_C? Data)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__PlayScreenEffect_FunctionParams* ptr = (__PlayScreenEffect_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayScreenEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayScreenEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void AddEffect(EffectScreenPlayData_C? Data, bool TickWhenPaused, ref BP_ScreenEffectPlayer_C? EffectPlayer)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__AddEffect_FunctionParams* ptr = (__AddEffect_FunctionParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->TickWhenPaused = TickWhenPaused;
		BP_ScreenEffectPlayer_C? obj = EffectPlayer;
		ptr->EffectPlayer = ((obj != null) ? ((UnrealObject)obj).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddEffect_NativeFunctionPtr, (void*)ptr);
		EffectPlayer = BuiltinUtils.GetOrCreateUObjectByNativePointer<BP_ScreenEffectPlayer_C>(ptr->EffectPlayer);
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

	protected BP_ScreenEffectSystem_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
