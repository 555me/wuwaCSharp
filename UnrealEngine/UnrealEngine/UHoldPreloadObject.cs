#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.HoldPreloadObject")]
[UnrealStructLayout(144, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 144)]
public class UHoldPreloadObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.HoldPreloadObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CommonAssets;

	private TArray<UObject>? _CommonAssets;

	internal static int __PropertyOffset_EntityAssetMap;

	private TMap<int, FPreloadObjectCollection>? _EntityAssetMap;

	public TArray<UObject> CommonAssets
	{
		get
		{
			FastCheckIsValid();
			return _CommonAssets ?? (_CommonAssets = new TArray<UObject>(NativePtr + __PropertyOffset_CommonAssets, this));
		}
		set
		{
			CommonAssets.CopyAssign(value);
		}
	}

	public TMap<int, FPreloadObjectCollection> EntityAssetMap
	{
		get
		{
			FastCheckIsValid();
			return _EntityAssetMap ?? (_EntityAssetMap = new TMap<int, FPreloadObjectCollection>(NativePtr + __PropertyOffset_EntityAssetMap, this));
		}
		set
		{
			EntityAssetMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UHoldPreloadObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UHoldPreloadObject(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool RemoveEntityAssets(int EntityId)
	{
		return __RemoveEntityAssets_Internal(NativePtr, EntityId);
	}

	public bool GetEntityAssetArray(int EntityId, ref TArray<UObject>? OutAssets)
	{
		return __GetEntityAssetArray_Internal(NativePtr, EntityId, (OutAssets ?? new TArray<UObject>()).NativePtr);
	}

	public TArray<UObject> GetCommonAssetArray()
	{
		return new TArray<UObject>(__GetCommonAssetArray_Internal(NativePtr), null);
	}

	public void ClearEntityAssetMap()
	{
		__ClearEntityAssetMap_Internal(NativePtr);
	}

	public void ClearCommonAsset()
	{
		__ClearCommonAsset_Internal(NativePtr);
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	public bool AddEntityAsset(int EntityId, UObject? InObject)
	{
		return __AddEntityAsset_Internal(NativePtr, EntityId, InObject?.NativePtr ?? IntPtr.Zero);
	}

	public void AddCommonAsset(UObject? InObject)
	{
		__AddCommonAsset_Internal(NativePtr, InObject?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveEntityAssets_Internal(nint @this, int EntityId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetEntityAssetArray_Internal(nint @this, int EntityId, nint OutAssets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCommonAssetArray_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearEntityAssetMap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCommonAsset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddEntityAsset_Internal(nint @this, int EntityId, nint InObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCommonAsset_Internal(nint @this, nint InObject);

	static UHoldPreloadObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.HoldPreloadObject");
	}

	protected UHoldPreloadObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
