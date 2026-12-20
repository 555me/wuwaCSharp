#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkinnedMeshComponent")]
[UnrealStructLayout(2704, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2704)]
public abstract class USkinnedMeshComponent : UMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SkinnedMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkeletalMesh;

	internal static int __PropertyOffset_ExtraMaterialInfos;

	private TArray<FExtraMaterialInfo>? _ExtraMaterialInfos;

	internal static int __PropertyOffset_MasterPoseComponent;

	internal static int __PropertyOffset_SkinCacheUsage;

	private TArray<ESkinCacheUsage>? _SkinCacheUsage;

	internal static int __PropertyOffset_VertexOffsetUsage;

	private TArray<FVertexOffsetUsage>? _VertexOffsetUsage;

	internal static int __PropertyOffset_ComponentSpaceMatricesWithShears;

	private TArray<FMatrix>? _ComponentSpaceMatricesWithShears;

	internal static int __PropertyOffset_PreviousComponentSpaceMatricesWithShears;

	private TArray<FMatrix>? _PreviousComponentSpaceMatricesWithShears;

	internal static int __PropertyOffset_PhysicsAssetOverride;

	internal static int __PropertyOffset_ForcedLodModel;

	internal static int __PropertyOffset_MinLodModel;

	internal static int __PropertyOffset_bOverrideMinLod;

	internal static byte __PropertyMask_bOverrideMinLod;

	internal static int __PropertyOffset_MaxLodModel;

	internal static int __PropertyOffset_bOverrideMaxLod;

	internal static byte __PropertyMask_bOverrideMaxLod;

	internal static int __PropertyOffset_bEnableMaxLod;

	internal static byte __PropertyMask_bEnableMaxLod;

	internal static int __PropertyOffset_StreamingDistanceMultiplier;

	internal static int __PropertyOffset_LODTextComponent;

	internal static int __PropertyOffset_DistanceTextComponent;

	internal static int __PropertyOffset_LODInfo;

	private TArray<FSkelMeshComponentLODInfo>? _LODInfo;

	internal static int __PropertyOffset_VisibilityBasedAnimTickOption;

	internal static int __PropertyOffset_bAllowBoneVisibilityStatesDifferentWithMaster;

	internal static int __PropertyOffset_bRequireHiddenBonesCalculation;

	internal static int __PropertyOffset_bUseBoundsFromMasterPoseComponent;

	internal static byte __PropertyMask_bUseBoundsFromMasterPoseComponent;

	internal static int __PropertyOffset_bForceWireframe;

	internal static byte __PropertyMask_bForceWireframe;

	internal static int __PropertyOffset_bDisplayBones_DEPRECATED;

	internal static byte __PropertyMask_bDisplayBones_DEPRECATED;

	internal static int __PropertyOffset_bDisableMorphTarget;

	internal static byte __PropertyMask_bDisableMorphTarget;

	internal static int __PropertyOffset_bHideSkin;

	internal static byte __PropertyMask_bHideSkin;

	internal static int __PropertyOffset_bPerBoneMotionBlur;

	internal static byte __PropertyMask_bPerBoneMotionBlur;

	internal static int __PropertyOffset_bComponentUseFixedSkelBounds;

	internal static byte __PropertyMask_bComponentUseFixedSkelBounds;

	internal static int __PropertyOffset_bConsiderAllBodiesForBounds;

	internal static byte __PropertyMask_bConsiderAllBodiesForBounds;

	internal static int __PropertyOffset_bSyncAttachParentLOD;

	internal static byte __PropertyMask_bSyncAttachParentLOD;

	internal static int __PropertyOffset_bResetMorphTargetsWhenSetSkeletalMesh;

	internal static int __PropertyOffset_bCanHighlightSelectedSections;

	internal static byte __PropertyMask_bCanHighlightSelectedSections;

	internal static int __PropertyOffset_bRecentlyRendered;

	internal static byte __PropertyMask_bRecentlyRendered;

	internal static int __PropertyOffset_bForceTickThisFrame;

	internal static byte __PropertyMask_bForceTickThisFrame;

	internal static int __PropertyOffset_bCastCapsuleDirectShadow;

	internal static byte __PropertyMask_bCastCapsuleDirectShadow;

	internal static int __PropertyOffset_bCastCapsuleIndirectShadow;

	internal static byte __PropertyMask_bCastCapsuleIndirectShadow;

	internal static int __PropertyOffset_bCPUSkinning;

	internal static byte __PropertyMask_bCPUSkinning;

	internal static int __PropertyOffset_bEnableUpdateRateOptimizations;

	internal static byte __PropertyMask_bEnableUpdateRateOptimizations;

	internal static int __PropertyOffset_bDisplayDebugUpdateRateOptimizations;

	internal static byte __PropertyMask_bDisplayDebugUpdateRateOptimizations;

	internal static int __PropertyOffset_bRenderStatic;

	internal static byte __PropertyMask_bRenderStatic;

	internal static int __PropertyOffset_bIgnoreMasterPoseComponentLOD;

	internal static byte __PropertyMask_bIgnoreMasterPoseComponentLOD;

	internal static int __PropertyOffset_bCachedLocalBoundsUpToDate;

	internal static byte __PropertyMask_bCachedLocalBoundsUpToDate;

	internal static int __PropertyOffset_bForceMeshObjectUpdate;

	internal static byte __PropertyMask_bForceMeshObjectUpdate;

	internal static int __PropertyOffset_CapsuleIndirectShadowMinVisibility;

	internal static int __PropertyOffset_ComponentLODBias;

	internal static int __PropertyOffset_bEnableGlobalLODBias;

	internal static byte __PropertyMask_bEnableGlobalLODBias;

	internal static int __PropertyOffset_CachedWorldSpaceBounds;

	internal static int __PropertyOffset_CachedWorldToLocalTransform;

	public unsafe USkeletalMesh? SkeletalMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_SkeletalMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletalMesh), value);
		}
	}

	public TArray<FExtraMaterialInfo> ExtraMaterialInfos
	{
		get
		{
			FastCheckIsValid();
			return _ExtraMaterialInfos ?? (_ExtraMaterialInfos = new TArray<FExtraMaterialInfo>(NativePtr + __PropertyOffset_ExtraMaterialInfos, this));
		}
		set
		{
			ExtraMaterialInfos.CopyAssign(value);
		}
	}

	public unsafe TWeakObjectPtr<USkinnedMeshComponent> MasterPoseComponent
	{
		get
		{
			return *(TWeakObjectPtr<USkinnedMeshComponent>*)(NativePtr + __PropertyOffset_MasterPoseComponent);
		}
		set
		{
			*(TWeakObjectPtr<USkinnedMeshComponent>*)(NativePtr + __PropertyOffset_MasterPoseComponent) = value;
		}
	}

	public TArray<ESkinCacheUsage> SkinCacheUsage
	{
		get
		{
			FastCheckIsValid();
			return _SkinCacheUsage ?? (_SkinCacheUsage = new TArray<ESkinCacheUsage>(NativePtr + __PropertyOffset_SkinCacheUsage, this));
		}
		set
		{
			SkinCacheUsage.CopyAssign(value);
		}
	}

	public TArray<FVertexOffsetUsage> VertexOffsetUsage
	{
		get
		{
			FastCheckIsValid();
			return _VertexOffsetUsage ?? (_VertexOffsetUsage = new TArray<FVertexOffsetUsage>(NativePtr + __PropertyOffset_VertexOffsetUsage, this));
		}
		set
		{
			VertexOffsetUsage.CopyAssign(value);
		}
	}

	public TArray<FMatrix> ComponentSpaceMatricesWithShears
	{
		get
		{
			FastCheckIsValid();
			return _ComponentSpaceMatricesWithShears ?? (_ComponentSpaceMatricesWithShears = new TArray<FMatrix>(NativePtr + __PropertyOffset_ComponentSpaceMatricesWithShears, this));
		}
		set
		{
			ComponentSpaceMatricesWithShears.CopyAssign(value);
		}
	}

	public TArray<FMatrix> PreviousComponentSpaceMatricesWithShears
	{
		get
		{
			FastCheckIsValid();
			return _PreviousComponentSpaceMatricesWithShears ?? (_PreviousComponentSpaceMatricesWithShears = new TArray<FMatrix>(NativePtr + __PropertyOffset_PreviousComponentSpaceMatricesWithShears, this));
		}
		set
		{
			PreviousComponentSpaceMatricesWithShears.CopyAssign(value);
		}
	}

	public unsafe UPhysicsAsset? PhysicsAssetOverride
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicsAsset>((void**)(NativePtr + __PropertyOffset_PhysicsAssetOverride));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysicsAssetOverride), value);
		}
	}

	public unsafe int ForcedLodModel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ForcedLodModel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ForcedLodModel) = value;
		}
	}

	public unsafe int MinLodModel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinLodModel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinLodModel) = value;
		}
	}

	public unsafe bool bOverrideMinLod
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMinLod) & __PropertyMask_bOverrideMinLod) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMinLod) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMinLod) & ~__PropertyMask_bOverrideMinLod) | (value ? __PropertyMask_bOverrideMinLod : 0));
		}
	}

	public unsafe int MaxLodModel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxLodModel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxLodModel) = value;
		}
	}

	public unsafe bool bOverrideMaxLod
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxLod) & __PropertyMask_bOverrideMaxLod) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideMaxLod) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideMaxLod) & ~__PropertyMask_bOverrideMaxLod) | (value ? __PropertyMask_bOverrideMaxLod : 0));
		}
	}

	public unsafe bool bEnableMaxLod
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableMaxLod) & __PropertyMask_bEnableMaxLod) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableMaxLod) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableMaxLod) & ~__PropertyMask_bEnableMaxLod) | (value ? __PropertyMask_bEnableMaxLod : 0));
		}
	}

	public unsafe float StreamingDistanceMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StreamingDistanceMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StreamingDistanceMultiplier) = value;
		}
	}

	public unsafe UTextRenderComponent? LODTextComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextRenderComponent>((void**)(NativePtr + __PropertyOffset_LODTextComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LODTextComponent), value);
		}
	}

	public unsafe UTextRenderComponent? DistanceTextComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextRenderComponent>((void**)(NativePtr + __PropertyOffset_DistanceTextComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DistanceTextComponent), value);
		}
	}

	public TArray<FSkelMeshComponentLODInfo> LODInfo
	{
		get
		{
			FastCheckIsValid();
			return _LODInfo ?? (_LODInfo = new TArray<FSkelMeshComponentLODInfo>(NativePtr + __PropertyOffset_LODInfo, this));
		}
		set
		{
			LODInfo.CopyAssign(value);
		}
	}

	public unsafe EVisibilityBasedAnimTickOption VisibilityBasedAnimTickOption
	{
		get
		{
			return *(EVisibilityBasedAnimTickOption*)(NativePtr + __PropertyOffset_VisibilityBasedAnimTickOption);
		}
		set
		{
			*(EVisibilityBasedAnimTickOption*)(NativePtr + __PropertyOffset_VisibilityBasedAnimTickOption) = value;
		}
	}

	public unsafe bool bAllowBoneVisibilityStatesDifferentWithMaster
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowBoneVisibilityStatesDifferentWithMaster);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowBoneVisibilityStatesDifferentWithMaster) = value;
		}
	}

	public unsafe bool bRequireHiddenBonesCalculation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRequireHiddenBonesCalculation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRequireHiddenBonesCalculation) = value;
		}
	}

	public unsafe bool bUseBoundsFromMasterPoseComponent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseBoundsFromMasterPoseComponent) & __PropertyMask_bUseBoundsFromMasterPoseComponent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseBoundsFromMasterPoseComponent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseBoundsFromMasterPoseComponent) & ~__PropertyMask_bUseBoundsFromMasterPoseComponent) | (value ? __PropertyMask_bUseBoundsFromMasterPoseComponent : 0));
		}
	}

	public unsafe bool bForceWireframe
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceWireframe) & __PropertyMask_bForceWireframe) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceWireframe) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceWireframe) & ~__PropertyMask_bForceWireframe) | (value ? __PropertyMask_bForceWireframe : 0));
		}
	}

	public unsafe bool bDisplayBones_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisplayBones_DEPRECATED) & __PropertyMask_bDisplayBones_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisplayBones_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisplayBones_DEPRECATED) & ~__PropertyMask_bDisplayBones_DEPRECATED) | (value ? __PropertyMask_bDisplayBones_DEPRECATED : 0));
		}
	}

	public unsafe bool bDisableMorphTarget
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableMorphTarget) & __PropertyMask_bDisableMorphTarget) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableMorphTarget) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableMorphTarget) & ~__PropertyMask_bDisableMorphTarget) | (value ? __PropertyMask_bDisableMorphTarget : 0));
		}
	}

	public unsafe bool bHideSkin
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHideSkin) & __PropertyMask_bHideSkin) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHideSkin) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHideSkin) & ~__PropertyMask_bHideSkin) | (value ? __PropertyMask_bHideSkin : 0));
		}
	}

	public unsafe bool bPerBoneMotionBlur
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPerBoneMotionBlur) & __PropertyMask_bPerBoneMotionBlur) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPerBoneMotionBlur) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPerBoneMotionBlur) & ~__PropertyMask_bPerBoneMotionBlur) | (value ? __PropertyMask_bPerBoneMotionBlur : 0));
		}
	}

	public unsafe bool bComponentUseFixedSkelBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bComponentUseFixedSkelBounds) & __PropertyMask_bComponentUseFixedSkelBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bComponentUseFixedSkelBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bComponentUseFixedSkelBounds) & ~__PropertyMask_bComponentUseFixedSkelBounds) | (value ? __PropertyMask_bComponentUseFixedSkelBounds : 0));
		}
	}

	public unsafe bool bConsiderAllBodiesForBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConsiderAllBodiesForBounds) & __PropertyMask_bConsiderAllBodiesForBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConsiderAllBodiesForBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConsiderAllBodiesForBounds) & ~__PropertyMask_bConsiderAllBodiesForBounds) | (value ? __PropertyMask_bConsiderAllBodiesForBounds : 0));
		}
	}

	public unsafe bool bSyncAttachParentLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSyncAttachParentLOD) & __PropertyMask_bSyncAttachParentLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSyncAttachParentLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSyncAttachParentLOD) & ~__PropertyMask_bSyncAttachParentLOD) | (value ? __PropertyMask_bSyncAttachParentLOD : 0));
		}
	}

	public unsafe bool bResetMorphTargetsWhenSetSkeletalMesh
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResetMorphTargetsWhenSetSkeletalMesh);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResetMorphTargetsWhenSetSkeletalMesh) = value;
		}
	}

	public unsafe bool bCanHighlightSelectedSections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanHighlightSelectedSections) & __PropertyMask_bCanHighlightSelectedSections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanHighlightSelectedSections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanHighlightSelectedSections) & ~__PropertyMask_bCanHighlightSelectedSections) | (value ? __PropertyMask_bCanHighlightSelectedSections : 0));
		}
	}

	public unsafe bool bRecentlyRendered
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRecentlyRendered) & __PropertyMask_bRecentlyRendered) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRecentlyRendered) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRecentlyRendered) & ~__PropertyMask_bRecentlyRendered) | (value ? __PropertyMask_bRecentlyRendered : 0));
		}
	}

	public unsafe bool bForceTickThisFrame
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceTickThisFrame) & __PropertyMask_bForceTickThisFrame) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceTickThisFrame) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceTickThisFrame) & ~__PropertyMask_bForceTickThisFrame) | (value ? __PropertyMask_bForceTickThisFrame : 0));
		}
	}

	public unsafe bool bCastCapsuleDirectShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastCapsuleDirectShadow) & __PropertyMask_bCastCapsuleDirectShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastCapsuleDirectShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastCapsuleDirectShadow) & ~__PropertyMask_bCastCapsuleDirectShadow) | (value ? __PropertyMask_bCastCapsuleDirectShadow : 0));
		}
	}

	public unsafe bool bCastCapsuleIndirectShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastCapsuleIndirectShadow) & __PropertyMask_bCastCapsuleIndirectShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastCapsuleIndirectShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastCapsuleIndirectShadow) & ~__PropertyMask_bCastCapsuleIndirectShadow) | (value ? __PropertyMask_bCastCapsuleIndirectShadow : 0));
		}
	}

	public unsafe bool bCPUSkinning
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCPUSkinning) & __PropertyMask_bCPUSkinning) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCPUSkinning) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCPUSkinning) & ~__PropertyMask_bCPUSkinning) | (value ? __PropertyMask_bCPUSkinning : 0));
		}
	}

	public unsafe bool bEnableUpdateRateOptimizations
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableUpdateRateOptimizations) & __PropertyMask_bEnableUpdateRateOptimizations) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableUpdateRateOptimizations) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableUpdateRateOptimizations) & ~__PropertyMask_bEnableUpdateRateOptimizations) | (value ? __PropertyMask_bEnableUpdateRateOptimizations : 0));
		}
	}

	public unsafe bool bDisplayDebugUpdateRateOptimizations
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisplayDebugUpdateRateOptimizations) & __PropertyMask_bDisplayDebugUpdateRateOptimizations) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisplayDebugUpdateRateOptimizations) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisplayDebugUpdateRateOptimizations) & ~__PropertyMask_bDisplayDebugUpdateRateOptimizations) | (value ? __PropertyMask_bDisplayDebugUpdateRateOptimizations : 0));
		}
	}

	public unsafe bool bRenderStatic
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderStatic) & __PropertyMask_bRenderStatic) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderStatic) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderStatic) & ~__PropertyMask_bRenderStatic) | (value ? __PropertyMask_bRenderStatic : 0));
		}
	}

	public unsafe bool bIgnoreMasterPoseComponentLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreMasterPoseComponentLOD) & __PropertyMask_bIgnoreMasterPoseComponentLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreMasterPoseComponentLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreMasterPoseComponentLOD) & ~__PropertyMask_bIgnoreMasterPoseComponentLOD) | (value ? __PropertyMask_bIgnoreMasterPoseComponentLOD : 0));
		}
	}

	public unsafe bool bCachedLocalBoundsUpToDate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCachedLocalBoundsUpToDate) & __PropertyMask_bCachedLocalBoundsUpToDate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCachedLocalBoundsUpToDate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCachedLocalBoundsUpToDate) & ~__PropertyMask_bCachedLocalBoundsUpToDate) | (value ? __PropertyMask_bCachedLocalBoundsUpToDate : 0));
		}
	}

	public unsafe bool bForceMeshObjectUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceMeshObjectUpdate) & __PropertyMask_bForceMeshObjectUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceMeshObjectUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceMeshObjectUpdate) & ~__PropertyMask_bForceMeshObjectUpdate) | (value ? __PropertyMask_bForceMeshObjectUpdate : 0));
		}
	}

	public unsafe float CapsuleIndirectShadowMinVisibility
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CapsuleIndirectShadowMinVisibility);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CapsuleIndirectShadowMinVisibility) = value;
		}
	}

	public unsafe int ComponentLODBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ComponentLODBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ComponentLODBias) = value;
		}
	}

	public unsafe bool bEnableGlobalLODBias
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableGlobalLODBias) & __PropertyMask_bEnableGlobalLODBias) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableGlobalLODBias) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableGlobalLODBias) & ~__PropertyMask_bEnableGlobalLODBias) | (value ? __PropertyMask_bEnableGlobalLODBias : 0));
		}
	}

	public unsafe FBoxSphereBounds CachedWorldSpaceBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedWorldSpaceBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_CachedWorldSpaceBounds) = value;
		}
	}

	public unsafe FMatrix CachedWorldToLocalTransform
	{
		get
		{
			return *(FMatrix*)(NativePtr + __PropertyOffset_CachedWorldToLocalTransform);
		}
		set
		{
			*(FMatrix*)(NativePtr + __PropertyOffset_CachedWorldToLocalTransform) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UnloadSkinWeightProfile(FName InProfileName)
	{
		__UnloadSkinWeightProfile_Internal(NativePtr, InProfileName);
	}

	public void UnHideBoneByName(FName BoneName)
	{
		__UnHideBoneByName_Internal(NativePtr, BoneName);
	}

	public unsafe void TransformToBoneSpace(FName BoneName, FVector InPosition, FRotator InRotation, ref FVector OutPosition, ref FRotator OutRotation)
	{
		fixed (FVector* ptr = &OutPosition)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__TransformToBoneSpace_Internal(NativePtr, BoneName, InPosition, InRotation, ref OutPosition, ref OutRotation);
			}
		}
	}

	public unsafe void TransformFromBoneSpace(FName BoneName, FVector InPosition, FRotator InRotation, ref FVector OutPosition, ref FRotator OutRotation)
	{
		fixed (FVector* ptr = &OutPosition)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__TransformFromBoneSpace_Internal(NativePtr, BoneName, InPosition, InRotation, ref OutPosition, ref OutRotation);
			}
		}
	}

	public void ShowMaterialSection(int MaterialID, int SectionIndex, bool bShow, int LODIndex)
	{
		__ShowMaterialSection_Internal(NativePtr, MaterialID, SectionIndex, bShow, LODIndex);
	}

	public void ShowAllMaterialSections(int LODIndex)
	{
		__ShowAllMaterialSections_Internal(NativePtr, LODIndex);
	}

	public void SetVertexOffsetUsage(int LODIndex, int Usage)
	{
		__SetVertexOffsetUsage_Internal(NativePtr, LODIndex, Usage);
	}

	public void SetVertexColorOverride_LinearColor(int LODIndex, in TArray<FLinearColor>? VertexColors)
	{
		__SetVertexColorOverride_LinearColor_Internal(NativePtr, LODIndex, (VertexColors ?? new TArray<FLinearColor>()).NativePtr);
	}

	public bool SetSkinWeightProfile(FName InProfileName)
	{
		return __SetSkinWeightProfile_Internal(NativePtr, InProfileName);
	}

	public void SetSkinWeightOverride(int LODIndex, in TArray<FSkelMeshSkinWeightInfo>? SkinWeights)
	{
		__SetSkinWeightOverride_Internal(NativePtr, LODIndex, (SkinWeights ?? new TArray<FSkelMeshSkinWeightInfo>()).NativePtr);
	}

	public void SetSkeletalMesh(USkeletalMesh? NewMesh, bool bReinitPose = true)
	{
		__SetSkeletalMesh_Internal(NativePtr, NewMesh?.NativePtr ?? IntPtr.Zero, bReinitPose);
	}

	public void SetRenderStatic(bool bNewValue)
	{
		__SetRenderStatic_Internal(NativePtr, bNewValue);
	}

	public void SetPreSkinningOffsets(int LODIndex, TArray<FVector>? Offsets)
	{
		__SetPreSkinningOffsets_Internal(NativePtr, LODIndex, (Offsets ?? new TArray<FVector>()).NativePtr);
	}

	public void SetPostSkinningOffsets(int LODIndex, TArray<FVector>? Offsets)
	{
		__SetPostSkinningOffsets_Internal(NativePtr, LODIndex, (Offsets ?? new TArray<FVector>()).NativePtr);
	}

	public void SetPhysicsAsset(UPhysicsAsset? NewPhysicsAsset, bool bForceReInit = false)
	{
		__SetPhysicsAsset_Internal(NativePtr, NewPhysicsAsset?.NativePtr ?? IntPtr.Zero, bForceReInit);
	}

	public void SetOverrideMaxlod(bool InOverride)
	{
		__SetOverrideMaxlod_Internal(NativePtr, InOverride);
	}

	public void SetMinLOD(int InNewMinLOD)
	{
		__SetMinLOD_Internal(NativePtr, InNewMinLOD);
	}

	public void SetMaxLOD(int InNewMaxLOD)
	{
		__SetMaxLOD_Internal(NativePtr, InNewMaxLOD);
	}

	public void SetMasterPoseComponent(USkinnedMeshComponent? NewMasterBoneComponent, bool bForceUpdate = false)
	{
		__SetMasterPoseComponent_Internal(NativePtr, NewMasterBoneComponent?.NativePtr ?? IntPtr.Zero, bForceUpdate);
	}

	public void SetLODBias(int InLODBias)
	{
		__SetLODBias_Internal(NativePtr, InLODBias);
	}

	public void SetForcedLOD(int InNewForcedLOD)
	{
		__SetForcedLOD_Internal(NativePtr, InNewForcedLOD);
	}

	public void SetEnableMaxLod(bool InEnable)
	{
		__SetEnableMaxLod_Internal(NativePtr, InEnable);
	}

	public void SetComponentLODBias(int InBias)
	{
		__SetComponentLODBias_Internal(NativePtr, InBias);
	}

	public void SetCastCapsuleIndirectShadow(bool bNewValue)
	{
		__SetCastCapsuleIndirectShadow_Internal(NativePtr, bNewValue);
	}

	public void SetCastCapsuleDirectShadow(bool bNewValue)
	{
		__SetCastCapsuleDirectShadow_Internal(NativePtr, bNewValue);
	}

	public void SetCapsuleIndirectShadowMinVisibility(float NewValue)
	{
		__SetCapsuleIndirectShadowMinVisibility_Internal(NativePtr, NewValue);
	}

	public bool SetAnimUpdateRateParameters(ref FAnimUpdateRateParameters? AnimUpdateRateParamsIn)
	{
		return __SetAnimUpdateRateParameters_Internal(NativePtr, (AnimUpdateRateParamsIn ?? new FAnimUpdateRateParameters()).NativePtr);
	}

	public bool RenderedAndNotSkipUpdate()
	{
		return __RenderedAndNotSkipUpdate_Internal(NativePtr);
	}

	public bool IsUsingSkinWeightProfile()
	{
		return __IsUsingSkinWeightProfile_Internal(NativePtr);
	}

	public bool IsMaterialSectionShown(int MaterialID, int LODIndex)
	{
		return __IsMaterialSectionShown_Internal(NativePtr, MaterialID, LODIndex);
	}

	public bool IsBoneHiddenByName(FName BoneName)
	{
		return __IsBoneHiddenByName_Internal(NativePtr, BoneName);
	}

	public void HideBoneByName(FName BoneName, EPhysBodyOp PhysBodyOption)
	{
		__HideBoneByName_Internal(NativePtr, BoneName, PhysBodyOption);
	}

	public int GetVertexOffsetUsage(int LODIndex)
	{
		return __GetVertexOffsetUsage_Internal(NativePtr, LODIndex);
	}

	public unsafe bool GetTwistAndSwingAngleOfDeltaRotationFromRefPose(FName BoneName, ref float OutTwistAngle, ref float OutSwingAngle)
	{
		fixed (float* ptr = &OutTwistAngle)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutSwingAngle)
			{
				void* ptr4 = ptr3;
				return __GetTwistAndSwingAngleOfDeltaRotationFromRefPose_Internal(NativePtr, BoneName, ref OutTwistAngle, ref OutSwingAngle);
			}
		}
	}

	public FName GetSocketBoneName(FName InSocketName)
	{
		return __GetSocketBoneName_Internal(NativePtr, InSocketName);
	}

	public FVector GetRefPosePosition(int BoneIndex)
	{
		return __GetRefPosePosition_Internal(NativePtr, BoneIndex);
	}

	public int GetPredictedLODLevel()
	{
		return __GetPredictedLODLevel_Internal(NativePtr);
	}

	public FName GetParentBone(FName BoneName)
	{
		return __GetParentBone_Internal(NativePtr, BoneName);
	}

	public int GetNumSections(int LODIndex)
	{
		return __GetNumSections_Internal(NativePtr, LODIndex);
	}

	public int GetNumLODs()
	{
		return __GetNumLODs_Internal(NativePtr);
	}

	public int GetNumBones()
	{
		return __GetNumBones_Internal(NativePtr);
	}

	public int GetMeshObjectLODLevel()
	{
		return __GetMeshObjectLODLevel_Internal(NativePtr);
	}

	public int GetForcedLOD()
	{
		return __GetForcedLOD_Internal(NativePtr);
	}

	public FTransform GetDeltaTransformFromRefPose(FName BoneName, FName BaseName = default(FName))
	{
		return __GetDeltaTransformFromRefPose_Internal(NativePtr, BoneName, BaseName);
	}

	public FName GetCurrentSkinWeightProfileName()
	{
		return __GetCurrentSkinWeightProfileName_Internal(NativePtr);
	}

	public FTransform GetBoneTransform(int BoneIndex)
	{
		return __GetBoneTransform_Internal(NativePtr, BoneIndex);
	}

	public FName GetBoneName(int BoneIndex)
	{
		return __GetBoneName_Internal(NativePtr, BoneIndex);
	}

	public int GetBoneIndex(FName BoneName)
	{
		return __GetBoneIndex_Internal(NativePtr, BoneName);
	}

	public bool GetAnimUpdateRateParameters(ref FAnimUpdateRateParameters? AnimUpdateRateParamsOut)
	{
		return __GetAnimUpdateRateParameters_Internal(NativePtr, (AnimUpdateRateParamsOut ?? new FAnimUpdateRateParameters()).NativePtr);
	}

	public unsafe FName FindClosestBone_K2(FVector TestLocation, ref FVector BoneLocation, float IgnoreScale = 0f, bool bRequirePhysicsAsset = false)
	{
		fixed (FVector* ptr = &BoneLocation)
		{
			void* ptr2 = ptr;
			return __FindClosestBone_K2_Internal(NativePtr, TestLocation, ref BoneLocation, IgnoreScale, bRequirePhysicsAsset);
		}
	}

	public unsafe void D_TransformToBoneSpace(FName BoneName, FVectorDouble InPosition, FRotator InRotation, ref FVectorDouble OutPosition, ref FRotator OutRotation)
	{
		fixed (FVectorDouble* ptr = &OutPosition)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__D_TransformToBoneSpace_Internal(NativePtr, BoneName, InPosition, InRotation, ref OutPosition, ref OutRotation);
			}
		}
	}

	public unsafe void D_TransformFromBoneSpace(FName BoneName, FVectorDouble InPosition, FRotator InRotation, ref FVectorDouble OutPosition, ref FRotator OutRotation)
	{
		fixed (FVectorDouble* ptr = &OutPosition)
		{
			void* ptr2 = ptr;
			fixed (FRotator* ptr3 = &OutRotation)
			{
				void* ptr4 = ptr3;
				__D_TransformFromBoneSpace_Internal(NativePtr, BoneName, InPosition, InRotation, ref OutPosition, ref OutRotation);
			}
		}
	}

	public void ClearVertexColorOverride(int LODIndex)
	{
		__ClearVertexColorOverride_Internal(NativePtr, LODIndex);
	}

	public void ClearSkinWeightProfile()
	{
		__ClearSkinWeightProfile_Internal(NativePtr);
	}

	public void ClearSkinWeightOverride(int LODIndex)
	{
		__ClearSkinWeightOverride_Internal(NativePtr, LODIndex);
	}

	public bool BoneIsChildOf(FName BoneName, FName ParentBoneName)
	{
		return __BoneIsChildOf_Internal(NativePtr, BoneName, ParentBoneName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnloadSkinWeightProfile_Internal(nint @this, FName InProfileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnHideBoneByName_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TransformToBoneSpace_Internal(nint @this, FName BoneName, FVector InPosition, FRotator InRotation, ref FVector OutPosition, ref FRotator OutRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TransformFromBoneSpace_Internal(nint @this, FName BoneName, FVector InPosition, FRotator InRotation, ref FVector OutPosition, ref FRotator OutRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowMaterialSection_Internal(nint @this, int MaterialID, int SectionIndex, bool bShow, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShowAllMaterialSections_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertexOffsetUsage_Internal(nint @this, int LODIndex, int Usage);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVertexColorOverride_LinearColor_Internal(nint @this, int LODIndex, nint VertexColors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetSkinWeightProfile_Internal(nint @this, FName InProfileName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkinWeightOverride_Internal(nint @this, int LODIndex, nint SkinWeights);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMesh_Internal(nint @this, nint NewMesh, bool bReinitPose);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRenderStatic_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPreSkinningOffsets_Internal(nint @this, int LODIndex, nint Offsets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPostSkinningOffsets_Internal(nint @this, int LODIndex, nint Offsets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPhysicsAsset_Internal(nint @this, nint NewPhysicsAsset, bool bForceReInit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOverrideMaxlod_Internal(nint @this, bool InOverride);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinLOD_Internal(nint @this, int InNewMinLOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxLOD_Internal(nint @this, int InNewMaxLOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMasterPoseComponent_Internal(nint @this, nint NewMasterBoneComponent, bool bForceUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLODBias_Internal(nint @this, int InLODBias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForcedLOD_Internal(nint @this, int InNewForcedLOD);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnableMaxLod_Internal(nint @this, bool InEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetComponentLODBias_Internal(nint @this, int InBias);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastCapsuleIndirectShadow_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastCapsuleDirectShadow_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCapsuleIndirectShadowMinVisibility_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetAnimUpdateRateParameters_Internal(nint @this, nint AnimUpdateRateParamsIn);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RenderedAndNotSkipUpdate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsUsingSkinWeightProfile_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMaterialSectionShown_Internal(nint @this, int MaterialID, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBoneHiddenByName_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HideBoneByName_Internal(nint @this, FName BoneName, TEnumAsByte<EPhysBodyOp> PhysBodyOption);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetVertexOffsetUsage_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetTwistAndSwingAngleOfDeltaRotationFromRefPose_Internal(nint @this, FName BoneName, ref float OutTwistAngle, ref float OutSwingAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetSocketBoneName_Internal(nint @this, FName InSocketName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRefPosePosition_Internal(nint @this, int BoneIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPredictedLODLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetParentBone_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumSections_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumLODs_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumBones_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMeshObjectLODLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetForcedLOD_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetDeltaTransformFromRefPose_Internal(nint @this, FName BoneName, FName BaseName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetCurrentSkinWeightProfileName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetBoneTransform_Internal(nint @this, int BoneIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetBoneName_Internal(nint @this, int BoneIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetBoneIndex_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAnimUpdateRateParameters_Internal(nint @this, nint AnimUpdateRateParamsOut);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __FindClosestBone_K2_Internal(nint @this, FVector TestLocation, ref FVector BoneLocation, float IgnoreScale, bool bRequirePhysicsAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_TransformToBoneSpace_Internal(nint @this, FName BoneName, FVectorDouble InPosition, FRotator InRotation, ref FVectorDouble OutPosition, ref FRotator OutRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_TransformFromBoneSpace_Internal(nint @this, FName BoneName, FVectorDouble InPosition, FRotator InRotation, ref FVectorDouble OutPosition, ref FRotator OutRotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearVertexColorOverride_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSkinWeightProfile_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSkinWeightOverride_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoneIsChildOf_Internal(nint @this, FName BoneName, FName ParentBoneName);

	static USkinnedMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SkinnedMeshComponent");
	}

	protected USkinnedMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected USkinnedMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
