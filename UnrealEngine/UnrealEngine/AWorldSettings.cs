using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldSettings")]
[UnrealStructLayout(4080, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4080)]
public class AWorldSettings : AInfo, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.WorldSettings";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_VisibilityCellSize;

	internal static int __PropertyOffset_bPrecomputeVisibility;

	internal static byte __PropertyMask_bPrecomputeVisibility;

	internal static int __PropertyOffset_bPlaceCellsOnlyAlongCameraTracks;

	internal static byte __PropertyMask_bPlaceCellsOnlyAlongCameraTracks;

	internal static int __PropertyOffset_bEnableWorldBoundsChecks;

	internal static byte __PropertyMask_bEnableWorldBoundsChecks;

	internal static int __PropertyOffset_bEnableNavigationSystem;

	internal static byte __PropertyMask_bEnableNavigationSystem;

	internal static int __PropertyOffset_bEnableAISystem;

	internal static byte __PropertyMask_bEnableAISystem;

	internal static int __PropertyOffset_bEnableWorldComposition;

	internal static byte __PropertyMask_bEnableWorldComposition;

	internal static int __PropertyOffset_bEnableWorldPartition;

	internal static byte __PropertyMask_bEnableWorldPartition;

	internal static int __PropertyOffset_bTestWpMap;

	internal static byte __PropertyMask_bTestWpMap;

	internal static int __PropertyOffset_bDisableCookHLOD;

	internal static byte __PropertyMask_bDisableCookHLOD;

	internal static int __PropertyOffset_bEnableNavPartition;

	internal static byte __PropertyMask_bEnableNavPartition;

	internal static int __PropertyOffset_bSupportLevelInstanceNavData;

	internal static byte __PropertyMask_bSupportLevelInstanceNavData;

	internal static int __PropertyOffset_bApplyLevelInstancePivotOffset;

	internal static byte __PropertyMask_bApplyLevelInstancePivotOffset;

	internal static int __PropertyOffset_LevelInstancePivotOffset;

	internal static int __PropertyOffset_bUseClientSideLevelStreamingVolumes;

	internal static byte __PropertyMask_bUseClientSideLevelStreamingVolumes;

	internal static int __PropertyOffset_bEnableWorldOriginRebasing;

	internal static byte __PropertyMask_bEnableWorldOriginRebasing;

	internal static int __PropertyOffset_bWorldGravitySet;

	internal static byte __PropertyMask_bWorldGravitySet;

	internal static int __PropertyOffset_bGlobalGravitySet;

	internal static byte __PropertyMask_bGlobalGravitySet;

	internal static int __PropertyOffset_bMinimizeBSPSections;

	internal static byte __PropertyMask_bMinimizeBSPSections;

	internal static int __PropertyOffset_bForceNoPrecomputedLighting;

	internal static byte __PropertyMask_bForceNoPrecomputedLighting;

	internal static int __PropertyOffset_bHighPriorityLoading;

	internal static byte __PropertyMask_bHighPriorityLoading;

	internal static int __PropertyOffset_bHighPriorityLoadingLocal;

	internal static byte __PropertyMask_bHighPriorityLoadingLocal;

	internal static int __PropertyOffset_bOverrideDefaultBroadphaseSettings;

	internal static byte __PropertyMask_bOverrideDefaultBroadphaseSettings;

	internal static int __PropertyOffset_NavigationSystemConfig;

	internal static int __PropertyOffset_NavigationSystemConfigOverride;

	internal static int __PropertyOffset_InstancedFoliageGridSize;

	internal static int __PropertyOffset_WorldToMeters;

	internal static int __PropertyOffset_KillZ;

	internal static int __PropertyOffset_WorldGravityZ;

	internal static int __PropertyOffset_GlobalGravityZ;

	internal static int __PropertyOffset_DefaultGameMode;

	internal static int __PropertyOffset_PackedLightAndShadowMapTextureSize;

	internal static int __PropertyOffset_DefaultColorScale;

	internal static int __PropertyOffset_DefaultMaxDistanceFieldOcclusionDistance;

	internal static int __PropertyOffset_GlobalDistanceFieldViewDistance;

	internal static int __PropertyOffset_DynamicIndirectShadowsSelfShadowingIntensity;

	internal static int __PropertyOffset_KuroPlanarReflectionMaxScreenPercentage;

	internal static int __PropertyOffset_KuroPlanarReflectionMinCaptureInterval;

	internal static int __PropertyOffset_KuroPlanarReflectionMaxCapturesPerFrame;

	internal static int __PropertyOffset_KuroPlanarReflectionMinActiveTime;

	internal static int __PropertyOffset_KuroPlanarReflectionSwitchAreaRatio;

	internal static int __PropertyOffset_bKuroPlanarReflectionDynamicResolution;

	internal static int __PropertyOffset_KuroPlanarReflectionDynamicResolutionMaxScreenPercentage;

	internal static int __PropertyOffset_bUpdateStaticMeshVertexBounds;

	internal static byte __PropertyMask_bUpdateStaticMeshVertexBounds;

	internal static int __PropertyOffset_bPrtEnabled;

	internal static byte __PropertyMask_bPrtEnabled;

	internal static int __PropertyOffset_PrtLQBakedAOScale;

	internal static int __PropertyOffset_bClvEnabled;

	internal static byte __PropertyMask_bClvEnabled;

	internal static int __PropertyOffset_bClvHasInteriorVolume;

	internal static byte __PropertyMask_bClvHasInteriorVolume;

	internal static int __PropertyOffset_MonoCullingDistance;

	internal static int __PropertyOffset_TimeDilation;

	internal static int __PropertyOffset_MatineeTimeDilation;

	internal static int __PropertyOffset_DemoPlayTimeDilation;

	internal static int __PropertyOffset_MinGlobalTimeDilation;

	internal static int __PropertyOffset_MaxGlobalTimeDilation;

	internal static int __PropertyOffset_MinUndilatedFrameTime;

	internal static int __PropertyOffset_MaxUndilatedFrameTime;

	internal static int __PropertyOffset_bEnableUE5NavigationPartitionSystem;

	internal static int __PropertyOffset_bEnableNavMeshTileVariants;

	internal static int __PropertyOffset_NavigationDataChunkGridSize;

	internal static int __PropertyOffset_NavigationDataBuilderLoadingCellSize;

	internal static int __PropertyOffset_MaxNumberOfBookmarks;

	public unsafe int VisibilityCellSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_VisibilityCellSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_VisibilityCellSize) = value;
		}
	}

	public unsafe bool bPrecomputeVisibility
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPrecomputeVisibility) & __PropertyMask_bPrecomputeVisibility) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPrecomputeVisibility) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPrecomputeVisibility) & ~__PropertyMask_bPrecomputeVisibility) | (value ? __PropertyMask_bPrecomputeVisibility : 0));
		}
	}

	public unsafe bool bPlaceCellsOnlyAlongCameraTracks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPlaceCellsOnlyAlongCameraTracks) & __PropertyMask_bPlaceCellsOnlyAlongCameraTracks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPlaceCellsOnlyAlongCameraTracks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPlaceCellsOnlyAlongCameraTracks) & ~__PropertyMask_bPlaceCellsOnlyAlongCameraTracks) | (value ? __PropertyMask_bPlaceCellsOnlyAlongCameraTracks : 0));
		}
	}

	public unsafe bool bEnableWorldBoundsChecks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableWorldBoundsChecks) & __PropertyMask_bEnableWorldBoundsChecks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableWorldBoundsChecks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableWorldBoundsChecks) & ~__PropertyMask_bEnableWorldBoundsChecks) | (value ? __PropertyMask_bEnableWorldBoundsChecks : 0));
		}
	}

	public unsafe bool bEnableNavigationSystem
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableNavigationSystem) & __PropertyMask_bEnableNavigationSystem) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableNavigationSystem) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableNavigationSystem) & ~__PropertyMask_bEnableNavigationSystem) | (value ? __PropertyMask_bEnableNavigationSystem : 0));
		}
	}

	public unsafe bool bEnableAISystem
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableAISystem) & __PropertyMask_bEnableAISystem) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableAISystem) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableAISystem) & ~__PropertyMask_bEnableAISystem) | (value ? __PropertyMask_bEnableAISystem : 0));
		}
	}

	public unsafe bool bEnableWorldComposition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableWorldComposition) & __PropertyMask_bEnableWorldComposition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableWorldComposition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableWorldComposition) & ~__PropertyMask_bEnableWorldComposition) | (value ? __PropertyMask_bEnableWorldComposition : 0));
		}
	}

	public unsafe bool bEnableWorldPartition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableWorldPartition) & __PropertyMask_bEnableWorldPartition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableWorldPartition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableWorldPartition) & ~__PropertyMask_bEnableWorldPartition) | (value ? __PropertyMask_bEnableWorldPartition : 0));
		}
	}

	public unsafe bool bTestWpMap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTestWpMap) & __PropertyMask_bTestWpMap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTestWpMap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTestWpMap) & ~__PropertyMask_bTestWpMap) | (value ? __PropertyMask_bTestWpMap : 0));
		}
	}

	public unsafe bool bDisableCookHLOD
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableCookHLOD) & __PropertyMask_bDisableCookHLOD) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableCookHLOD) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableCookHLOD) & ~__PropertyMask_bDisableCookHLOD) | (value ? __PropertyMask_bDisableCookHLOD : 0));
		}
	}

	public unsafe bool bEnableNavPartition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableNavPartition) & __PropertyMask_bEnableNavPartition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableNavPartition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableNavPartition) & ~__PropertyMask_bEnableNavPartition) | (value ? __PropertyMask_bEnableNavPartition : 0));
		}
	}

	public unsafe bool bSupportLevelInstanceNavData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportLevelInstanceNavData) & __PropertyMask_bSupportLevelInstanceNavData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportLevelInstanceNavData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportLevelInstanceNavData) & ~__PropertyMask_bSupportLevelInstanceNavData) | (value ? __PropertyMask_bSupportLevelInstanceNavData : 0));
		}
	}

	public unsafe bool bApplyLevelInstancePivotOffset
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bApplyLevelInstancePivotOffset) & __PropertyMask_bApplyLevelInstancePivotOffset) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bApplyLevelInstancePivotOffset) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bApplyLevelInstancePivotOffset) & ~__PropertyMask_bApplyLevelInstancePivotOffset) | (value ? __PropertyMask_bApplyLevelInstancePivotOffset : 0));
		}
	}

	public unsafe FVector LevelInstancePivotOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LevelInstancePivotOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LevelInstancePivotOffset) = value;
		}
	}

	public unsafe bool bUseClientSideLevelStreamingVolumes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseClientSideLevelStreamingVolumes) & __PropertyMask_bUseClientSideLevelStreamingVolumes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseClientSideLevelStreamingVolumes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseClientSideLevelStreamingVolumes) & ~__PropertyMask_bUseClientSideLevelStreamingVolumes) | (value ? __PropertyMask_bUseClientSideLevelStreamingVolumes : 0));
		}
	}

	public unsafe bool bEnableWorldOriginRebasing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableWorldOriginRebasing) & __PropertyMask_bEnableWorldOriginRebasing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableWorldOriginRebasing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableWorldOriginRebasing) & ~__PropertyMask_bEnableWorldOriginRebasing) | (value ? __PropertyMask_bEnableWorldOriginRebasing : 0));
		}
	}

	public unsafe bool bWorldGravitySet
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWorldGravitySet) & __PropertyMask_bWorldGravitySet) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWorldGravitySet) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWorldGravitySet) & ~__PropertyMask_bWorldGravitySet) | (value ? __PropertyMask_bWorldGravitySet : 0));
		}
	}

	public unsafe bool bGlobalGravitySet
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGlobalGravitySet) & __PropertyMask_bGlobalGravitySet) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGlobalGravitySet) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGlobalGravitySet) & ~__PropertyMask_bGlobalGravitySet) | (value ? __PropertyMask_bGlobalGravitySet : 0));
		}
	}

	public unsafe bool bMinimizeBSPSections
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMinimizeBSPSections) & __PropertyMask_bMinimizeBSPSections) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMinimizeBSPSections) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMinimizeBSPSections) & ~__PropertyMask_bMinimizeBSPSections) | (value ? __PropertyMask_bMinimizeBSPSections : 0));
		}
	}

	public unsafe bool bForceNoPrecomputedLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceNoPrecomputedLighting) & __PropertyMask_bForceNoPrecomputedLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceNoPrecomputedLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceNoPrecomputedLighting) & ~__PropertyMask_bForceNoPrecomputedLighting) | (value ? __PropertyMask_bForceNoPrecomputedLighting : 0));
		}
	}

	public unsafe bool bHighPriorityLoading
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHighPriorityLoading) & __PropertyMask_bHighPriorityLoading) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHighPriorityLoading) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHighPriorityLoading) & ~__PropertyMask_bHighPriorityLoading) | (value ? __PropertyMask_bHighPriorityLoading : 0));
		}
	}

	public unsafe bool bHighPriorityLoadingLocal
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHighPriorityLoadingLocal) & __PropertyMask_bHighPriorityLoadingLocal) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHighPriorityLoadingLocal) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHighPriorityLoadingLocal) & ~__PropertyMask_bHighPriorityLoadingLocal) | (value ? __PropertyMask_bHighPriorityLoadingLocal : 0));
		}
	}

	public unsafe bool bOverrideDefaultBroadphaseSettings
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideDefaultBroadphaseSettings) & __PropertyMask_bOverrideDefaultBroadphaseSettings) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideDefaultBroadphaseSettings) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideDefaultBroadphaseSettings) & ~__PropertyMask_bOverrideDefaultBroadphaseSettings) | (value ? __PropertyMask_bOverrideDefaultBroadphaseSettings : 0));
		}
	}

	public unsafe UNavigationSystemConfig? NavigationSystemConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationSystemConfig>((void**)(NativePtr + __PropertyOffset_NavigationSystemConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NavigationSystemConfig), value);
		}
	}

	public unsafe UNavigationSystemConfig? NavigationSystemConfigOverride
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNavigationSystemConfig>((void**)(NativePtr + __PropertyOffset_NavigationSystemConfigOverride));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_NavigationSystemConfigOverride), value);
		}
	}

	public unsafe uint InstancedFoliageGridSize
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_InstancedFoliageGridSize);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_InstancedFoliageGridSize) = value;
		}
	}

	public unsafe float WorldToMeters
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WorldToMeters);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WorldToMeters) = value;
		}
	}

	public unsafe float KillZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KillZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KillZ) = value;
		}
	}

	public unsafe float WorldGravityZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WorldGravityZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WorldGravityZ) = value;
		}
	}

	public unsafe float GlobalGravityZ
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalGravityZ);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalGravityZ) = value;
		}
	}

	public unsafe TSubclassOf<AGameModeBase> DefaultGameMode
	{
		get
		{
			return *(TSubclassOf<AGameModeBase>*)(NativePtr + __PropertyOffset_DefaultGameMode);
		}
		set
		{
			*(TSubclassOf<AGameModeBase>*)(NativePtr + __PropertyOffset_DefaultGameMode) = value;
		}
	}

	public unsafe int PackedLightAndShadowMapTextureSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PackedLightAndShadowMapTextureSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PackedLightAndShadowMapTextureSize) = value;
		}
	}

	public unsafe FVector DefaultColorScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DefaultColorScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DefaultColorScale) = value;
		}
	}

	public unsafe float DefaultMaxDistanceFieldOcclusionDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultMaxDistanceFieldOcclusionDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultMaxDistanceFieldOcclusionDistance) = value;
		}
	}

	public unsafe float GlobalDistanceFieldViewDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalDistanceFieldViewDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalDistanceFieldViewDistance) = value;
		}
	}

	public unsafe float DynamicIndirectShadowsSelfShadowingIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DynamicIndirectShadowsSelfShadowingIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DynamicIndirectShadowsSelfShadowingIntensity) = value;
		}
	}

	public unsafe float KuroPlanarReflectionMaxScreenPercentage
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMaxScreenPercentage);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMaxScreenPercentage) = value;
		}
	}

	public unsafe float KuroPlanarReflectionMinCaptureInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMinCaptureInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMinCaptureInterval) = value;
		}
	}

	public unsafe int KuroPlanarReflectionMaxCapturesPerFrame
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMaxCapturesPerFrame);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMaxCapturesPerFrame) = value;
		}
	}

	public unsafe float KuroPlanarReflectionMinActiveTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMinActiveTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionMinActiveTime) = value;
		}
	}

	public unsafe float KuroPlanarReflectionSwitchAreaRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionSwitchAreaRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionSwitchAreaRatio) = value;
		}
	}

	public unsafe bool bKuroPlanarReflectionDynamicResolution
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroPlanarReflectionDynamicResolution);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroPlanarReflectionDynamicResolution) = value;
		}
	}

	public unsafe float KuroPlanarReflectionDynamicResolutionMaxScreenPercentage
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionDynamicResolutionMaxScreenPercentage);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroPlanarReflectionDynamicResolutionMaxScreenPercentage) = value;
		}
	}

	public unsafe bool bUpdateStaticMeshVertexBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUpdateStaticMeshVertexBounds) & __PropertyMask_bUpdateStaticMeshVertexBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUpdateStaticMeshVertexBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUpdateStaticMeshVertexBounds) & ~__PropertyMask_bUpdateStaticMeshVertexBounds) | (value ? __PropertyMask_bUpdateStaticMeshVertexBounds : 0));
		}
	}

	public unsafe bool bPrtEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPrtEnabled) & __PropertyMask_bPrtEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPrtEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPrtEnabled) & ~__PropertyMask_bPrtEnabled) | (value ? __PropertyMask_bPrtEnabled : 0));
		}
	}

	public unsafe float PrtLQBakedAOScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrtLQBakedAOScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrtLQBakedAOScale) = value;
		}
	}

	public unsafe bool bClvEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClvEnabled) & __PropertyMask_bClvEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClvEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClvEnabled) & ~__PropertyMask_bClvEnabled) | (value ? __PropertyMask_bClvEnabled : 0));
		}
	}

	public unsafe bool bClvHasInteriorVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bClvHasInteriorVolume) & __PropertyMask_bClvHasInteriorVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bClvHasInteriorVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bClvHasInteriorVolume) & ~__PropertyMask_bClvHasInteriorVolume) | (value ? __PropertyMask_bClvHasInteriorVolume : 0));
		}
	}

	public unsafe float MonoCullingDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MonoCullingDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MonoCullingDistance) = value;
		}
	}

	public unsafe float TimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TimeDilation) = value;
		}
	}

	public unsafe float MatineeTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MatineeTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MatineeTimeDilation) = value;
		}
	}

	public unsafe float DemoPlayTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DemoPlayTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DemoPlayTimeDilation) = value;
		}
	}

	public unsafe float MinGlobalTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinGlobalTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinGlobalTimeDilation) = value;
		}
	}

	public unsafe float MaxGlobalTimeDilation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxGlobalTimeDilation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxGlobalTimeDilation) = value;
		}
	}

	public unsafe float MinUndilatedFrameTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinUndilatedFrameTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinUndilatedFrameTime) = value;
		}
	}

	public unsafe float MaxUndilatedFrameTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxUndilatedFrameTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxUndilatedFrameTime) = value;
		}
	}

	public unsafe bool bEnableUE5NavigationPartitionSystem
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableUE5NavigationPartitionSystem);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableUE5NavigationPartitionSystem) = value;
		}
	}

	public unsafe bool bEnableNavMeshTileVariants
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableNavMeshTileVariants);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableNavMeshTileVariants) = value;
		}
	}

	public unsafe uint NavigationDataChunkGridSize
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_NavigationDataChunkGridSize);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_NavigationDataChunkGridSize) = value;
		}
	}

	public unsafe uint NavigationDataBuilderLoadingCellSize
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_NavigationDataBuilderLoadingCellSize);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_NavigationDataBuilderLoadingCellSize) = value;
		}
	}

	public unsafe int MaxNumberOfBookmarks
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxNumberOfBookmarks);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxNumberOfBookmarks) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AWorldSettings()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AWorldSettings(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void OnRep_WorldGravityZ()
	{
		__OnRep_WorldGravityZ_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_WorldGravityZ_Internal(nint @this);

	static AWorldSettings()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldSettings");
	}

	protected AWorldSettings(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
