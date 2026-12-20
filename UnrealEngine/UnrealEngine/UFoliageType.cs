#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Foliage.FoliageType")]
[UnrealStructLayout(2560, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2560)]
public abstract class UFoliageType : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Foliage.FoliageType";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_UpdateGuid;

	internal static int __PropertyOffset_Density;

	internal static int __PropertyOffset_DensityAdjustmentFactor;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_bSingleInstanceModeOverrideRadius;

	internal static int __PropertyOffset_SingleInstanceModeRadius;

	internal static int __PropertyOffset_ScaleX;

	internal static int __PropertyOffset_ScaleY;

	internal static int __PropertyOffset_ScaleZ;

	internal static int __PropertyOffset_VertexColorMaskThreshold_DEPRECATED;

	internal static int __PropertyOffset_VertexColorMaskInvert_DEPRECATED;

	internal static byte __PropertyMask_VertexColorMaskInvert_DEPRECATED;

	internal static int __PropertyOffset_ZOffset;

	internal static int __PropertyOffset_AlignToNormal;

	internal static byte __PropertyMask_AlignToNormal;

	internal static int __PropertyOffset_AverageNormal;

	internal static byte __PropertyMask_AverageNormal;

	internal static int __PropertyOffset_AverageNormalSingleComponent;

	internal static byte __PropertyMask_AverageNormalSingleComponent;

	internal static int __PropertyOffset_AlignMaxAngle;

	internal static int __PropertyOffset_RandomYaw;

	internal static byte __PropertyMask_RandomYaw;

	internal static int __PropertyOffset_RandomYawAngleMin;

	internal static int __PropertyOffset_RandomYawAngleMax;

	internal static int __PropertyOffset_RandomPitchAngle;

	internal static int __PropertyOffset_GroundSlopeAngle;

	internal static int __PropertyOffset_Height;

	internal static int __PropertyOffset_LandscapeLayers;

	private TArray<FName>? _LandscapeLayers;

	internal static int __PropertyOffset_MinimumLayerWeight;

	internal static int __PropertyOffset_ExclusionLandscapeLayers;

	private TArray<FName>? _ExclusionLandscapeLayers;

	internal static int __PropertyOffset_MinimumExclusionLayerWeight;

	internal static int __PropertyOffset_LandscapeLayer_DEPRECATED;

	internal static int __PropertyOffset_CollisionWithWorld;

	internal static byte __PropertyMask_CollisionWithWorld;

	internal static int __PropertyOffset_CollisionScale;

	internal static int __PropertyOffset_AverageNormalSampleCount;

	internal static int __PropertyOffset_MeshBounds;

	internal static int __PropertyOffset_LowBoundOriginRadius;

	internal static int __PropertyOffset_Mobility;

	internal static int __PropertyOffset_bOverride_KuroFoliageSplitNode;

	internal static byte __PropertyMask_bOverride_KuroFoliageSplitNode;

	internal static int __PropertyOffset_bOverride_KuroMinVertsToSplitNode;

	internal static byte __PropertyMask_bOverride_KuroMinVertsToSplitNode;

	internal static int __PropertyOffset_KuroFoliageSplitFactor;

	internal static int __PropertyOffset_KuroMinVertsToSplitNode;

	internal static int __PropertyOffset_KuroFoliageForceShadowLOD;

	internal static int __PropertyOffset_CullDistance;

	internal static int __PropertyOffset_bEnableStaticLighting_DEPRECATED;

	internal static byte __PropertyMask_bEnableStaticLighting_DEPRECATED;

	internal static int __PropertyOffset_CastShadow;

	internal static byte __PropertyMask_CastShadow;

	internal static int __PropertyOffset_bAffectDynamicIndirectLighting;

	internal static byte __PropertyMask_bAffectDynamicIndirectLighting;

	internal static int __PropertyOffset_bAffectDistanceFieldLighting;

	internal static byte __PropertyMask_bAffectDistanceFieldLighting;

	internal static int __PropertyOffset_bCastDynamicShadow;

	internal static byte __PropertyMask_bCastDynamicShadow;

	internal static int __PropertyOffset_bCastStaticShadow;

	internal static byte __PropertyMask_bCastStaticShadow;

	internal static int __PropertyOffset_bCastContactShadow;

	internal static byte __PropertyMask_bCastContactShadow;

	internal static int __PropertyOffset_bCastShadowAsTwoSided;

	internal static byte __PropertyMask_bCastShadowAsTwoSided;

	internal static int __PropertyOffset_CastShadowInCinematicQuality;

	internal static byte __PropertyMask_CastShadowInCinematicQuality;

	internal static int __PropertyOffset_bReceivesDecals;

	internal static byte __PropertyMask_bReceivesDecals;

	internal static int __PropertyOffset_bOverrideLightMapRes;

	internal static byte __PropertyMask_bOverrideLightMapRes;

	internal static int __PropertyOffset_OverriddenLightMapRes;

	internal static int __PropertyOffset_bUseAsOccluder;

	internal static byte __PropertyMask_bUseAsOccluder;

	internal static int __PropertyOffset_bVisibleInRayTracing;

	internal static byte __PropertyMask_bVisibleInRayTracing;

	internal static int __PropertyOffset_bEvaluateWorldPositionOffset;

	internal static byte __PropertyMask_bEvaluateWorldPositionOffset;

	internal static int __PropertyOffset_BodyInstance;

	private FBodyInstance? _BodyInstance;

	internal static int __PropertyOffset_bRenderCustomDepth;

	internal static byte __PropertyMask_bRenderCustomDepth;

	internal static int __PropertyOffset_CustomDepthStencilValue;

	internal static int __PropertyOffset_TranslucencySortPriority;

	internal static int __PropertyOffset_CollisionRadius;

	internal static int __PropertyOffset_ShadeRadius;

	internal static int __PropertyOffset_NumSteps;

	internal static int __PropertyOffset_InitialSeedDensity;

	internal static int __PropertyOffset_AverageSpreadDistance;

	internal static int __PropertyOffset_SpreadVariance;

	internal static int __PropertyOffset_SeedsPerStep;

	internal static int __PropertyOffset_DistributionSeed;

	internal static int __PropertyOffset_MaxInitialSeedOffset;

	internal static int __PropertyOffset_bCanGrowInShade;

	internal static int __PropertyOffset_bSpawnsInShade;

	internal static int __PropertyOffset_MaxInitialAge;

	internal static int __PropertyOffset_MaxAge;

	internal static int __PropertyOffset_OverlapPriority;

	internal static int __PropertyOffset_ProceduralScale;

	internal static int __PropertyOffset_ChangeCount;

	internal static int __PropertyOffset_ReapplyDensity;

	internal static byte __PropertyMask_ReapplyDensity;

	internal static int __PropertyOffset_ReapplyRadius;

	internal static byte __PropertyMask_ReapplyRadius;

	internal static int __PropertyOffset_ReapplyAlignToNormal;

	internal static byte __PropertyMask_ReapplyAlignToNormal;

	internal static int __PropertyOffset_ReapplyRandomYaw;

	internal static byte __PropertyMask_ReapplyRandomYaw;

	internal static int __PropertyOffset_ReapplyScaling;

	internal static byte __PropertyMask_ReapplyScaling;

	internal static int __PropertyOffset_ReapplyScaleX;

	internal static byte __PropertyMask_ReapplyScaleX;

	internal static int __PropertyOffset_ReapplyScaleY;

	internal static byte __PropertyMask_ReapplyScaleY;

	internal static int __PropertyOffset_ReapplyScaleZ;

	internal static byte __PropertyMask_ReapplyScaleZ;

	internal static int __PropertyOffset_ReapplyRandomPitchAngle;

	internal static byte __PropertyMask_ReapplyRandomPitchAngle;

	internal static int __PropertyOffset_ReapplyGroundSlope;

	internal static byte __PropertyMask_ReapplyGroundSlope;

	internal static int __PropertyOffset_ReapplyHeight;

	internal static byte __PropertyMask_ReapplyHeight;

	internal static int __PropertyOffset_ReapplyLandscapeLayers;

	internal static byte __PropertyMask_ReapplyLandscapeLayers;

	internal static int __PropertyOffset_ReapplyZOffset;

	internal static byte __PropertyMask_ReapplyZOffset;

	internal static int __PropertyOffset_ReapplyCollisionWithWorld;

	internal static byte __PropertyMask_ReapplyCollisionWithWorld;

	internal static int __PropertyOffset_ReapplyVertexColorMask;

	internal static byte __PropertyMask_ReapplyVertexColorMask;

	internal static int __PropertyOffset_bEnableDensityScaling;

	internal static byte __PropertyMask_bEnableDensityScaling;

	internal static int __PropertyOffset_bEnableDensityScalingLOD;

	internal static byte __PropertyMask_bEnableDensityScalingLOD;

	internal static int __PropertyOffset_bEnableDensityLODInstScale;

	internal static byte __PropertyMask_bEnableDensityLODInstScale;

	internal static int __PropertyOffset_bEnableDiscardOnLoad;

	internal static byte __PropertyMask_bEnableDiscardOnLoad;

	internal static int __PropertyOffset_VirtualTextureCullMips;

	public unsafe FGuid UpdateGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_UpdateGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_UpdateGuid) = value;
		}
	}

	public unsafe float Density
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Density);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Density) = value;
		}
	}

	public unsafe float DensityAdjustmentFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DensityAdjustmentFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DensityAdjustmentFactor) = value;
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe bool bSingleInstanceModeOverrideRadius
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSingleInstanceModeOverrideRadius);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSingleInstanceModeOverrideRadius) = value;
		}
	}

	public unsafe float SingleInstanceModeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SingleInstanceModeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SingleInstanceModeRadius) = value;
		}
	}

	public unsafe FFloatInterval ScaleX
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleX);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleX) = value;
		}
	}

	public unsafe FFloatInterval ScaleY
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleY);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleY) = value;
		}
	}

	public unsafe FFloatInterval ScaleZ
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleZ);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_ScaleZ) = value;
		}
	}

	public unsafe float VertexColorMaskThreshold_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VertexColorMaskThreshold_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VertexColorMaskThreshold_DEPRECATED) = value;
		}
	}

	public unsafe bool VertexColorMaskInvert_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_VertexColorMaskInvert_DEPRECATED) & __PropertyMask_VertexColorMaskInvert_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_VertexColorMaskInvert_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_VertexColorMaskInvert_DEPRECATED) & ~__PropertyMask_VertexColorMaskInvert_DEPRECATED) | (value ? __PropertyMask_VertexColorMaskInvert_DEPRECATED : 0));
		}
	}

	public unsafe FFloatInterval ZOffset
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_ZOffset);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_ZOffset) = value;
		}
	}

	public unsafe bool AlignToNormal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AlignToNormal) & __PropertyMask_AlignToNormal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AlignToNormal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AlignToNormal) & ~__PropertyMask_AlignToNormal) | (value ? __PropertyMask_AlignToNormal : 0));
		}
	}

	public unsafe bool AverageNormal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AverageNormal) & __PropertyMask_AverageNormal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AverageNormal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AverageNormal) & ~__PropertyMask_AverageNormal) | (value ? __PropertyMask_AverageNormal : 0));
		}
	}

	public unsafe bool AverageNormalSingleComponent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_AverageNormalSingleComponent) & __PropertyMask_AverageNormalSingleComponent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_AverageNormalSingleComponent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_AverageNormalSingleComponent) & ~__PropertyMask_AverageNormalSingleComponent) | (value ? __PropertyMask_AverageNormalSingleComponent : 0));
		}
	}

	public unsafe float AlignMaxAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AlignMaxAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AlignMaxAngle) = value;
		}
	}

	public unsafe bool RandomYaw
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_RandomYaw) & __PropertyMask_RandomYaw) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_RandomYaw) = (byte)((*(byte*)(NativePtr + __PropertyOffset_RandomYaw) & ~__PropertyMask_RandomYaw) | (value ? __PropertyMask_RandomYaw : 0));
		}
	}

	public unsafe float RandomYawAngleMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomYawAngleMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomYawAngleMin) = value;
		}
	}

	public unsafe float RandomYawAngleMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomYawAngleMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomYawAngleMax) = value;
		}
	}

	public unsafe float RandomPitchAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RandomPitchAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RandomPitchAngle) = value;
		}
	}

	public unsafe FFloatInterval GroundSlopeAngle
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_GroundSlopeAngle);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_GroundSlopeAngle) = value;
		}
	}

	public unsafe FFloatInterval Height
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_Height);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_Height) = value;
		}
	}

	public TArray<FName> LandscapeLayers
	{
		get
		{
			FastCheckIsValid();
			return _LandscapeLayers ?? (_LandscapeLayers = new TArray<FName>(NativePtr + __PropertyOffset_LandscapeLayers, this));
		}
		set
		{
			LandscapeLayers.CopyAssign(value);
		}
	}

	public unsafe float MinimumLayerWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinimumLayerWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinimumLayerWeight) = value;
		}
	}

	public TArray<FName> ExclusionLandscapeLayers
	{
		get
		{
			FastCheckIsValid();
			return _ExclusionLandscapeLayers ?? (_ExclusionLandscapeLayers = new TArray<FName>(NativePtr + __PropertyOffset_ExclusionLandscapeLayers, this));
		}
		set
		{
			ExclusionLandscapeLayers.CopyAssign(value);
		}
	}

	public unsafe float MinimumExclusionLayerWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinimumExclusionLayerWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinimumExclusionLayerWeight) = value;
		}
	}

	public unsafe FName LandscapeLayer_DEPRECATED
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_LandscapeLayer_DEPRECATED);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_LandscapeLayer_DEPRECATED) = value;
		}
	}

	public unsafe bool CollisionWithWorld
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CollisionWithWorld) & __PropertyMask_CollisionWithWorld) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CollisionWithWorld) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CollisionWithWorld) & ~__PropertyMask_CollisionWithWorld) | (value ? __PropertyMask_CollisionWithWorld : 0));
		}
	}

	public unsafe FVector CollisionScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CollisionScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CollisionScale) = value;
		}
	}

	public unsafe int AverageNormalSampleCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AverageNormalSampleCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AverageNormalSampleCount) = value;
		}
	}

	public unsafe FBoxSphereBounds MeshBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_MeshBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_MeshBounds) = value;
		}
	}

	public unsafe FVector LowBoundOriginRadius
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LowBoundOriginRadius);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LowBoundOriginRadius) = value;
		}
	}

	public unsafe TEnumAsByte<EComponentMobility> Mobility
	{
		get
		{
			return *(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility);
		}
		set
		{
			*(TEnumAsByte<EComponentMobility>*)(NativePtr + __PropertyOffset_Mobility) = value;
		}
	}

	public unsafe bool bOverride_KuroFoliageSplitNode
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverride_KuroFoliageSplitNode) & __PropertyMask_bOverride_KuroFoliageSplitNode) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverride_KuroFoliageSplitNode) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverride_KuroFoliageSplitNode) & ~__PropertyMask_bOverride_KuroFoliageSplitNode) | (value ? __PropertyMask_bOverride_KuroFoliageSplitNode : 0));
		}
	}

	public unsafe bool bOverride_KuroMinVertsToSplitNode
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverride_KuroMinVertsToSplitNode) & __PropertyMask_bOverride_KuroMinVertsToSplitNode) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverride_KuroMinVertsToSplitNode) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverride_KuroMinVertsToSplitNode) & ~__PropertyMask_bOverride_KuroMinVertsToSplitNode) | (value ? __PropertyMask_bOverride_KuroMinVertsToSplitNode : 0));
		}
	}

	public unsafe float KuroFoliageSplitFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroFoliageSplitFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroFoliageSplitFactor) = value;
		}
	}

	public unsafe float KuroMinVertsToSplitNode
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroMinVertsToSplitNode);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroMinVertsToSplitNode) = value;
		}
	}

	public unsafe int KuroFoliageForceShadowLOD
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroFoliageForceShadowLOD);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroFoliageForceShadowLOD) = value;
		}
	}

	public unsafe FInt32Interval CullDistance
	{
		get
		{
			return *(FInt32Interval*)(NativePtr + __PropertyOffset_CullDistance);
		}
		set
		{
			*(FInt32Interval*)(NativePtr + __PropertyOffset_CullDistance) = value;
		}
	}

	public unsafe bool bEnableStaticLighting_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableStaticLighting_DEPRECATED) & __PropertyMask_bEnableStaticLighting_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableStaticLighting_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableStaticLighting_DEPRECATED) & ~__PropertyMask_bEnableStaticLighting_DEPRECATED) | (value ? __PropertyMask_bEnableStaticLighting_DEPRECATED : 0));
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

	public unsafe bool bAffectDynamicIndirectLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & __PropertyMask_bAffectDynamicIndirectLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectDynamicIndirectLighting) & ~__PropertyMask_bAffectDynamicIndirectLighting) | (value ? __PropertyMask_bAffectDynamicIndirectLighting : 0));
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

	public unsafe bool CastShadowInCinematicQuality
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastShadowInCinematicQuality) & __PropertyMask_CastShadowInCinematicQuality) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastShadowInCinematicQuality) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastShadowInCinematicQuality) & ~__PropertyMask_CastShadowInCinematicQuality) | (value ? __PropertyMask_CastShadowInCinematicQuality : 0));
		}
	}

	public unsafe bool bReceivesDecals
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReceivesDecals) & __PropertyMask_bReceivesDecals) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReceivesDecals) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReceivesDecals) & ~__PropertyMask_bReceivesDecals) | (value ? __PropertyMask_bReceivesDecals : 0));
		}
	}

	public unsafe bool bOverrideLightMapRes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideLightMapRes) & __PropertyMask_bOverrideLightMapRes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideLightMapRes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideLightMapRes) & ~__PropertyMask_bOverrideLightMapRes) | (value ? __PropertyMask_bOverrideLightMapRes : 0));
		}
	}

	public unsafe int OverriddenLightMapRes
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OverriddenLightMapRes);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OverriddenLightMapRes) = value;
		}
	}

	public unsafe bool bUseAsOccluder
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAsOccluder) & __PropertyMask_bUseAsOccluder) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAsOccluder) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAsOccluder) & ~__PropertyMask_bUseAsOccluder) | (value ? __PropertyMask_bUseAsOccluder : 0));
		}
	}

	public unsafe bool bVisibleInRayTracing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bVisibleInRayTracing) & __PropertyMask_bVisibleInRayTracing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bVisibleInRayTracing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bVisibleInRayTracing) & ~__PropertyMask_bVisibleInRayTracing) | (value ? __PropertyMask_bVisibleInRayTracing : 0));
		}
	}

	public unsafe bool bEvaluateWorldPositionOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) & __PropertyMask_bEvaluateWorldPositionOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEvaluateWorldPositionOffset) & ~__PropertyMask_bEvaluateWorldPositionOffset) | (value ? __PropertyMask_bEvaluateWorldPositionOffset : 0));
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

	public unsafe int TranslucencySortPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TranslucencySortPriority) = value;
		}
	}

	public unsafe float CollisionRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CollisionRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CollisionRadius) = value;
		}
	}

	public unsafe float ShadeRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadeRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadeRadius) = value;
		}
	}

	public unsafe int NumSteps
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumSteps);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumSteps) = value;
		}
	}

	public unsafe float InitialSeedDensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InitialSeedDensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InitialSeedDensity) = value;
		}
	}

	public unsafe float AverageSpreadDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AverageSpreadDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AverageSpreadDistance) = value;
		}
	}

	public unsafe float SpreadVariance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpreadVariance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpreadVariance) = value;
		}
	}

	public unsafe int SeedsPerStep
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SeedsPerStep);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SeedsPerStep) = value;
		}
	}

	public unsafe int DistributionSeed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DistributionSeed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DistributionSeed) = value;
		}
	}

	public unsafe float MaxInitialSeedOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxInitialSeedOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxInitialSeedOffset) = value;
		}
	}

	public unsafe bool bCanGrowInShade
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCanGrowInShade);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCanGrowInShade) = value;
		}
	}

	public unsafe bool bSpawnsInShade
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSpawnsInShade);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSpawnsInShade) = value;
		}
	}

	public unsafe float MaxInitialAge
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxInitialAge);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxInitialAge) = value;
		}
	}

	public unsafe float MaxAge
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxAge);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxAge) = value;
		}
	}

	public unsafe float OverlapPriority
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OverlapPriority);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OverlapPriority) = value;
		}
	}

	public unsafe FFloatInterval ProceduralScale
	{
		get
		{
			return *(FFloatInterval*)(NativePtr + __PropertyOffset_ProceduralScale);
		}
		set
		{
			*(FFloatInterval*)(NativePtr + __PropertyOffset_ProceduralScale) = value;
		}
	}

	public unsafe int ChangeCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ChangeCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ChangeCount) = value;
		}
	}

	public unsafe bool ReapplyDensity
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyDensity) & __PropertyMask_ReapplyDensity) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyDensity) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyDensity) & ~__PropertyMask_ReapplyDensity) | (value ? __PropertyMask_ReapplyDensity : 0));
		}
	}

	public unsafe bool ReapplyRadius
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyRadius) & __PropertyMask_ReapplyRadius) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyRadius) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyRadius) & ~__PropertyMask_ReapplyRadius) | (value ? __PropertyMask_ReapplyRadius : 0));
		}
	}

	public unsafe bool ReapplyAlignToNormal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyAlignToNormal) & __PropertyMask_ReapplyAlignToNormal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyAlignToNormal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyAlignToNormal) & ~__PropertyMask_ReapplyAlignToNormal) | (value ? __PropertyMask_ReapplyAlignToNormal : 0));
		}
	}

	public unsafe bool ReapplyRandomYaw
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyRandomYaw) & __PropertyMask_ReapplyRandomYaw) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyRandomYaw) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyRandomYaw) & ~__PropertyMask_ReapplyRandomYaw) | (value ? __PropertyMask_ReapplyRandomYaw : 0));
		}
	}

	public unsafe bool ReapplyScaling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyScaling) & __PropertyMask_ReapplyScaling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyScaling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyScaling) & ~__PropertyMask_ReapplyScaling) | (value ? __PropertyMask_ReapplyScaling : 0));
		}
	}

	public unsafe bool ReapplyScaleX
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleX) & __PropertyMask_ReapplyScaleX) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyScaleX) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleX) & ~__PropertyMask_ReapplyScaleX) | (value ? __PropertyMask_ReapplyScaleX : 0));
		}
	}

	public unsafe bool ReapplyScaleY
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleY) & __PropertyMask_ReapplyScaleY) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyScaleY) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleY) & ~__PropertyMask_ReapplyScaleY) | (value ? __PropertyMask_ReapplyScaleY : 0));
		}
	}

	public unsafe bool ReapplyScaleZ
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleZ) & __PropertyMask_ReapplyScaleZ) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyScaleZ) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyScaleZ) & ~__PropertyMask_ReapplyScaleZ) | (value ? __PropertyMask_ReapplyScaleZ : 0));
		}
	}

	public unsafe bool ReapplyRandomPitchAngle
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyRandomPitchAngle) & __PropertyMask_ReapplyRandomPitchAngle) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyRandomPitchAngle) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyRandomPitchAngle) & ~__PropertyMask_ReapplyRandomPitchAngle) | (value ? __PropertyMask_ReapplyRandomPitchAngle : 0));
		}
	}

	public unsafe bool ReapplyGroundSlope
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyGroundSlope) & __PropertyMask_ReapplyGroundSlope) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyGroundSlope) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyGroundSlope) & ~__PropertyMask_ReapplyGroundSlope) | (value ? __PropertyMask_ReapplyGroundSlope : 0));
		}
	}

	public unsafe bool ReapplyHeight
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyHeight) & __PropertyMask_ReapplyHeight) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyHeight) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyHeight) & ~__PropertyMask_ReapplyHeight) | (value ? __PropertyMask_ReapplyHeight : 0));
		}
	}

	public unsafe bool ReapplyLandscapeLayers
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyLandscapeLayers) & __PropertyMask_ReapplyLandscapeLayers) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyLandscapeLayers) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyLandscapeLayers) & ~__PropertyMask_ReapplyLandscapeLayers) | (value ? __PropertyMask_ReapplyLandscapeLayers : 0));
		}
	}

	public unsafe bool ReapplyZOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyZOffset) & __PropertyMask_ReapplyZOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyZOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyZOffset) & ~__PropertyMask_ReapplyZOffset) | (value ? __PropertyMask_ReapplyZOffset : 0));
		}
	}

	public unsafe bool ReapplyCollisionWithWorld
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyCollisionWithWorld) & __PropertyMask_ReapplyCollisionWithWorld) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyCollisionWithWorld) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyCollisionWithWorld) & ~__PropertyMask_ReapplyCollisionWithWorld) | (value ? __PropertyMask_ReapplyCollisionWithWorld : 0));
		}
	}

	public unsafe bool ReapplyVertexColorMask
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_ReapplyVertexColorMask) & __PropertyMask_ReapplyVertexColorMask) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_ReapplyVertexColorMask) = (byte)((*(byte*)(NativePtr + __PropertyOffset_ReapplyVertexColorMask) & ~__PropertyMask_ReapplyVertexColorMask) | (value ? __PropertyMask_ReapplyVertexColorMask : 0));
		}
	}

	public unsafe bool bEnableDensityScaling
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableDensityScaling) & __PropertyMask_bEnableDensityScaling) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableDensityScaling) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableDensityScaling) & ~__PropertyMask_bEnableDensityScaling) | (value ? __PropertyMask_bEnableDensityScaling : 0));
		}
	}

	public unsafe bool bEnableDensityScalingLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableDensityScalingLOD) & __PropertyMask_bEnableDensityScalingLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableDensityScalingLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableDensityScalingLOD) & ~__PropertyMask_bEnableDensityScalingLOD) | (value ? __PropertyMask_bEnableDensityScalingLOD : 0));
		}
	}

	public unsafe bool bEnableDensityLODInstScale
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableDensityLODInstScale) & __PropertyMask_bEnableDensityLODInstScale) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableDensityLODInstScale) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableDensityLODInstScale) & ~__PropertyMask_bEnableDensityLODInstScale) | (value ? __PropertyMask_bEnableDensityLODInstScale : 0));
		}
	}

	public unsafe bool bEnableDiscardOnLoad
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableDiscardOnLoad) & __PropertyMask_bEnableDiscardOnLoad) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableDiscardOnLoad) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableDiscardOnLoad) & ~__PropertyMask_bEnableDiscardOnLoad) | (value ? __PropertyMask_bEnableDiscardOnLoad : 0));
		}
	}

	public unsafe int VirtualTextureCullMips
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VirtualTextureCullMips);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VirtualTextureCullMips) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UFoliageType()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Foliage.FoliageType");
	}

	protected UFoliageType()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UFoliageType(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
