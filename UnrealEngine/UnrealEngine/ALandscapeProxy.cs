#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Landscape.LandscapeProxy")]
[UnrealStructLayout(2640, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2640)]
public abstract class ALandscapeProxy : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Landscape.LandscapeProxy";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LandscapeGuid;

	internal static int __PropertyOffset_LandscapeSectionOffset;

	internal static int __PropertyOffset_MaxLODLevel;

	internal static int __PropertyOffset_LODDistanceFactor_DEPRECATED;

	internal static int __PropertyOffset_ComponentScreenSizeToUseSubSections;

	internal static int __PropertyOffset_LOD0ScreenSize;

	internal static int __PropertyOffset_LOD0DistributionSetting;

	internal static int __PropertyOffset_LODDistributionSetting;

	internal static int __PropertyOffset_TessellationComponentScreenSize;

	internal static int __PropertyOffset_UseTessellationComponentScreenSizeFalloff;

	internal static int __PropertyOffset_TessellationComponentScreenSizeFalloff;

	internal static int __PropertyOffset_OccluderGeometryLOD;

	internal static int __PropertyOffset_StaticLightingLOD;

	internal static int __PropertyOffset_DefaultPhysMaterial;

	internal static int __PropertyOffset_StreamingDistanceMultiplier;

	internal static int __PropertyOffset_LandscapeMaterial;

	internal static int __PropertyOffset_LandscapeLayerParams;

	private TArray<FVector4>? _LandscapeLayerParams;

	internal static int __PropertyOffset_UseLandscapeColormap;

	internal static byte __PropertyMask_UseLandscapeColormap;

	internal static int __PropertyOffset_KuroColormapTexture;

	internal static int __PropertyOffset_SectionBaseMinAndRange;

	internal static int __PropertyOffset_LandscapeHoleMaterial;

	internal static int __PropertyOffset_bMeshHoles;

	internal static int __PropertyOffset_MeshHolesMaxLod;

	internal static int __PropertyOffset_VirtualTextureNumLods;

	internal static int __PropertyOffset_VirtualTextureLodBias;

	internal static int __PropertyOffset_NegativeZBoundsExtension;

	internal static int __PropertyOffset_PositiveZBoundsExtension;

	internal static int __PropertyOffset_CollisionComponents;

	private TArray<ULandscapeHeightfieldCollisionComponent>? _CollisionComponents;

	internal static int __PropertyOffset_bHasLandscapeGrass;

	internal static int __PropertyOffset_StaticLightingResolution;

	internal static int __PropertyOffset_CastShadow;

	internal static byte __PropertyMask_CastShadow;

	internal static int __PropertyOffset_MobileCastShadow;

	internal static byte __PropertyMask_MobileCastShadow;

	internal static int __PropertyOffset_bCastDynamicShadow;

	internal static byte __PropertyMask_bCastDynamicShadow;

	internal static int __PropertyOffset_bCastStaticShadow;

	internal static byte __PropertyMask_bCastStaticShadow;

	internal static int __PropertyOffset_bCastFarShadow;

	internal static byte __PropertyMask_bCastFarShadow;

	internal static int __PropertyOffset_bCastFarShadowOnMobile;

	internal static byte __PropertyMask_bCastFarShadowOnMobile;

	internal static int __PropertyOffset_bCastContactShadow;

	internal static byte __PropertyMask_bCastContactShadow;

	internal static int __PropertyOffset_bCastHiddenShadow;

	internal static byte __PropertyMask_bCastHiddenShadow;

	internal static int __PropertyOffset_bCastShadowAsTwoSided;

	internal static byte __PropertyMask_bCastShadowAsTwoSided;

	internal static int __PropertyOffset_bAffectDistanceFieldLighting;

	internal static byte __PropertyMask_bAffectDistanceFieldLighting;

	internal static int __PropertyOffset_bUseMaterialPositionOffsetInStaticLighting;

	internal static byte __PropertyMask_bUseMaterialPositionOffsetInStaticLighting;

	internal static int __PropertyOffset_bRenderCustomDepth;

	internal static byte __PropertyMask_bRenderCustomDepth;

	internal static int __PropertyOffset_CustomDepthStencilValue;

	internal static int __PropertyOffset_LDMaxDrawDistance;

	internal static int __PropertyOffset_KuroRenderingLODBias;

	internal static int __PropertyOffset_bKuroSkipPakLevelCook;

	internal static int __PropertyOffset_CollisionMipLevel;

	internal static int __PropertyOffset_SimpleCollisionMipLevel;

	internal static int __PropertyOffset_CollisionThickness;

	internal static int __PropertyOffset_BodyInstance;

	private FBodyInstance? _BodyInstance;

	internal static int __PropertyOffset_bGenerateOverlapEvents;

	internal static byte __PropertyMask_bGenerateOverlapEvents;

	internal static int __PropertyOffset_bBakeMaterialPositionOffsetIntoCollision;

	internal static byte __PropertyMask_bBakeMaterialPositionOffsetIntoCollision;

	internal static int __PropertyOffset_ComponentSizeQuads;

	internal static int __PropertyOffset_SubsectionSizeQuads;

	internal static int __PropertyOffset_NumSubsections;

	internal static int __PropertyOffset_bUsedForNavigation;

	internal static byte __PropertyMask_bUsedForNavigation;

	internal static int __PropertyOffset_bFillCollisionUnderLandscapeForNavmesh;

	internal static byte __PropertyMask_bFillCollisionUnderLandscapeForNavmesh;

	internal static int __PropertyOffset_bUseDynamicMaterialInstance;

	internal static int __PropertyOffset_bUseLandscapeForCullingInvisibleHLODVertices;

	internal static int __PropertyOffset_bHasLayersContent;

	public unsafe FGuid LandscapeGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_LandscapeGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_LandscapeGuid) = value;
		}
	}

	public unsafe FIntPoint LandscapeSectionOffset
	{
		get
		{
			return *(FIntPoint*)(NativePtr + __PropertyOffset_LandscapeSectionOffset);
		}
		set
		{
			*(FIntPoint*)(NativePtr + __PropertyOffset_LandscapeSectionOffset) = value;
		}
	}

	public unsafe int MaxLODLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxLODLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxLODLevel) = value;
		}
	}

	public unsafe float LODDistanceFactor_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LODDistanceFactor_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LODDistanceFactor_DEPRECATED) = value;
		}
	}

	public unsafe float ComponentScreenSizeToUseSubSections
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ComponentScreenSizeToUseSubSections);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ComponentScreenSizeToUseSubSections) = value;
		}
	}

	public unsafe float LOD0ScreenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LOD0ScreenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LOD0ScreenSize) = value;
		}
	}

	public unsafe float LOD0DistributionSetting
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LOD0DistributionSetting);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LOD0DistributionSetting) = value;
		}
	}

	public unsafe float LODDistributionSetting
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LODDistributionSetting);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LODDistributionSetting) = value;
		}
	}

	public unsafe float TessellationComponentScreenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TessellationComponentScreenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TessellationComponentScreenSize) = value;
		}
	}

	public unsafe bool UseTessellationComponentScreenSizeFalloff
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseTessellationComponentScreenSizeFalloff);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseTessellationComponentScreenSizeFalloff) = value;
		}
	}

	public unsafe float TessellationComponentScreenSizeFalloff
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TessellationComponentScreenSizeFalloff);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TessellationComponentScreenSizeFalloff) = value;
		}
	}

	public unsafe int OccluderGeometryLOD
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OccluderGeometryLOD);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OccluderGeometryLOD) = value;
		}
	}

	public unsafe int StaticLightingLOD
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StaticLightingLOD);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StaticLightingLOD) = value;
		}
	}

	public unsafe UPhysicalMaterial? DefaultPhysMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_DefaultPhysMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DefaultPhysMaterial), value);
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

	public unsafe UMaterialInterface? LandscapeMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_LandscapeMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LandscapeMaterial), value);
		}
	}

	public TArray<FVector4> LandscapeLayerParams
	{
		get
		{
			FastCheckIsValid();
			return _LandscapeLayerParams ?? (_LandscapeLayerParams = new TArray<FVector4>(NativePtr + __PropertyOffset_LandscapeLayerParams, this));
		}
		set
		{
			LandscapeLayerParams.CopyAssign(value);
		}
	}

	public unsafe bool UseLandscapeColormap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_UseLandscapeColormap) & __PropertyMask_UseLandscapeColormap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_UseLandscapeColormap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_UseLandscapeColormap) & ~__PropertyMask_UseLandscapeColormap) | (value ? __PropertyMask_UseLandscapeColormap : 0));
		}
	}

	public unsafe UTexture2D? KuroColormapTexture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(NativePtr + __PropertyOffset_KuroColormapTexture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroColormapTexture), value);
		}
	}

	public unsafe FVector4 SectionBaseMinAndRange
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_SectionBaseMinAndRange);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_SectionBaseMinAndRange) = value;
		}
	}

	public unsafe UMaterialInterface? LandscapeHoleMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_LandscapeHoleMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LandscapeHoleMaterial), value);
		}
	}

	public unsafe bool bMeshHoles
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMeshHoles);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMeshHoles) = value;
		}
	}

	public unsafe byte MeshHolesMaxLod
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_MeshHolesMaxLod);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_MeshHolesMaxLod) = value;
		}
	}

	public unsafe int VirtualTextureNumLods
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VirtualTextureNumLods);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VirtualTextureNumLods) = value;
		}
	}

	public unsafe int VirtualTextureLodBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VirtualTextureLodBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VirtualTextureLodBias) = value;
		}
	}

	public unsafe float NegativeZBoundsExtension
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NegativeZBoundsExtension);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NegativeZBoundsExtension) = value;
		}
	}

	public unsafe float PositiveZBoundsExtension
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PositiveZBoundsExtension);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PositiveZBoundsExtension) = value;
		}
	}

	public TArray<ULandscapeHeightfieldCollisionComponent> CollisionComponents
	{
		get
		{
			FastCheckIsValid();
			return _CollisionComponents ?? (_CollisionComponents = new TArray<ULandscapeHeightfieldCollisionComponent>(NativePtr + __PropertyOffset_CollisionComponents, this));
		}
		set
		{
			CollisionComponents.CopyAssign(value);
		}
	}

	public unsafe bool bHasLandscapeGrass
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasLandscapeGrass);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasLandscapeGrass) = value;
		}
	}

	public unsafe float StaticLightingResolution
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StaticLightingResolution);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StaticLightingResolution) = value;
		}
	}

	public unsafe bool CastShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastShadow) & __PropertyMask_CastShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastShadow) & ~__PropertyMask_CastShadow) | (value ? __PropertyMask_CastShadow : 0));
		}
	}

	public unsafe bool MobileCastShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_MobileCastShadow) & __PropertyMask_MobileCastShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_MobileCastShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_MobileCastShadow) & ~__PropertyMask_MobileCastShadow) | (value ? __PropertyMask_MobileCastShadow : 0));
		}
	}

	public unsafe bool bCastDynamicShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadow) & __PropertyMask_bCastDynamicShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastDynamicShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastDynamicShadow) & ~__PropertyMask_bCastDynamicShadow) | (value ? __PropertyMask_bCastDynamicShadow : 0));
		}
	}

	public unsafe bool bCastStaticShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastStaticShadow) & __PropertyMask_bCastStaticShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastStaticShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastStaticShadow) & ~__PropertyMask_bCastStaticShadow) | (value ? __PropertyMask_bCastStaticShadow : 0));
		}
	}

	public unsafe bool bCastFarShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastFarShadow) & __PropertyMask_bCastFarShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastFarShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastFarShadow) & ~__PropertyMask_bCastFarShadow) | (value ? __PropertyMask_bCastFarShadow : 0));
		}
	}

	public unsafe bool bCastFarShadowOnMobile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastFarShadowOnMobile) & __PropertyMask_bCastFarShadowOnMobile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastFarShadowOnMobile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastFarShadowOnMobile) & ~__PropertyMask_bCastFarShadowOnMobile) | (value ? __PropertyMask_bCastFarShadowOnMobile : 0));
		}
	}

	public unsafe bool bCastContactShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastContactShadow) & __PropertyMask_bCastContactShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastContactShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastContactShadow) & ~__PropertyMask_bCastContactShadow) | (value ? __PropertyMask_bCastContactShadow : 0));
		}
	}

	public unsafe bool bCastHiddenShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastHiddenShadow) & __PropertyMask_bCastHiddenShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastHiddenShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastHiddenShadow) & ~__PropertyMask_bCastHiddenShadow) | (value ? __PropertyMask_bCastHiddenShadow : 0));
		}
	}

	public unsafe bool bCastShadowAsTwoSided
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastShadowAsTwoSided) & __PropertyMask_bCastShadowAsTwoSided) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastShadowAsTwoSided) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastShadowAsTwoSided) & ~__PropertyMask_bCastShadowAsTwoSided) | (value ? __PropertyMask_bCastShadowAsTwoSided : 0));
		}
	}

	public unsafe bool bAffectDistanceFieldLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) & __PropertyMask_bAffectDistanceFieldLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectDistanceFieldLighting) & ~__PropertyMask_bAffectDistanceFieldLighting) | (value ? __PropertyMask_bAffectDistanceFieldLighting : 0));
		}
	}

	public unsafe bool bUseMaterialPositionOffsetInStaticLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseMaterialPositionOffsetInStaticLighting) & __PropertyMask_bUseMaterialPositionOffsetInStaticLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseMaterialPositionOffsetInStaticLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseMaterialPositionOffsetInStaticLighting) & ~__PropertyMask_bUseMaterialPositionOffsetInStaticLighting) | (value ? __PropertyMask_bUseMaterialPositionOffsetInStaticLighting : 0));
		}
	}

	public unsafe bool bRenderCustomDepth
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRenderCustomDepth) & __PropertyMask_bRenderCustomDepth) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRenderCustomDepth) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRenderCustomDepth) & ~__PropertyMask_bRenderCustomDepth) | (value ? __PropertyMask_bRenderCustomDepth : 0));
		}
	}

	public unsafe int CustomDepthStencilValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CustomDepthStencilValue) = value;
		}
	}

	public unsafe float LDMaxDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LDMaxDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LDMaxDrawDistance) = value;
		}
	}

	public unsafe int KuroRenderingLODBias
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroRenderingLODBias);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroRenderingLODBias) = value;
		}
	}

	public unsafe bool bKuroSkipPakLevelCook
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroSkipPakLevelCook);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroSkipPakLevelCook) = value;
		}
	}

	public unsafe int CollisionMipLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CollisionMipLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CollisionMipLevel) = value;
		}
	}

	public unsafe int SimpleCollisionMipLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SimpleCollisionMipLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SimpleCollisionMipLevel) = value;
		}
	}

	public unsafe float CollisionThickness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CollisionThickness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CollisionThickness) = value;
		}
	}

	public FBodyInstance BodyInstance
	{
		get
		{
			FastCheckIsValid();
			return _BodyInstance ?? (_BodyInstance = new FBodyInstance(NativePtr + __PropertyOffset_BodyInstance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBodyInstance.StaticStruct(), NativePtr + __PropertyOffset_BodyInstance, value.NativePtr);
		}
	}

	public unsafe bool bGenerateOverlapEvents
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & __PropertyMask_bGenerateOverlapEvents) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateOverlapEvents) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateOverlapEvents) & ~__PropertyMask_bGenerateOverlapEvents) | (value ? __PropertyMask_bGenerateOverlapEvents : 0));
		}
	}

	public unsafe bool bBakeMaterialPositionOffsetIntoCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBakeMaterialPositionOffsetIntoCollision) & __PropertyMask_bBakeMaterialPositionOffsetIntoCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBakeMaterialPositionOffsetIntoCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBakeMaterialPositionOffsetIntoCollision) & ~__PropertyMask_bBakeMaterialPositionOffsetIntoCollision) | (value ? __PropertyMask_bBakeMaterialPositionOffsetIntoCollision : 0));
		}
	}

	public unsafe int ComponentSizeQuads
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ComponentSizeQuads);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ComponentSizeQuads) = value;
		}
	}

	public unsafe int SubsectionSizeQuads
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SubsectionSizeQuads);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SubsectionSizeQuads) = value;
		}
	}

	public unsafe int NumSubsections
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumSubsections);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumSubsections) = value;
		}
	}

	public unsafe bool bUsedForNavigation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUsedForNavigation) & __PropertyMask_bUsedForNavigation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUsedForNavigation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUsedForNavigation) & ~__PropertyMask_bUsedForNavigation) | (value ? __PropertyMask_bUsedForNavigation : 0));
		}
	}

	public unsafe bool bFillCollisionUnderLandscapeForNavmesh
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFillCollisionUnderLandscapeForNavmesh) & __PropertyMask_bFillCollisionUnderLandscapeForNavmesh) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFillCollisionUnderLandscapeForNavmesh) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFillCollisionUnderLandscapeForNavmesh) & ~__PropertyMask_bFillCollisionUnderLandscapeForNavmesh) | (value ? __PropertyMask_bFillCollisionUnderLandscapeForNavmesh : 0));
		}
	}

	public unsafe bool bUseDynamicMaterialInstance
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDynamicMaterialInstance);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDynamicMaterialInstance) = value;
		}
	}

	public unsafe bool bUseLandscapeForCullingInvisibleHLODVertices
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseLandscapeForCullingInvisibleHLODVertices);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseLandscapeForCullingInvisibleHLODVertices) = value;
		}
	}

	public unsafe bool bHasLayersContent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasLayersContent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasLayersContent) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetLandscapeMaterialVectorParameterValue(FName ParameterName, FLinearColor Value)
	{
		__SetLandscapeMaterialVectorParameterValue_Internal(NativePtr, ParameterName, Value);
	}

	public void SetLandscapeMaterialTextureParameterValue(FName ParameterName, UTexture? Value)
	{
		__SetLandscapeMaterialTextureParameterValue_Internal(NativePtr, ParameterName, Value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetLandscapeMaterialScalarParameterValue(FName ParameterName, float Value)
	{
		__SetLandscapeMaterialScalarParameterValue_Internal(NativePtr, ParameterName, Value);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroLandscapeFOVFactorByCamera(float InFOVFactor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroLandscapeFOVFactor(float InFOVFactor);

	public bool LandscapeExportHeightmapToRenderTarget(UTextureRenderTarget2D? InRenderTarget, bool InExportHeightIntoRGChannel = false, bool InExportLandscapeProxies = true)
	{
		return __LandscapeExportHeightmapToRenderTarget_Internal(NativePtr, InRenderTarget?.NativePtr ?? IntPtr.Zero, InExportHeightIntoRGChannel, InExportLandscapeProxies);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetKuroLandscapeFOVFactorByCamera();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetKuroLandscapeFOVFactor();

	public void GenerateLandscapeLayerParams()
	{
		__GenerateLandscapeLayerParams_Internal(NativePtr);
	}

	public void EditorSetLandscapeMaterial(UMaterialInterface? NewLandscapeMaterial)
	{
		__EditorSetLandscapeMaterial_Internal(NativePtr, NewLandscapeMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void EditorSetKuroColormapTexture(UTexture2D? NewKuroColormapTexture)
	{
		__EditorSetKuroColormapTexture_Internal(NativePtr, NewKuroColormapTexture?.NativePtr ?? IntPtr.Zero);
	}

	public void ChangeUseTessellationComponentScreenSizeFalloff(bool InComponentScreenSizeToUseSubSections)
	{
		__ChangeUseTessellationComponentScreenSizeFalloff_Internal(NativePtr, InComponentScreenSizeToUseSubSections);
	}

	public void ChangeTessellationComponentScreenSizeFalloff(float InUseTessellationComponentScreenSizeFalloff)
	{
		__ChangeTessellationComponentScreenSizeFalloff_Internal(NativePtr, InUseTessellationComponentScreenSizeFalloff);
	}

	public void ChangeTessellationComponentScreenSize(float InTessellationComponentScreenSize)
	{
		__ChangeTessellationComponentScreenSize_Internal(NativePtr, InTessellationComponentScreenSize);
	}

	public void ChangeLODDistanceFactor(float InLODDistanceFactor)
	{
		__ChangeLODDistanceFactor_Internal(NativePtr, InLODDistanceFactor);
	}

	public void ChangeComponentScreenSizeToUseSubSections(float InComponentScreenSizeToUseSubSections)
	{
		__ChangeComponentScreenSizeToUseSubSections_Internal(NativePtr, InComponentScreenSizeToUseSubSections);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLandscapeMaterialVectorParameterValue_Internal(nint @this, FName ParameterName, FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLandscapeMaterialTextureParameterValue_Internal(nint @this, FName ParameterName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLandscapeMaterialScalarParameterValue_Internal(nint @this, FName ParameterName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LandscapeExportHeightmapToRenderTarget_Internal(nint @this, nint InRenderTarget, bool InExportHeightIntoRGChannel, bool InExportLandscapeProxies);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GenerateLandscapeLayerParams_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorSetLandscapeMaterial_Internal(nint @this, nint NewLandscapeMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EditorSetKuroColormapTexture_Internal(nint @this, nint NewKuroColormapTexture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeUseTessellationComponentScreenSizeFalloff_Internal(nint @this, bool InComponentScreenSizeToUseSubSections);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeTessellationComponentScreenSizeFalloff_Internal(nint @this, float InUseTessellationComponentScreenSizeFalloff);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeTessellationComponentScreenSize_Internal(nint @this, float InTessellationComponentScreenSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeLODDistanceFactor_Internal(nint @this, float InLODDistanceFactor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeComponentScreenSizeToUseSubSections_Internal(nint @this, float InComponentScreenSizeToUseSubSections);

	static ALandscapeProxy()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Landscape.LandscapeProxy");
	}

	protected ALandscapeProxy()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ALandscapeProxy(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
