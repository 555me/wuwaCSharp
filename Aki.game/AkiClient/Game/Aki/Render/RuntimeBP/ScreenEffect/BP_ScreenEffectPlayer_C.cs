using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.ScreenEffect;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectPlayer.BP_ScreenEffectPlayer_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_ScreenEffectPlayer_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetNiagaraFrameDeltaTime_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __AlmostEqual_FunctionParams
	{
		[FieldOffset(0)]
		public float val1;

		[FieldOffset(4)]
		public float val2;

		[FieldOffset(8)]
		public bool isequal;
	}

	[StructLayout(LayoutKind.Explicit, Size = 240)]
	protected ref struct __SetExtraState_FunctionParams
	{
		[FieldOffset(0)]
		public int ExtraState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 896)]
	protected ref struct __Refresh_Addition_Parameter_FunctionParams
	{
		[FieldOffset(0)]
		public float TweenProgress;
	}

	[StructLayout(LayoutKind.Explicit, Size = 36)]
	protected ref struct __TweenParameterSpeed_FunctionParams
	{
		[FieldOffset(0)]
		public float TweenTarget;

		[FieldOffset(4)]
		public float TweenSpeed;

		[FieldOffset(8)]
		public float TweenDeltaSecond;
	}

	[StructLayout(LayoutKind.Explicit, Size = 120)]
	protected ref struct __UpdatePlayerSEEnvironmentFactor_FunctionParams
	{
		[FieldOffset(0)]
		public float EnvironmentFactor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InitPlayer_FunctionParams
	{
		[FieldOffset(0)]
		public nint Data;

		[FieldOffset(8)]
		public nint ScreenEffectRoot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __Set_Effect_Hidden_FunctionParams
	{
		[FieldOffset(0)]
		public bool bToHide;

		[FieldOffset(1)]
		public bool bOverrideFadeSpeed;

		[FieldOffset(4)]
		public float OverrideFadeSpeed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __SetUIVisible_FunctionParams
	{
		[FieldOffset(0)]
		public bool Visible;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __TweenParameter_FunctionParams
	{
		[FieldOffset(0)]
		public float TweenTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __TweenParameterImmediately_FunctionParams
	{
		[FieldOffset(0)]
		public float TweenTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectPlayer.BP_ScreenEffectPlayer_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Data;

	internal static int __PropertyOffset_State;

	internal static int __PropertyOffset_TimeCounter;

	internal static int __PropertyOffset_TargetActor;

	internal static int __PropertyOffset_CachedComponents;

	private TArray<UActorComponent>? _CachedComponents;

	internal static int __PropertyOffset_bToHide;

	internal static int __PropertyOffset_Alpha;

	internal static int __PropertyOffset_FadeSpeed;

	internal static int __PropertyOffset_FadeOutSpeed;

	internal static int __PropertyOffset_CachedUIActors;

	private TArray<AActor>? _CachedUIActors;

	internal static int __PropertyOffset_bVisible;

	internal static int __PropertyOffset_ScreenEffectRoot;

	internal static int __PropertyOffset_bNeedToDestroy;

	internal static int __PropertyOffset_CacheEnvironmentFactor;

	internal static int __PropertyOffset_ParameterTweenProgress;

	internal static int __PropertyOffset_ParameterTweenSpeed;

	internal static int __PropertyOffset_ParameterTweenTarget;

	internal static int __PropertyOffset_NiagaraFrameDeltaTime;

	internal static int __PropertyOffset_NiagaraFrameDeltaTimeDirty;

	private static nint __SetNiagaraFrameDeltaTime_NativeFunctionPtr;

	private static nint __AlmostEqual_NativeFunctionPtr;

	private static nint __SetExtraState_NativeFunctionPtr;

	private static nint __Refresh_Addition_Parameter_NativeFunctionPtr;

	private static nint __TweenParameterSpeed_NativeFunctionPtr;

	private static nint __BP_ScreenEffectPlayer_AutoGenFunc_NativeFunctionPtr;

	private static nint __DelayEndAudioCall_NativeFunctionPtr;

	private static nint __UpdatePlayerSEEnvironmentFactor_NativeFunctionPtr;

	private static nint __Destroy_Player_NativeFunctionPtr;

	private static nint __ClearPlayer_NativeFunctionPtr;

	private static nint __InitPlayer_NativeFunctionPtr;

	private static nint __BeforeStart_NativeFunctionPtr;

	private static nint __Set_Effect_Hidden_NativeFunctionPtr;

	private static nint __SetUIVisible_NativeFunctionPtr;

	private static nint __UpdateComponentsAlpha_NativeFunctionPtr;

	private static nint __UpdateComponents_NativeFunctionPtr;

	private static nint __EndPlayer_NativeFunctionPtr;

	private static nint __Start_Player_NativeFunctionPtr;

	private static nint __TweenParameter_NativeFunctionPtr;

	private static nint __TweenParameterImmediately_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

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

	public unsafe EffectScreenPlayData_C? Data
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<EffectScreenPlayData_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Data), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<E_SE_PlayState> State
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<E_SE_PlayState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_State), value);
		}
	}

	public unsafe float TimeCounter
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeCounter);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TimeCounter) = value;
		}
	}

	public unsafe AActor? TargetActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetActor), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UActorComponent> CachedComponents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CachedComponents ?? (_CachedComponents = new TArray<UActorComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_CachedComponents, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UActorComponent>(CachedComponents, value);
		}
	}

	public unsafe bool bToHide
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bToHide);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bToHide) = value;
		}
	}

	public unsafe float Alpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Alpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Alpha) = value;
		}
	}

	public unsafe float FadeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeSpeed) = value;
		}
	}

	public unsafe float FadeOutSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FadeOutSpeed) = value;
		}
	}

	public TArray<AActor> CachedUIActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CachedUIActors ?? (_CachedUIActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_CachedUIActors, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(CachedUIActors, value);
		}
	}

	public unsafe bool bVisible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bVisible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bVisible) = value;
		}
	}

	public unsafe AUIContainerActor? ScreenEffectRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AUIContainerActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ScreenEffectRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bNeedToDestroy
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bNeedToDestroy);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bNeedToDestroy) = value;
		}
	}

	public unsafe float CacheEnvironmentFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheEnvironmentFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheEnvironmentFactor) = value;
		}
	}

	public unsafe float ParameterTweenProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenProgress) = value;
		}
	}

	public unsafe float ParameterTweenSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenSpeed) = value;
		}
	}

	public unsafe float ParameterTweenTarget
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenTarget);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ParameterTweenTarget) = value;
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

	public unsafe bool NiagaraFrameDeltaTimeDirty
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraFrameDeltaTimeDirty);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_NiagaraFrameDeltaTimeDirty) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/ScreenEffect/BP_ScreenEffectPlayer.BP_ScreenEffectPlayer_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_ScreenEffectPlayer_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_ScreenEffectPlayer_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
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
		__SetNiagaraFrameDeltaTime_FunctionParams* ptr = (__SetNiagaraFrameDeltaTime_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetNiagaraFrameDeltaTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTime = DeltaTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetNiagaraFrameDeltaTime_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void AlmostEqual(float val1, float val2, ref bool isequal)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AlmostEqual_FunctionParams* ptr = (__AlmostEqual_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AlmostEqual_NativeFunctionPtr), (void*)ptr, 1);
		ptr->val1 = val1;
		ptr->val2 = val2;
		ptr->isequal = isequal;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AlmostEqual_NativeFunctionPtr, (void*)ptr);
		isequal = ptr->isequal;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetExtraState(int ExtraState)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__SetExtraState_FunctionParams* ptr = (__SetExtraState_FunctionParams*)(((long)stackalloc byte[255] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetExtraState_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ExtraState = ExtraState;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetExtraState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Refresh_Addition_Parameter(float TweenProgress)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__Refresh_Addition_Parameter_FunctionParams* ptr = (__Refresh_Addition_Parameter_FunctionParams*)(((long)stackalloc byte[911] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Refresh_Addition_Parameter_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TweenProgress = TweenProgress;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Refresh_Addition_Parameter_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TweenParameterSpeed(float TweenTarget, float TweenSpeed, float TweenDeltaSecond)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TweenParameterSpeed_FunctionParams* ptr = (__TweenParameterSpeed_FunctionParams*)(((long)stackalloc byte[51] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TweenParameterSpeed_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TweenTarget = TweenTarget;
		ptr->TweenSpeed = TweenSpeed;
		ptr->TweenDeltaSecond = TweenDeltaSecond;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TweenParameterSpeed_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BP_ScreenEffectPlayer_AutoGenFunc()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BP_ScreenEffectPlayer_AutoGenFunc_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DelayEndAudioCall()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DelayEndAudioCall_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePlayerSEEnvironmentFactor(float EnvironmentFactor)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__UpdatePlayerSEEnvironmentFactor_FunctionParams* ptr = (__UpdatePlayerSEEnvironmentFactor_FunctionParams*)(((long)stackalloc byte[135] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdatePlayerSEEnvironmentFactor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EnvironmentFactor = EnvironmentFactor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePlayerSEEnvironmentFactor_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Destroy_Player()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Destroy_Player_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearPlayer()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearPlayer_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitPlayer(EffectScreenPlayData_C? Data, AUIContainerActor? ScreenEffectRoot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InitPlayer_FunctionParams* ptr = (__InitPlayer_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InitPlayer_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Data = ((Data != null) ? ((UnrealObject)Data).NativePtr : IntPtr.Zero);
		ptr->ScreenEffectRoot = ((ScreenEffectRoot != null) ? ((UnrealObject)ScreenEffectRoot).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitPlayer_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BeforeStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Effect_Hidden(bool bToHide, bool bOverrideFadeSpeed, float OverrideFadeSpeed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Set_Effect_Hidden_FunctionParams* ptr = (__Set_Effect_Hidden_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Effect_Hidden_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bToHide = bToHide;
		ptr->bOverrideFadeSpeed = bOverrideFadeSpeed;
		ptr->OverrideFadeSpeed = OverrideFadeSpeed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Effect_Hidden_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetUIVisible(bool Visible)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetUIVisible_FunctionParams* ptr = (__SetUIVisible_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetUIVisible_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Visible = Visible;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetUIVisible_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateComponentsAlpha()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateComponentsAlpha_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateComponents()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateComponents_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EndPlayer()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EndPlayer_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Start_Player()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Start_Player_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TweenParameter(float TweenTarget)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TweenParameter_FunctionParams* ptr = (__TweenParameter_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TweenParameter_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TweenTarget = TweenTarget;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TweenParameter_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TweenParameterImmediately(float TweenTarget)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TweenParameterImmediately_FunctionParams* ptr = (__TweenParameterImmediately_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TweenParameterImmediately_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TweenTarget = TweenTarget;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TweenParameterImmediately_NativeFunctionPtr, (void*)ptr);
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

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_ScreenEffectPlayer_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
