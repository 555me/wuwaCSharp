#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSceneUI.SceneUiAnchorActor")]
[UnrealStructLayout(1328, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1328)]
public class ASceneUiAnchorActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSceneUI.SceneUiAnchorActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultViewName;

	internal static int __PropertyOffset_bLockFaceCamera;

	internal static int __PropertyOffset_PendingOpenParams;

	private TMap<string, string>? _PendingOpenParams;

	public unsafe string DefaultViewName
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_DefaultViewName));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_DefaultViewName), value);
		}
	}

	public unsafe bool bLockFaceCamera
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockFaceCamera);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockFaceCamera) = value;
		}
	}

	public TMap<string, string> PendingOpenParams
	{
		get
		{
			FastCheckIsValid();
			return _PendingOpenParams ?? (_PendingOpenParams = new TMap<string, string>(NativePtr + __PropertyOffset_PendingOpenParams, this));
		}
		set
		{
			PendingOpenParams.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ASceneUiAnchorActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ASceneUiAnchorActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void Preload(string ViewName)
	{
		FString ViewName2 = FString.AllocTemp(ViewName);
		__Preload_Internal(NativePtr, in ViewName2);
		FString.NativeDestruct(&ViewName2);
	}

	public unsafe void OpenWithMap(string ViewName, in TMap<string, string>? Params)
	{
		FString ViewName2 = FString.AllocTemp(ViewName);
		__OpenWithMap_Internal(NativePtr, in ViewName2, (Params ?? new TMap<string, string>()).NativeMapPtr);
		FString.NativeDestruct(&ViewName2);
	}

	public void OpenDefault()
	{
		__OpenDefault_Internal(NativePtr);
	}

	public unsafe void Open(string ViewName, string Param)
	{
		FString ViewName2 = FString.AllocTemp(ViewName);
		FString Param2 = FString.AllocTemp(Param);
		__Open_Internal(NativePtr, in ViewName2, in Param2);
		FString.NativeDestruct(&ViewName2);
		FString.NativeDestruct(&Param2);
	}

	public void Hide()
	{
		__Hide_Internal(NativePtr);
	}

	public void DestroyUi()
	{
		__DestroyUi_Internal(NativePtr);
	}

	public void CloseUi()
	{
		__CloseUi_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Preload_Internal(nint @this, in FString ViewName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenWithMap_Internal(nint @this, in FString ViewName, nint Params);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OpenDefault_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Open_Internal(nint @this, in FString ViewName, in FString Param);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Hide_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DestroyUi_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CloseUi_Internal(nint @this);

	static ASceneUiAnchorActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSceneUI.SceneUiAnchorActor");
	}

	protected ASceneUiAnchorActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
