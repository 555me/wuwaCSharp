using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Scene.Light;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Scene/Light/BP_LightsGroup.BP_LightsGroup_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_LightsGroup_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetPlacementSortOrder_FunctionParams
	{
		[FieldOffset(0)]
		public int __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __LightsColorChange_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;

		[FieldOffset(4)]
		public FLinearColor ColorOriginal;

		[FieldOffset(20)]
		public FLinearColor ColorTarget;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Timer_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __TurnOnLights_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __TurnOffLights_FunctionParams
	{
		[FieldOffset(0)]
		public float ElapsedTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 160)]
	protected ref struct __ToggleLights_FunctionParams
	{
		[FieldOffset(0)]
		public bool inEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Scene/Light/BP_LightsGroup.BP_LightsGroup_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_IsTick;

	internal static int __PropertyOffset_TurnOffOrOn;

	internal static int __PropertyOffset_UseSimpleToggle;

	internal static int __PropertyOffset_UseColorChange;

	internal static int __PropertyOffset_Time;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_DeltaSeconds;

	internal static int __PropertyOffset_LightsIntensity;

	private TArray<float>? _LightsIntensity;

	internal static int __PropertyOffset_ColorOriginal;

	internal static int __PropertyOffset_ColorTarget;

	internal static int __PropertyOffset_Test;

	internal static int __PropertyOffset_EnableLightsOnBeginPlay;

	private static nint __GetPlacementSortOrder_NativeFunctionPtr;

	private static nint __LightsColorChange_NativeFunctionPtr;

	private static nint __ToggleLightsColorChange_NativeFunctionPtr;

	private static nint __GetLightsIntensity_NativeFunctionPtr;

	private static nint __Timer_NativeFunctionPtr;

	private static nint __TurnOnLights_NativeFunctionPtr;

	private static nint __TurnOffLights_NativeFunctionPtr;

	private static nint __ToggleLightsIntensity_NativeFunctionPtr;

	private static nint __ToggleLights_NativeFunctionPtr;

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

	public unsafe bool IsTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsTick) = value;
		}
	}

	public unsafe bool TurnOffOrOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnOffOrOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnOffOrOn) = value;
		}
	}

	public unsafe bool UseSimpleToggle
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimpleToggle);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseSimpleToggle) = value;
		}
	}

	public unsafe bool UseColorChange
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseColorChange);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseColorChange) = value;
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe float DeltaSeconds
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaSeconds) = value;
		}
	}

	public TArray<float> LightsIntensity
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _LightsIntensity ?? (_LightsIntensity = new TArray<float>(((UnrealObject)this).NativePtr + __PropertyOffset_LightsIntensity, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<float>(LightsIntensity, value);
		}
	}

	public unsafe FLinearColor ColorOriginal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorOriginal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorOriginal), value);
		}
	}

	public unsafe FLinearColor ColorTarget
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorTarget));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorTarget), value);
		}
	}

	public unsafe string Test
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Test));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Test), value);
		}
	}

	public unsafe bool EnableLightsOnBeginPlay
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLightsOnBeginPlay);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableLightsOnBeginPlay) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Scene/Light/BP_LightsGroup.BP_LightsGroup_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_LightsGroup_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_LightsGroup_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual int GetPlacementSortOrder()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetPlacementSortOrder_FunctionParams* ptr = (__GetPlacementSortOrder_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPlacementSortOrder_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPlacementSortOrder_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual int GetPlacementSortOrder_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetPlacementSortOrder_FunctionParams* ptr = (__GetPlacementSortOrder_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPlacementSortOrder_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetPlacementSortOrder_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void LightsColorChange(float ElapsedTime, FLinearColor ColorOriginal, FLinearColor ColorTarget)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		__LightsColorChange_FunctionParams* ptr = (__LightsColorChange_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LightsColorChange_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		Unsafe.Write(&ptr->ColorOriginal, ColorOriginal);
		Unsafe.Write(&ptr->ColorTarget, ColorTarget);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LightsColorChange_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ToggleLightsColorChange()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ToggleLightsColorChange_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetLightsIntensity()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetLightsIntensity_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Timer(ref float ElapsedTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Timer_FunctionParams* ptr = (__Timer_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Timer_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Timer_NativeFunctionPtr, (void*)ptr);
		ElapsedTime = ptr->ElapsedTime;
	}

	[SkipLocalsInit]
	public unsafe virtual void TurnOnLights(float ElapsedTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TurnOnLights_FunctionParams* ptr = (__TurnOnLights_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TurnOnLights_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TurnOnLights_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TurnOffLights(float ElapsedTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TurnOffLights_FunctionParams* ptr = (__TurnOffLights_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TurnOffLights_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ElapsedTime = ElapsedTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TurnOffLights_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ToggleLightsIntensity()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ToggleLightsIntensity_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ToggleLights(bool inEnable)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__ToggleLights_FunctionParams* ptr = (__ToggleLights_FunctionParams*)(((long)stackalloc byte[175] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ToggleLights_NativeFunctionPtr), (void*)ptr, 1);
		ptr->inEnable = inEnable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ToggleLights_NativeFunctionPtr, (void*)ptr);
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

	protected BP_LightsGroup_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
