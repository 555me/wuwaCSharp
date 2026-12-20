#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/ProceduralMeshComponent.ProceduralMeshComponent")]
[UnrealStructLayout(1808, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1808)]
public class UProceduralMeshComponent : UMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/ProceduralMeshComponent.ProceduralMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseComplexAsSimpleCollision;

	internal static int __PropertyOffset_bUseAsyncCooking;

	internal static int __PropertyOffset_bUseFullPrecisionUVs;

	internal static int __PropertyOffset_ProcMeshBodySetup;

	internal static int __PropertyOffset_LocalBounds;

	internal static int __PropertyOffset_AsyncBodySetupQueue;

	private TArray<UBodySetup>? _AsyncBodySetupQueue;

	public unsafe bool bUseComplexAsSimpleCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseComplexAsSimpleCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseComplexAsSimpleCollision) = value;
		}
	}

	public unsafe bool bUseAsyncCooking
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAsyncCooking);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAsyncCooking) = value;
		}
	}

	public unsafe bool bUseFullPrecisionUVs
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseFullPrecisionUVs) = value;
		}
	}

	public unsafe UBodySetup? ProcMeshBodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_ProcMeshBodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ProcMeshBodySetup), value);
		}
	}

	public unsafe FBoxSphereBounds LocalBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_LocalBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_LocalBounds) = value;
		}
	}

	public TArray<UBodySetup> AsyncBodySetupQueue
	{
		get
		{
			FastCheckIsValid();
			return _AsyncBodySetupQueue ?? (_AsyncBodySetupQueue = new TArray<UBodySetup>(NativePtr + __PropertyOffset_AsyncBodySetupQueue, this));
		}
		set
		{
			AsyncBodySetupQueue.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UProceduralMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UProceduralMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetUseFullPrecisionUVs(bool bNewUseFullPrecisionUVs)
	{
		__SetUseFullPrecisionUVs_Internal(NativePtr, bNewUseFullPrecisionUVs);
	}

	public void SetMeshSectionVisible(int SectionIndex, bool bNewVisibility)
	{
		__SetMeshSectionVisible_Internal(NativePtr, SectionIndex, bNewVisibility);
	}

	public bool IsMeshSectionVisible(int SectionIndex)
	{
		return __IsMeshSectionVisible_Internal(NativePtr, SectionIndex);
	}

	public int GetNumSections()
	{
		return __GetNumSections_Internal(NativePtr);
	}

	public void ClearMeshSection(int SectionIndex)
	{
		__ClearMeshSection_Internal(NativePtr, SectionIndex);
	}

	public void ClearCollisionConvexMeshes()
	{
		__ClearCollisionConvexMeshes_Internal(NativePtr);
	}

	public void ClearAllMeshSections()
	{
		__ClearAllMeshSections_Internal(NativePtr);
	}

	public void AddCollisionConvexMesh(TArray<FVector>? ConvexVerts)
	{
		__AddCollisionConvexMesh_Internal(NativePtr, (ConvexVerts ?? new TArray<FVector>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseFullPrecisionUVs_Internal(nint @this, bool bNewUseFullPrecisionUVs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMeshSectionVisible_Internal(nint @this, int SectionIndex, bool bNewVisibility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMeshSectionVisible_Internal(nint @this, int SectionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSections_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearMeshSection_Internal(nint @this, int SectionIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCollisionConvexMeshes_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllMeshSections_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddCollisionConvexMesh_Internal(nint @this, nint ConvexVerts);

	static UProceduralMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/ProceduralMeshComponent.ProceduralMeshComponent");
	}

	protected UProceduralMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
