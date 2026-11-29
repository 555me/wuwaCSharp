#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneSystem")]
[UnrealStructLayout(328, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 328)]
public class UKuroUiSceneSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnKuroUiSceneLoadComplete;

	private FKuroUiSceneLoadCompleteDelegate? _OnKuroUiSceneLoadComplete;

	internal static int __PropertyOffset_OnKuroUiSceneUnLoadComplete;

	private FKuroUiSceneUnLoadCompleteDelegate? _OnKuroUiSceneUnLoadComplete;

	internal static int __PropertyOffset_OnKuroUiSceneVisibleComplete;

	private FKuroUiSceneVisibleCompleteDelegate? _OnKuroUiSceneVisibleComplete;

	internal static int __PropertyOffset_OnKuroUiSceneInVisibleComplete;

	private FKuroUiSceneInVisibleCompleteDelegate? _OnKuroUiSceneInVisibleComplete;

	internal static int __PropertyOffset_AllStreamingLevelInfo;

	private TMap<string, UKuroUiSceneInfo>? _AllStreamingLevelInfo;

	internal static int __PropertyOffset_LevelLoadingCount;

	internal static int __PropertyOffset_LastGlobalGiActorId;

	internal static int __PropertyOffset_CurrentShowScenePath;

	public FKuroUiSceneLoadCompleteDelegate OnKuroUiSceneLoadComplete
	{
		get
		{
			FastCheckIsValid();
			return _OnKuroUiSceneLoadComplete ?? (_OnKuroUiSceneLoadComplete = new FKuroUiSceneLoadCompleteDelegate(NativePtr + __PropertyOffset_OnKuroUiSceneLoadComplete, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKuroUiSceneLoadComplete, value?.NativePtr ?? 0);
		}
	}

	public FKuroUiSceneUnLoadCompleteDelegate OnKuroUiSceneUnLoadComplete
	{
		get
		{
			FastCheckIsValid();
			return _OnKuroUiSceneUnLoadComplete ?? (_OnKuroUiSceneUnLoadComplete = new FKuroUiSceneUnLoadCompleteDelegate(NativePtr + __PropertyOffset_OnKuroUiSceneUnLoadComplete, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKuroUiSceneUnLoadComplete, value?.NativePtr ?? 0);
		}
	}

	public FKuroUiSceneVisibleCompleteDelegate OnKuroUiSceneVisibleComplete
	{
		get
		{
			FastCheckIsValid();
			return _OnKuroUiSceneVisibleComplete ?? (_OnKuroUiSceneVisibleComplete = new FKuroUiSceneVisibleCompleteDelegate(NativePtr + __PropertyOffset_OnKuroUiSceneVisibleComplete, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKuroUiSceneVisibleComplete, value?.NativePtr ?? 0);
		}
	}

	public FKuroUiSceneInVisibleCompleteDelegate OnKuroUiSceneInVisibleComplete
	{
		get
		{
			FastCheckIsValid();
			return _OnKuroUiSceneInVisibleComplete ?? (_OnKuroUiSceneInVisibleComplete = new FKuroUiSceneInVisibleCompleteDelegate(NativePtr + __PropertyOffset_OnKuroUiSceneInVisibleComplete, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKuroUiSceneInVisibleComplete, value?.NativePtr ?? 0);
		}
	}

	public TMap<string, UKuroUiSceneInfo> AllStreamingLevelInfo
	{
		get
		{
			FastCheckIsValid();
			return _AllStreamingLevelInfo ?? (_AllStreamingLevelInfo = new TMap<string, UKuroUiSceneInfo>(NativePtr + __PropertyOffset_AllStreamingLevelInfo, this));
		}
		set
		{
			AllStreamingLevelInfo.CopyAssign(value);
		}
	}

	public unsafe int LevelLoadingCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LevelLoadingCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LevelLoadingCount) = value;
		}
	}

	public unsafe int LastGlobalGiActorId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LastGlobalGiActorId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LastGlobalGiActorId) = value;
		}
	}

	public unsafe string CurrentShowScenePath
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_CurrentShowScenePath));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_CurrentShowScenePath), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroUiSceneSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroUiSceneSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool UnloadUiScene(string ScenePath)
	{
		FString ScenePath2 = FString.AllocTemp(ScenePath);
		bool result = __UnloadUiScene_Internal(NativePtr, in ScenePath2);
		FString.NativeDestruct(&ScenePath2);
		return result;
	}

	public bool StartUiSceneRendering()
	{
		return __StartUiSceneRendering_Internal(NativePtr);
	}

	public unsafe void PreloadUiScene(string ScenePath, FVector WorldPositionOffset)
	{
		FString ScenePath2 = FString.AllocTemp(ScenePath);
		__PreloadUiScene_Internal(NativePtr, in ScenePath2, WorldPositionOffset);
		FString.NativeDestruct(&ScenePath2);
	}

	public unsafe void InvokeSceneVisible(string ScenePath)
	{
		FString ScenePath2 = FString.AllocTemp(ScenePath);
		__InvokeSceneVisible_Internal(NativePtr, in ScenePath2);
		FString.NativeDestruct(&ScenePath2);
	}

	public FVector GetUiSceneWorldPositionOffset()
	{
		return __GetUiSceneWorldPositionOffset_Internal(NativePtr);
	}

	public TMap<string, EKuroUiSceneLoadingState> GetUiSceneStates()
	{
		return new TMap<string, EKuroUiSceneLoadingState>(__GetUiSceneStates_Internal(NativePtr), null);
	}

	public unsafe EKuroUiSceneLoadingState GetUiSceneLoadingState(string ScenePath)
	{
		FString ScenePath2 = FString.AllocTemp(ScenePath);
		EKuroUiSceneLoadingState result = __GetUiSceneLoadingState_Internal(NativePtr, in ScenePath2);
		FString.NativeDestruct(&ScenePath2);
		return result;
	}

	public static UKuroUiSceneSystem? GetKuroUiSceneSystem(UWorld? InWorld)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroUiSceneSystem>(__GetKuroUiSceneSystem_Internal(InWorld?.NativePtr ?? IntPtr.Zero));
	}

	public EKuroUiSceneLoadingState GetAllUiSceneLoadingState()
	{
		return __GetAllUiSceneLoadingState_Internal(NativePtr);
	}

	public bool EndUiSceneRendering()
	{
		return __EndUiSceneRendering_Internal(NativePtr);
	}

	public unsafe void D_PreloadUiScene(string ScenePath, FVectorDouble WorldPositionOffset)
	{
		FString ScenePath2 = FString.AllocTemp(ScenePath);
		__D_PreloadUiScene_Internal(NativePtr, in ScenePath2, WorldPositionOffset);
		FString.NativeDestruct(&ScenePath2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UnloadUiScene_Internal(nint @this, in FString ScenePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartUiSceneRendering_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreloadUiScene_Internal(nint @this, in FString ScenePath, FVector WorldPositionOffset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InvokeSceneVisible_Internal(nint @this, in FString ScenePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUiSceneWorldPositionOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetUiSceneStates_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroUiSceneLoadingState __GetUiSceneLoadingState_Internal(nint @this, in FString ScenePath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetKuroUiSceneSystem_Internal(nint InWorld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroUiSceneLoadingState __GetAllUiSceneLoadingState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EndUiSceneRendering_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_PreloadUiScene_Internal(nint @this, in FString ScenePath, FVectorDouble WorldPositionOffset);

	static UKuroUiSceneSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroUiSceneSystem");
	}

	protected UKuroUiSceneSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
