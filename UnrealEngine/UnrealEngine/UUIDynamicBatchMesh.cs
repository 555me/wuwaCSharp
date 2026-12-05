#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDynamicBatchMesh")]
[UnrealStructLayout(2144, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2144)]
public class UUIDynamicBatchMesh : UUIBaseRenderable, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDynamicBatchMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_GeometryHandleMap;

	private TMap<int, UGeometryHandle>? _GeometryHandleMap;

	internal static int __PropertyOffset_GeometryHandlePool;

	private TArray<UGeometryHandle>? _GeometryHandlePool;

	internal static int __PropertyOffset_bGenerateGeometryHandle;

	internal static int __PropertyOffset_GeometryHandleMaxCount;

	internal static int __PropertyOffset_SingleGeometryExistTime;

	internal static int __PropertyOffset_MaxVerticeCount;

	public TMap<int, UGeometryHandle> GeometryHandleMap
	{
		get
		{
			FastCheckIsValid();
			return _GeometryHandleMap ?? (_GeometryHandleMap = new TMap<int, UGeometryHandle>(NativePtr + __PropertyOffset_GeometryHandleMap, this));
		}
		set
		{
			GeometryHandleMap.CopyAssign(value);
		}
	}

	public TArray<UGeometryHandle> GeometryHandlePool
	{
		get
		{
			FastCheckIsValid();
			return _GeometryHandlePool ?? (_GeometryHandlePool = new TArray<UGeometryHandle>(NativePtr + __PropertyOffset_GeometryHandlePool, this));
		}
		set
		{
			GeometryHandlePool.CopyAssign(value);
		}
	}

	public unsafe bool bGenerateGeometryHandle
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGenerateGeometryHandle);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGenerateGeometryHandle) = value;
		}
	}

	public unsafe int GeometryHandleMaxCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GeometryHandleMaxCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GeometryHandleMaxCount) = value;
		}
	}

	public unsafe float SingleGeometryExistTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SingleGeometryExistTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SingleGeometryExistTime) = value;
		}
	}

	public unsafe int MaxVerticeCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxVerticeCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxVerticeCount) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDynamicBatchMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDynamicBatchMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void MarkAllItemGeometryDirty(UUIItem? ContainerNode)
	{
		__MarkAllItemGeometryDirty_Internal(NativePtr, ContainerNode?.NativePtr ?? IntPtr.Zero);
	}

	public void ClearAllGeometries()
	{
		__ClearAllGeometries_Internal(NativePtr);
	}

	public void AddContainerNode(UUIItem? ContainerNode, bool bClearTransformChanged = false)
	{
		__AddContainerNode_Internal(NativePtr, ContainerNode?.NativePtr ?? IntPtr.Zero, bClearTransformChanged);
	}

	public UGeometryHandle? AddBatchGeometryRenderable(UUIBatchGeometryRenderable? Renderable)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UGeometryHandle>(__AddBatchGeometryRenderable_Internal(NativePtr, Renderable?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkAllItemGeometryDirty_Internal(nint @this, nint ContainerNode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllGeometries_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddContainerNode_Internal(nint @this, nint ContainerNode, bool bClearTransformChanged);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddBatchGeometryRenderable_Internal(nint @this, nint Renderable);

	static UUIDynamicBatchMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDynamicBatchMesh");
	}

	protected UUIDynamicBatchMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
