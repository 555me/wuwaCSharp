#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BakedBoneMeshComponent")]
[UnrealStructLayout(1888, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1888)]
public class UBakedBoneMeshComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BakedBoneMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bTransientInstanceData;

	internal static int __PropertyOffset_bEnableNoiseAnimStartTime;

	internal static int __PropertyOffset_bEnableFrameInterpolation;

	internal static int __PropertyOffset_bEnableBatcher;

	internal static int __PropertyOffset_bEnableAnimControl;

	internal static int __PropertyOffset_bEnableTransitionBlend;

	internal static int __PropertyOffset_bEnableMorphBlend;

	internal static int __PropertyOffset_bRenderExtraMaterials;

	internal static int __PropertyOffset_Debugtime;

	internal static int __PropertyOffset_CrossFadeTimeTest;

	internal static int __PropertyOffset_AnimArrayIndexTest;

	internal static int __PropertyOffset_InstanceScale;

	internal static int __PropertyOffset_CustomBounds;

	internal static int __PropertyOffset_SpecifiedUsedMaterialIndices;

	private TArray<int>? _SpecifiedUsedMaterialIndices;

	public unsafe bool bTransientInstanceData
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bTransientInstanceData);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bTransientInstanceData) = value;
		}
	}

	public unsafe bool bEnableNoiseAnimStartTime
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableNoiseAnimStartTime);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableNoiseAnimStartTime) = value;
		}
	}

	public unsafe bool bEnableFrameInterpolation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableFrameInterpolation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableFrameInterpolation) = value;
		}
	}

	public unsafe bool bEnableBatcher
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableBatcher);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableBatcher) = value;
		}
	}

	public unsafe bool bEnableAnimControl
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableAnimControl);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableAnimControl) = value;
		}
	}

	public unsafe bool bEnableTransitionBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableTransitionBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableTransitionBlend) = value;
		}
	}

	public unsafe bool bEnableMorphBlend
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableMorphBlend);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableMorphBlend) = value;
		}
	}

	public unsafe bool bRenderExtraMaterials
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRenderExtraMaterials);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRenderExtraMaterials) = value;
		}
	}

	public unsafe float Debugtime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Debugtime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Debugtime) = value;
		}
	}

	public unsafe float CrossFadeTimeTest
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CrossFadeTimeTest);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CrossFadeTimeTest) = value;
		}
	}

	public unsafe int AnimArrayIndexTest
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AnimArrayIndexTest);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AnimArrayIndexTest) = value;
		}
	}

	public unsafe float InstanceScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InstanceScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InstanceScale) = value;
		}
	}

	public unsafe FBoxSphereBounds CustomBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CustomBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CustomBounds) = value;
		}
	}

	public TArray<int> SpecifiedUsedMaterialIndices
	{
		get
		{
			FastCheckIsValid();
			return _SpecifiedUsedMaterialIndices ?? (_SpecifiedUsedMaterialIndices = new TArray<int>(NativePtr + __PropertyOffset_SpecifiedUsedMaterialIndices, this));
		}
		set
		{
			SpecifiedUsedMaterialIndices.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBakedBoneMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBakedBoneMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateInstanceTransforms(in TArray<int>? InstanceIndices, in TArray<FTransform>? InTransforms)
	{
		__UpdateInstanceTransforms_Internal(NativePtr, (InstanceIndices ?? new TArray<int>()).NativePtr, (InTransforms ?? new TArray<FTransform>()).NativePtr);
	}

	public unsafe void UpdateInstanceTransform(int InstanceIndex, in FTransform InTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InTransform;
		__UpdateInstanceTransform_Internal(NativePtr, InstanceIndex, in reference);
	}

	public void UpdateInstanceNoiseTexIndex(int InstanceIndex, int InNoiseTexIndex)
	{
		__UpdateInstanceNoiseTexIndex_Internal(NativePtr, InstanceIndex, InNoiseTexIndex);
	}

	public void UpdateInstanceCustomData(int InstanceIndex, in TArray<float>? InCustomData)
	{
		__UpdateInstanceCustomData_Internal(NativePtr, InstanceIndex, (InCustomData ?? new TArray<float>()).NativePtr);
	}

	public void UpdateInstanceAnimTexIndex(int InstanceIndex, int InAnimTexIndex, float StartTime = 0f, float CrossFadeTime = 0f, bool ForceUpdate = false, bool Loop = true)
	{
		__UpdateInstanceAnimTexIndex_Internal(NativePtr, InstanceIndex, InAnimTexIndex, StartTime, CrossFadeTime, ForceUpdate, Loop);
	}

	public void UpdateGroupCustomData(int InGroupIndex, in TArray<float>? InCustomData)
	{
		__UpdateGroupCustomData_Internal(NativePtr, InGroupIndex, (InCustomData ?? new TArray<float>()).NativePtr);
	}

	public bool ShouldRenderUsingBatcher()
	{
		return __ShouldRenderUsingBatcher_Internal(NativePtr);
	}

	public void SetSubSkeletalMeshesToInstanceGroup(int Index, in TArray<USkeletalMesh>? InSkeletalMeshes)
	{
		__SetSubSkeletalMeshesToInstanceGroup_Internal(NativePtr, Index, (InSkeletalMeshes ?? new TArray<USkeletalMesh>()).NativePtr);
	}

	public void SetPlayRateToInstanceGroup(int Index, float InPlayRate)
	{
		__SetPlayRateToInstanceGroup_Internal(NativePtr, Index, InPlayRate);
	}

	public void SetPlayRateToInstance(int Index, float InPlayRate)
	{
		__SetPlayRateToInstance_Internal(NativePtr, Index, InPlayRate);
	}

	public void SetMainSkeletalMeshToInstanceGroup(int Index, USkeletalMesh? InSkeletalMesh)
	{
		__SetMainSkeletalMeshToInstanceGroup_Internal(NativePtr, Index, InSkeletalMesh?.NativePtr ?? IntPtr.Zero);
	}

	public void SetCustomBounds(in FBoxSphereBounds InBounds)
	{
		__SetCustomBounds_Internal(NativePtr, in InBounds);
	}

	public void ResumeInstanceAnim(int InstanceIndex)
	{
		__ResumeInstanceAnim_Internal(NativePtr, InstanceIndex);
	}

	public void ResetInstanceGroups(int InNum, bool bForcedInitRenderData = false)
	{
		__ResetInstanceGroups_Internal(NativePtr, InNum, bForcedInitRenderData);
	}

	public bool RemoveInstance(int InstanceIndex)
	{
		return __RemoveInstance_Internal(NativePtr, InstanceIndex);
	}

	public void RefreshRenderState()
	{
		__RefreshRenderState_Internal(NativePtr);
	}

	public void PlayMontage(int InstanceIndex, int InAnimTexIndex, FName SectionName, float CrossFadeTime = 0f, bool Loop = true)
	{
		__PlayMontage_Internal(NativePtr, InstanceIndex, InAnimTexIndex, SectionName, CrossFadeTime, Loop);
	}

	public void PlayAnimOrMontage(int InstanceIndex, int InAnimTexIndex, float StartTime = 0f, float CrossFadeTime = 0f, bool Loop = true)
	{
		__PlayAnimOrMontage_Internal(NativePtr, InstanceIndex, InAnimTexIndex, StartTime, CrossFadeTime, Loop);
	}

	public void PlayAnim()
	{
		__PlayAnim_Internal(NativePtr);
	}

	public void PauseInstanceAnim(int InstanceIndex)
	{
		__PauseInstanceAnim_Internal(NativePtr, InstanceIndex);
	}

	public bool IsValidInstanceIndex(int InstanceIndex)
	{
		return __IsValidInstanceIndex_Internal(NativePtr, InstanceIndex);
	}

	public bool IsMontage(int InAnimIndex, int GroupId = 0)
	{
		return __IsMontage_Internal(NativePtr, InAnimIndex, GroupId);
	}

	public int GetNumInstances(int InGroupIndex = -1)
	{
		return __GetNumInstances_Internal(NativePtr, InGroupIndex);
	}

	public int GetInstanceGroupId(int InstanceId)
	{
		return __GetInstanceGroupId_Internal(NativePtr, InstanceId);
	}

	public float GetInstanceCurPlayTime(int InInstanceIndex)
	{
		return __GetInstanceCurPlayTime_Internal(NativePtr, InInstanceIndex);
	}

	public float GetAnimTotalTime(int InAnimIndex, int GroupId = 0)
	{
		return __GetAnimTotalTime_Internal(NativePtr, InAnimIndex, GroupId);
	}

	public void EmptyInstanceIndexInfos()
	{
		__EmptyInstanceIndexInfos_Internal(NativePtr);
	}

	public int DefaultAddInstance(int InGroupIndex = 0)
	{
		return __DefaultAddInstance_Internal(NativePtr, InGroupIndex);
	}

	public void ClearInstanceData()
	{
		__ClearInstanceData_Internal(NativePtr);
	}

	public bool ChangeMaterialIndex(int InGroupIndex, int InMaterialIndex)
	{
		return __ChangeMaterialIndex_Internal(NativePtr, InGroupIndex, InMaterialIndex);
	}

	public int AddSubSkeletalMeshToInstanceGroup(int Index, USkeletalMesh? InSubMesh)
	{
		return __AddSubSkeletalMeshToInstanceGroup_Internal(NativePtr, Index, InSubMesh?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe bool AddSubMeshSocketToInstanceGroup(int Index, USkeletalMesh? InSubMesh, in FName InSocketName, in FTransform InSocketTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InSocketTransform;
		fixed (FName* ptr = &InSocketName)
		{
			void* ptr2 = ptr;
			return __AddSubMeshSocketToInstanceGroup_Internal(NativePtr, Index, InSubMesh?.NativePtr ?? IntPtr.Zero, in InSocketName, in reference);
		}
	}

	public unsafe void AddInstanceTransformToInstanceGroup(int InGroupIndex, in FTransform InTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InTransform;
		__AddInstanceTransformToInstanceGroup_Internal(NativePtr, InGroupIndex, in reference);
	}

	public bool AddInstanceIndexInfo(int InGroupIndex, int InSubIndex)
	{
		return __AddInstanceIndexInfo_Internal(NativePtr, InGroupIndex, InSubIndex);
	}

	public unsafe int AddInstance(int InGroupIndex, int InAnimIndex, in FTransform InTransform)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = InTransform;
		return __AddInstance_Internal(NativePtr, InGroupIndex, InAnimIndex, in reference);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateInstanceTransforms_Internal(nint @this, nint InstanceIndices, nint InTransforms);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateInstanceTransform_Internal(nint @this, int InstanceIndex, in FTransform InTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateInstanceNoiseTexIndex_Internal(nint @this, int InstanceIndex, int InNoiseTexIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateInstanceCustomData_Internal(nint @this, int InstanceIndex, nint InCustomData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateInstanceAnimTexIndex_Internal(nint @this, int InstanceIndex, int InAnimTexIndex, float StartTime, float CrossFadeTime, bool ForceUpdate, bool Loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateGroupCustomData_Internal(nint @this, int InGroupIndex, nint InCustomData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldRenderUsingBatcher_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSubSkeletalMeshesToInstanceGroup_Internal(nint @this, int Index, nint InSkeletalMeshes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRateToInstanceGroup_Internal(nint @this, int Index, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRateToInstance_Internal(nint @this, int Index, float InPlayRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMainSkeletalMeshToInstanceGroup_Internal(nint @this, int Index, nint InSkeletalMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomBounds_Internal(nint @this, in FBoxSphereBounds InBounds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeInstanceAnim_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetInstanceGroups_Internal(nint @this, int InNum, bool bForcedInitRenderData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveInstance_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshRenderState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayMontage_Internal(nint @this, int InstanceIndex, int InAnimTexIndex, FName SectionName, float CrossFadeTime, bool Loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAnimOrMontage_Internal(nint @this, int InstanceIndex, int InAnimTexIndex, float StartTime, float CrossFadeTime, bool Loop);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayAnim_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseInstanceAnim_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsValidInstanceIndex_Internal(nint @this, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMontage_Internal(nint @this, int InAnimIndex, int GroupId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumInstances_Internal(nint @this, int InGroupIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetInstanceGroupId_Internal(nint @this, int InstanceId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInstanceCurPlayTime_Internal(nint @this, int InInstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAnimTotalTime_Internal(nint @this, int InAnimIndex, int GroupId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EmptyInstanceIndexInfos_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __DefaultAddInstance_Internal(nint @this, int InGroupIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearInstanceData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ChangeMaterialIndex_Internal(nint @this, int InGroupIndex, int InMaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddSubSkeletalMeshToInstanceGroup_Internal(nint @this, int Index, nint InSubMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddSubMeshSocketToInstanceGroup_Internal(nint @this, int Index, nint InSubMesh, in FName InSocketName, in FTransform InSocketTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInstanceTransformToInstanceGroup_Internal(nint @this, int InGroupIndex, in FTransform InTransform);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddInstanceIndexInfo_Internal(nint @this, int InGroupIndex, int InSubIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddInstance_Internal(nint @this, int InGroupIndex, int InAnimIndex, in FTransform InTransform);

	static UBakedBoneMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BakedBoneMeshComponent");
	}

	protected UBakedBoneMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
