using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect.Scene;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/Scene/SceneEffectStatePostVolume.SceneEffectStatePostVolume_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SceneEffectStatePostVolume_C : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetEffect_FunctionParams
	{
		[FieldOffset(0)]
		public float Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetToxicFog_FunctionParams
	{
		[FieldOffset(0)]
		public float Value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetAirWall_FunctionParams
	{
		[FieldOffset(0)]
		public float value;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/Scene/SceneEffectStatePostVolume.SceneEffectStatePostVolume_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_KuroPostProcess;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Enabled;

	internal static int __PropertyOffset_value;

	private static nint __SetToxicFog_Debug_NativeFunctionPtr;

	private static nint __SetWall_Debug_NativeFunctionPtr;

	private static nint __SetEffect_NativeFunctionPtr;

	private static nint __DisableVolume_NativeFunctionPtr;

	private static nint __EnableVolume_NativeFunctionPtr;

	private static nint __SetToxicFog_NativeFunctionPtr;

	private static nint __SetAirWall_NativeFunctionPtr;

	public unsafe UKuroPostProcessComponent? KuroPostProcess
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroPostProcessComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_KuroPostProcess), (IUnrealUObject)(object)value);
		}
	}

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

	public unsafe bool Enabled
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enabled);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enabled) = value;
		}
	}

	public unsafe float value
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_value);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_value) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Effect/Scene/SceneEffectStatePostVolume.SceneEffectStatePostVolume_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public SceneEffectStatePostVolume_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public SceneEffectStatePostVolume_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SetToxicFog_Debug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetToxicFog_Debug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetWall_Debug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetWall_Debug_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetEffect(float Value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetEffect_FunctionParams* ptr = (__SetEffect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Value = Value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DisableVolume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DisableVolume_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnableVolume()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnableVolume_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetToxicFog(float Value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetToxicFog_FunctionParams* ptr = (__SetToxicFog_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetToxicFog_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Value = Value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetToxicFog_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetAirWall(float value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetAirWall_FunctionParams* ptr = (__SetAirWall_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetAirWall_NativeFunctionPtr), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetAirWall_NativeFunctionPtr, (void*)ptr);
	}

	protected SceneEffectStatePostVolume_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
