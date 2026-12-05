#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroResourceManager")]
[UnrealStructLayout(416, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public class UKuroResourceManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroResourceManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LoadResourceDelegate;

	private FKuroLoadResourceDelegate? _LoadResourceDelegate;

	public FKuroLoadResourceDelegate LoadResourceDelegate
	{
		get
		{
			FastCheckIsValid();
			return _LoadResourceDelegate ?? (_LoadResourceDelegate = new FKuroLoadResourceDelegate(NativePtr + __PropertyOffset_LoadResourceDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_LoadResourceDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroResourceManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroResourceManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool WaitComplete(int HandleId, float Timeout)
	{
		return __WaitComplete_Internal(NativePtr, HandleId, Timeout);
	}

	public void Release(int HandleId)
	{
		__Release_Internal(NativePtr, HandleId);
	}

	public unsafe int LoadWithIdByName(in FName Path, int HandleId)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __LoadWithIdByName_Internal(NativePtr, in Path, HandleId);
		}
	}

	public unsafe int LoadWithIdAndTagByName(in FName Path, int HandleId, FName MemTag)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __LoadWithIdAndTagByName_Internal(NativePtr, in Path, HandleId, MemTag);
		}
	}

	public unsafe int LoadWithIdAndTag(string Path, int HandleId, FName MemTag)
	{
		FString Path2 = FString.AllocTemp(Path);
		int result = __LoadWithIdAndTag_Internal(NativePtr, in Path2, HandleId, MemTag);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe int LoadWithId(string Path, int HandleId)
	{
		FString Path2 = FString.AllocTemp(Path);
		int result = __LoadWithId_Internal(NativePtr, in Path2, HandleId);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe int LoadAsyncWithIdByName(in FName Path, int HandleId, int Priority)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __LoadAsyncWithIdByName_Internal(NativePtr, in Path, HandleId, Priority);
		}
	}

	public unsafe int LoadAsyncWithIdAndTagByName(in FName Path, int HandleId, int Priority, FName MemTag)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return __LoadAsyncWithIdAndTagByName_Internal(NativePtr, in Path, HandleId, Priority, MemTag);
		}
	}

	public unsafe int LoadAsyncWithIdAndTag(string Path, int HandleId, int Priority, FName MemTag)
	{
		FString Path2 = FString.AllocTemp(Path);
		int result = __LoadAsyncWithIdAndTag_Internal(NativePtr, in Path2, HandleId, Priority, MemTag);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe int LoadAsyncWithId(string Path, int HandleId, int Priority)
	{
		FString Path2 = FString.AllocTemp(Path);
		int result = __LoadAsyncWithId_Internal(NativePtr, in Path2, HandleId, Priority);
		FString.NativeDestruct(&Path2);
		return result;
	}

	public unsafe UObject? GetLoadedAssetByName(in FName Path)
	{
		fixed (FName* ptr = &Path)
		{
			void* ptr2 = ptr;
			return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetLoadedAssetByName_Internal(NativePtr, in Path));
		}
	}

	public unsafe UObject? GetLoadedAsset(string Path)
	{
		FString Path2 = FString.AllocTemp(Path);
		UObject? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetLoadedAsset_Internal(NativePtr, in Path2));
		FString.NativeDestruct(&Path2);
		return orCreateUObjectByNativePointer;
	}

	public UObject? GetAsset(int HandleId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UObject>(__GetAsset_Internal(NativePtr, HandleId));
	}

	public void DebugDumpLoadingAssets()
	{
		__DebugDumpLoadingAssets_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __WaitComplete_Internal(nint @this, int HandleId, float Timeout);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Release_Internal(nint @this, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadWithIdByName_Internal(nint @this, in FName Path, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadWithIdAndTagByName_Internal(nint @this, in FName Path, int HandleId, FName MemTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadWithIdAndTag_Internal(nint @this, in FString Path, int HandleId, FName MemTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadWithId_Internal(nint @this, in FString Path, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadAsyncWithIdByName_Internal(nint @this, in FName Path, int HandleId, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadAsyncWithIdAndTagByName_Internal(nint @this, in FName Path, int HandleId, int Priority, FName MemTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadAsyncWithIdAndTag_Internal(nint @this, in FString Path, int HandleId, int Priority, FName MemTag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __LoadAsyncWithId_Internal(nint @this, in FString Path, int HandleId, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLoadedAssetByName_Internal(nint @this, in FName Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLoadedAsset_Internal(nint @this, in FString Path);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAsset_Internal(nint @this, int HandleId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugDumpLoadingAssets_Internal(nint @this);

	static UKuroResourceManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroResourceManager");
	}

	protected UKuroResourceManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
