#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.InstancedStaticMeshComponent")]
[UnrealStructLayout(2400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2400)]
public class UInstancedStaticMeshComponent : UStaticMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.InstancedStaticMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseFullPrecisionInstanceTransforms;

	internal static byte __PropertyMask_bUseFullPrecisionInstanceTransforms;

	internal static int __PropertyOffset_bUseCustomRandomValue;

	internal static byte __PropertyMask_bUseCustomRandomValue;

	internal static int __PropertyOffset_BaseRandomValue;

	internal static int __PropertyOffset_bDisableKuroISMScreenSizePerInstanceLOD;

	internal static byte __PropertyMask_bDisableKuroISMScreenSizePerInstanceLOD;

	internal static int __PropertyOffset_bDisableKuroISMOcclusionCulling;

	internal static byte __PropertyMask_bDisableKuroISMOcclusionCulling;

	internal static int __PropertyOffset_bISMScreenSizeUseBoundsCenter;

	internal static byte __PropertyMask_bISMScreenSizeUseBoundsCenter;

	internal static int __PropertyOffset_bCastShadowInCinematicQuality;

	internal static byte __PropertyMask_bCastShadowInCinematicQuality;

	internal static int __PropertyOffset_NumCustomDataFloats;

	internal static int __PropertyOffset_PerInstanceSMCustomData;

	private TArray<float>? _PerInstanceSMCustomData;

	internal static int __PropertyOffset_InstancingRandomSeed;

	internal static int __PropertyOffset_InstanceStartCullDistance;

	internal static int __PropertyOffset_InstanceEndCullDistance;

	internal static int __PropertyOffset_InstanceReorderTable;

	private TArray<int>? _InstanceReorderTable;

	internal static int __PropertyOffset_InstanceReorderTableLOD;

	private TArray<int>? _InstanceReorderTableLOD;

	internal static int __PropertyOffset_NumPendingLightmaps;

	public unsafe bool bUseFullPrecisionInstanceTransforms
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionInstanceTransforms) & __PropertyMask_bUseFullPrecisionInstanceTransforms) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseFullPrecisionInstanceTransforms) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseFullPrecisionInstanceTransforms) & ~__PropertyMask_bUseFullPrecisionInstanceTransforms) | (value ? __PropertyMask_bUseFullPrecisionInstanceTransforms : 0));
		}
	}

	public unsafe bool bUseCustomRandomValue
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseCustomRandomValue) & __PropertyMask_bUseCustomRandomValue) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseCustomRandomValue) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseCustomRandomValue) & ~__PropertyMask_bUseCustomRandomValue) | (value ? __PropertyMask_bUseCustomRandomValue : 0));
		}
	}

	public unsafe float BaseRandomValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BaseRandomValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BaseRandomValue) = value;
		}
	}

	public unsafe bool bDisableKuroISMScreenSizePerInstanceLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableKuroISMScreenSizePerInstanceLOD) & __PropertyMask_bDisableKuroISMScreenSizePerInstanceLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableKuroISMScreenSizePerInstanceLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableKuroISMScreenSizePerInstanceLOD) & ~__PropertyMask_bDisableKuroISMScreenSizePerInstanceLOD) | (value ? __PropertyMask_bDisableKuroISMScreenSizePerInstanceLOD : 0));
		}
	}

	public unsafe bool bDisableKuroISMOcclusionCulling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableKuroISMOcclusionCulling) & __PropertyMask_bDisableKuroISMOcclusionCulling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableKuroISMOcclusionCulling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableKuroISMOcclusionCulling) & ~__PropertyMask_bDisableKuroISMOcclusionCulling) | (value ? __PropertyMask_bDisableKuroISMOcclusionCulling : 0));
		}
	}

	public unsafe bool bISMScreenSizeUseBoundsCenter
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bISMScreenSizeUseBoundsCenter) & __PropertyMask_bISMScreenSizeUseBoundsCenter) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bISMScreenSizeUseBoundsCenter) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bISMScreenSizeUseBoundsCenter) & ~__PropertyMask_bISMScreenSizeUseBoundsCenter) | (value ? __PropertyMask_bISMScreenSizeUseBoundsCenter : 0));
		}
	}

	public unsafe bool bCastShadowInCinematicQuality
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowInCinematicQuality) & __PropertyMask_bCastShadowInCinematicQuality) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowInCinematicQuality) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowInCinematicQuality) & ~__PropertyMask_bCastShadowInCinematicQuality) | (value ? __PropertyMask_bCastShadowInCinematicQuality : 0));
		}
	}

	public unsafe int NumCustomDataFloats
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumCustomDataFloats);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumCustomDataFloats) = value;
		}
	}

	public TArray<float> PerInstanceSMCustomData
	{
		get
		{
			FastCheckIsValid();
			return _PerInstanceSMCustomData ?? (_PerInstanceSMCustomData = new TArray<float>(NativePtr + __PropertyOffset_PerInstanceSMCustomData, this));
		}
		set
		{
			PerInstanceSMCustomData.CopyAssign(value);
		}
	}

	public unsafe int InstancingRandomSeed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_InstancingRandomSeed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_InstancingRandomSeed) = value;
		}
	}

	public unsafe int InstanceStartCullDistance
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_InstanceStartCullDistance);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_InstanceStartCullDistance) = value;
		}
	}

	public unsafe int InstanceEndCullDistance
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_InstanceEndCullDistance);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_InstanceEndCullDistance) = value;
		}
	}

	public TArray<int> InstanceReorderTable
	{
		get
		{
			FastCheckIsValid();
			return _InstanceReorderTable ?? (_InstanceReorderTable = new TArray<int>(NativePtr + __PropertyOffset_InstanceReorderTable, this));
		}
		set
		{
			InstanceReorderTable.CopyAssign(value);
		}
	}

	public TArray<int> InstanceReorderTableLOD
	{
		get
		{
			FastCheckIsValid();
			return _InstanceReorderTableLOD ?? (_InstanceReorderTableLOD = new TArray<int>(NativePtr + __PropertyOffset_InstanceReorderTableLOD, this));
		}
		set
		{
			InstanceReorderTableLOD.CopyAssign(value);
		}
	}

	public unsafe int NumPendingLightmaps
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumPendingLightmaps);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumPendingLightmaps) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UInstancedStaticMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UInstancedStaticMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool UpdateInstanceTransform(int InstanceIndex, in FTransform NewInstanceTransform, bool bWorldSpace = false, bool bMarkRenderStateDirty = false, bool bTeleport = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewInstanceTransform;
		return __UpdateInstanceTransform_Internal(NativePtr, InstanceIndex, in reference, bWorldSpace, bMarkRenderStateDirty, bTeleport);
	}

	public bool SetCustomDataValueCustomBufferOnly(int InstanceIndex, int CustomDataIndex, float CustomDataValue, bool bMarkRenderStateDirty = false)
	{
		return __SetCustomDataValueCustomBufferOnly_Internal(NativePtr, InstanceIndex, CustomDataIndex, CustomDataValue, bMarkRenderStateDirty);
	}

	public bool SetCustomDataValue(int InstanceIndex, int CustomDataIndex, float CustomDataValue, bool bMarkRenderStateDirty = false)
	{
		return __SetCustomDataValue_Internal(NativePtr, InstanceIndex, CustomDataIndex, CustomDataValue, bMarkRenderStateDirty);
	}

	public void SetCullDistances(int StartCullDistance, int EndCullDistance)
	{
		__SetCullDistances_Internal(NativePtr, StartCullDistance, EndCullDistance);
	}

	public bool RemoveInstance(int InstanceIndex)
	{
		return __RemoveInstance_Internal(NativePtr, InstanceIndex);
	}

	public int GetISMNumCustomDataFloats()
	{
		return __GetISMNumCustomDataFloats_Internal(NativePtr);
	}

	public unsafe bool GetInstanceTransform(int InstanceIndex, ref FTransform OutInstanceTransform, bool bWorldSpace = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = OutInstanceTransform;
		bool result = __GetInstanceTransform_Internal(NativePtr, InstanceIndex, ref reference, bWorldSpace);
		OutInstanceTransform = reference;
		return result;
	}

	public TArray<int> GetInstancesOverlappingSphere(in FVector Center, float Radius, bool bSphereInWorldSpace = true)
	{
		return new TArray<int>(__GetInstancesOverlappingSphere_Internal(NativePtr, in Center, Radius, bSphereInWorldSpace), null);
	}

	public TArray<int> GetInstancesOverlappingBox(in FBox Box, bool bBoxInWorldSpace = true)
	{
		return new TArray<int>(__GetInstancesOverlappingBox_Internal(NativePtr, in Box, bBoxInWorldSpace), null);
	}

	public float GetInstancePerInstanceSMCustomData(int DataIndex)
	{
		return __GetInstancePerInstanceSMCustomData_Internal(NativePtr, DataIndex);
	}

	public int GetInstanceCount()
	{
		return __GetInstanceCount_Internal(NativePtr);
	}

	public void FillRandomValue(float InBaseRandomValue, float InRandomValue, bool bMarkRenderStateDirty = true)
	{
		__FillRandomValue_Internal(NativePtr, InBaseRandomValue, InRandomValue, bMarkRenderStateDirty);
	}

	public void ClearInstances()
	{
		__ClearInstances_Internal(NativePtr);
	}

	public bool BatchUpdateInstancesTransforms(int StartInstanceIndex, in TArray<FTransform>? NewInstancesTransforms, bool bWorldSpace = false, bool bMarkRenderStateDirty = false, bool bTeleport = false)
	{
		return __BatchUpdateInstancesTransforms_Internal(NativePtr, StartInstanceIndex, (NewInstancesTransforms ?? new TArray<FTransform>()).NativePtr, bWorldSpace, bMarkRenderStateDirty, bTeleport);
	}

	public unsafe bool BatchUpdateInstancesTransform(int StartInstanceIndex, int NumInstances, in FTransform NewInstancesTransform, bool bWorldSpace = false, bool bMarkRenderStateDirty = false, bool bTeleport = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = NewInstancesTransform;
		return __BatchUpdateInstancesTransform_Internal(NativePtr, StartInstanceIndex, NumInstances, in reference, bWorldSpace, bMarkRenderStateDirty, bTeleport);
	}

	public void AddZeroToPerInstanceSMCustomData(int CustomDataNum, int Count)
	{
		__AddZeroToPerInstanceSMCustomData_Internal(NativePtr, CustomDataNum, Count);
	}

	public unsafe int AddInstanceWorldSpace(in FTransform WorldTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = WorldTransform;
		return __AddInstanceWorldSpace_Internal(NativePtr, in reference);
	}

	public TArray<int> AddInstances(in TArray<FTransform>? InstanceTransforms, bool bShouldReturnIndices, bool bWorldSpace = false)
	{
		return new TArray<int>(__AddInstances_Internal(NativePtr, (InstanceTransforms ?? new TArray<FTransform>()).NativePtr, bShouldReturnIndices, bWorldSpace), null);
	}

	public unsafe int AddInstance(in FTransform InstanceTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InstanceTransform;
		return __AddInstance_Internal(NativePtr, in reference);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdateInstanceTransform_Internal(nint @this, int InstanceIndex, in FTransform NewInstanceTransform, bool bWorldSpace, bool bMarkRenderStateDirty, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCustomDataValueCustomBufferOnly_Internal(nint @this, int InstanceIndex, int CustomDataIndex, float CustomDataValue, bool bMarkRenderStateDirty);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetCustomDataValue_Internal(nint @this, int InstanceIndex, int CustomDataIndex, float CustomDataValue, bool bMarkRenderStateDirty);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCullDistances_Internal(nint @this, int StartCullDistance, int EndCullDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveInstance_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetISMNumCustomDataFloats_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInstanceTransform_Internal(nint @this, int InstanceIndex, ref FTransform OutInstanceTransform, bool bWorldSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstancesOverlappingSphere_Internal(nint @this, in FVector Center, float Radius, bool bSphereInWorldSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetInstancesOverlappingBox_Internal(nint @this, in FBox Box, bool bBoxInWorldSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstancePerInstanceSMCustomData_Internal(nint @this, int DataIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetInstanceCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FillRandomValue_Internal(nint @this, float InBaseRandomValue, float InRandomValue, bool bMarkRenderStateDirty);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearInstances_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BatchUpdateInstancesTransforms_Internal(nint @this, int StartInstanceIndex, nint NewInstancesTransforms, bool bWorldSpace, bool bMarkRenderStateDirty, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BatchUpdateInstancesTransform_Internal(nint @this, int StartInstanceIndex, int NumInstances, in FTransform NewInstancesTransform, bool bWorldSpace, bool bMarkRenderStateDirty, bool bTeleport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddZeroToPerInstanceSMCustomData_Internal(nint @this, int CustomDataNum, int Count);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddInstanceWorldSpace_Internal(nint @this, in FTransform WorldTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __AddInstances_Internal(nint @this, nint InstanceTransforms, bool bShouldReturnIndices, bool bWorldSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddInstance_Internal(nint @this, in FTransform InstanceTransform);

	static UInstancedStaticMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.InstancedStaticMeshComponent");
	}

	protected UInstancedStaticMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
