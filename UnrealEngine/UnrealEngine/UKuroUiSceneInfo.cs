using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInfo")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroUiSceneInfo : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetLevelVisible_FunctionParams
	{
		[FieldOffset(0)]
		public bool InIsVisible;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __Init_FunctionParams
	{
		[FieldOffset(0)]
		public nint InLevelStreaming;

		[FieldOffset(8)]
		public FString InLevelName;

		[FieldOffset(24)]
		public FString OptionalName;

		[FieldOffset(40)]
		public FVector InLocation;

		[FieldOffset(56)]
		public nint InWorld;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInfo";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_LevelName;

	internal static int __PropertyOffset_OptionalLevelName;

	internal static int __PropertyOffset_IsLoaded;

	internal static int __PropertyOffset_IsVisible;

	internal static int __PropertyOffset_CurrentState;

	internal static int __PropertyOffset_LevelStreaming;

	internal static int __PropertyOffset_World;

	private static nint __SetLevelVisible_NativeFunctionPtr;

	private static nint __OnLevelVisible_NativeFunctionPtr;

	private static nint __OnLevelLoad_NativeFunctionPtr;

	private static nint __OnLevelInVisible_NativeFunctionPtr;

	private static nint __Init_NativeFunctionPtr;

	private static nint __Destroy_NativeFunctionPtr;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe string LevelName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_LevelName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_LevelName), value);
		}
	}

	public unsafe string OptionalLevelName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_OptionalLevelName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_OptionalLevelName), value);
		}
	}

	public unsafe bool IsLoaded
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsLoaded);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsLoaded) = value;
		}
	}

	public unsafe bool IsVisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsVisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsVisible) = value;
		}
	}

	public unsafe EKuroUiSceneLoadingState CurrentState
	{
		get
		{
			return *(EKuroUiSceneLoadingState*)(NativePtr + __PropertyOffset_CurrentState);
		}
		set
		{
			*(EKuroUiSceneLoadingState*)(NativePtr + __PropertyOffset_CurrentState) = value;
		}
	}

	public unsafe ULevelStreamingDynamic? LevelStreaming
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevelStreamingDynamic>((void**)(NativePtr + __PropertyOffset_LevelStreaming));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LevelStreaming), value);
		}
	}

	public unsafe UWorld? World
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UWorld>((void**)(NativePtr + __PropertyOffset_World));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_World), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroUiSceneInfo()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroUiSceneInfo(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void SetLevelVisible(bool InIsVisible)
	{
		__SetLevelVisible_FunctionParams* ptr = (__SetLevelVisible_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__SetLevelVisible_NativeFunctionPtr, ptr);
		ptr->InIsVisible = InIsVisible;
		UnrealReflectionUtils.CallUFunction(NativePtr, __SetLevelVisible_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void OnLevelVisible()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnLevelVisible_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void OnLevelLoad()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnLevelLoad_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void OnLevelInVisible()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnLevelInVisible_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void Init(ULevelStreamingDynamic? InLevelStreaming, ref string InLevelName, ref string OptionalName, ref FVector InLocation, UWorld? InWorld)
	{
		__Init_FunctionParams* ptr = (__Init_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__Init_NativeFunctionPtr, ptr);
		ptr->InLevelStreaming = InLevelStreaming?.NativePtr ?? IntPtr.Zero;
		FString.CopyFrom(&ptr->InLevelName, InLevelName);
		FString.CopyFrom(&ptr->OptionalName, OptionalName);
		ptr->InLocation = InLocation;
		ptr->InWorld = InWorld?.NativePtr ?? IntPtr.Zero;
		UnrealReflectionUtils.CallUFunction(NativePtr, __Init_NativeFunctionPtr, ptr);
		InLevelName = FString.ToString(&ptr->InLevelName);
		OptionalName = FString.ToString(&ptr->OptionalName);
		InLocation = ptr->InLocation;
		UnrealReflectionUtils.DestroyStruct(__Init_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void Destroy()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Destroy_NativeFunctionPtr, null);
	}

	static UKuroUiSceneInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInfo");
	}

	protected UKuroUiSceneInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
