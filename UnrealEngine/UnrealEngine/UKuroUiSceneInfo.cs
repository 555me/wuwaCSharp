using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInfo")]
[UnrealStructLayout(128, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 128)]
public class UKuroUiSceneInfo : UObject, IUnrealUObject, IUnrealObject
{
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

	public void SetLevelVisible(bool InIsVisible)
	{
		__SetLevelVisible_Internal(NativePtr, InIsVisible);
	}

	public void OnLevelVisible()
	{
		__OnLevelVisible_Internal(NativePtr);
	}

	public void OnLevelLoad()
	{
		__OnLevelLoad_Internal(NativePtr);
	}

	public void OnLevelInVisible()
	{
		__OnLevelInVisible_Internal(NativePtr);
	}

	public unsafe void Init(ULevelStreamingDynamic? InLevelStreaming, ref string InLevelName, ref string OptionalName, ref FVector InLocation, UWorld? InWorld)
	{
		FString InLevelName2 = FString.AllocTemp(InLevelName);
		FString OptionalName2 = FString.AllocTemp(OptionalName);
		fixed (FVector* ptr = &InLocation)
		{
			void* ptr2 = ptr;
			__Init_Internal(NativePtr, InLevelStreaming?.NativePtr ?? IntPtr.Zero, ref InLevelName2, ref OptionalName2, ref InLocation, InWorld?.NativePtr ?? IntPtr.Zero);
			InLevelName = FString.ToString(in InLevelName2);
			FString.NativeDestruct(&InLevelName2);
			OptionalName = FString.ToString(in OptionalName2);
			FString.NativeDestruct(&OptionalName2);
		}
	}

	public void Destroy()
	{
		__Destroy_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLevelVisible_Internal(nint @this, bool InIsVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelLoad_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLevelInVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Init_Internal(nint @this, nint InLevelStreaming, ref FString InLevelName, ref FString OptionalName, ref FVector InLocation, nint InWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Destroy_Internal(nint @this);

	static UKuroUiSceneInfo()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneInfo");
	}

	protected UKuroUiSceneInfo(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
