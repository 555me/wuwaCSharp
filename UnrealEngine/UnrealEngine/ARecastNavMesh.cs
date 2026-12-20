#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.RecastNavMesh")]
[UnrealStructLayout(3488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3488)]
public class ARecastNavMesh : ANavigationData, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.RecastNavMesh";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WaterGeometryVersion;

	internal static int __PropertyOffset_WaterBodyIdToActorName;

	private TMap<int, FName>? _WaterBodyIdToActorName;

	internal static int __PropertyOffset_bDrawTriangleEdges;

	internal static byte __PropertyMask_bDrawTriangleEdges;

	internal static int __PropertyOffset_bDrawPolyEdges;

	internal static byte __PropertyMask_bDrawPolyEdges;

	internal static int __PropertyOffset_bDrawFilledPolys;

	internal static byte __PropertyMask_bDrawFilledPolys;

	internal static int __PropertyOffset_bDrawNavMeshEdges;

	internal static byte __PropertyMask_bDrawNavMeshEdges;

	internal static int __PropertyOffset_bDrawTileBounds;

	internal static byte __PropertyMask_bDrawTileBounds;

	internal static int __PropertyOffset_bDrawPathCollidingGeometry;

	internal static byte __PropertyMask_bDrawPathCollidingGeometry;

	internal static int __PropertyOffset_bDrawTileLabels;

	internal static byte __PropertyMask_bDrawTileLabels;

	internal static int __PropertyOffset_bDrawPolygonLabels;

	internal static byte __PropertyMask_bDrawPolygonLabels;

	internal static int __PropertyOffset_bDrawDefaultPolygonCost;

	internal static byte __PropertyMask_bDrawDefaultPolygonCost;

	internal static int __PropertyOffset_bDrawLabelsOnPathNodes;

	internal static byte __PropertyMask_bDrawLabelsOnPathNodes;

	internal static int __PropertyOffset_bDrawNavLinks;

	internal static byte __PropertyMask_bDrawNavLinks;

	internal static int __PropertyOffset_bDrawFailedNavLinks;

	internal static byte __PropertyMask_bDrawFailedNavLinks;

	internal static int __PropertyOffset_bDrawClusters;

	internal static byte __PropertyMask_bDrawClusters;

	internal static int __PropertyOffset_bDrawOctree;

	internal static byte __PropertyMask_bDrawOctree;

	internal static int __PropertyOffset_bDrawOctreeDetails;

	internal static byte __PropertyMask_bDrawOctreeDetails;

	internal static int __PropertyOffset_bDrawMarkedForbiddenPolys;

	internal static byte __PropertyMask_bDrawMarkedForbiddenPolys;

	internal static int __PropertyOffset_bDrawRecastDebugData;

	internal static byte __PropertyMask_bDrawRecastDebugData;

	internal static int __PropertyOffset_bDrawEnclosedBoolean;

	internal static byte __PropertyMask_bDrawEnclosedBoolean;

	internal static int __PropertyOffset_bDrawWaterFlooded;

	internal static byte __PropertyMask_bDrawWaterFlooded;

	internal static int __PropertyOffset_bDrawWaterBasins;

	internal static byte __PropertyMask_bDrawWaterBasins;

	internal static int __PropertyOffset_bDrawWaterThresholdRows;

	internal static byte __PropertyMask_bDrawWaterThresholdRows;

	internal static int __PropertyOffset_bDrawWaterBodyIds;

	internal static byte __PropertyMask_bDrawWaterBodyIds;

	internal static int __PropertyOffset_bDistinctlyDrawTilesBeingBuilt;

	internal static byte __PropertyMask_bDistinctlyDrawTilesBeingBuilt;

	internal static int __PropertyOffset_DrawOffset;

	internal static int __PropertyOffset_bFixedTilePoolSize;

	internal static byte __PropertyMask_bFixedTilePoolSize;

	internal static int __PropertyOffset_TilePoolSize;

	internal static int __PropertyOffset_TileSizeUU;

	internal static int __PropertyOffset_CellSize;

	internal static int __PropertyOffset_CellHeight;

	internal static int __PropertyOffset_AgentRadius;

	internal static int __PropertyOffset_AgentHeight;

	internal static int __PropertyOffset_AgentMaxSlope;

	internal static int __PropertyOffset_AgentMaxStepHeight;

	internal static int __PropertyOffset_MinRegionArea;

	internal static int __PropertyOffset_MergeRegionSize;

	internal static int __PropertyOffset_MaxSimplificationError;

	internal static int __PropertyOffset_DetailSampleDist;

	internal static int __PropertyOffset_DetailSampleMaxError;

	internal static int __PropertyOffset_MaxSimultaneousTileGenerationJobsCount;

	internal static int __PropertyOffset_TileNumberHardLimit;

	internal static int __PropertyOffset_PolyRefTileBits;

	internal static int __PropertyOffset_PolyRefNavPolyBits;

	internal static int __PropertyOffset_PolyRefSaltBits;

	internal static int __PropertyOffset_NavMeshOriginOffset;

	internal static int __PropertyOffset_bEnclosedSpaceTest;

	internal static byte __PropertyMask_bEnclosedSpaceTest;

	internal static int __PropertyOffset_bCullEnclosedSpace;

	internal static byte __PropertyMask_bCullEnclosedSpace;

	internal static int __PropertyOffset_bIsWorldPartitioned;

	internal static byte __PropertyMask_bIsWorldPartitioned;

	internal static int __PropertyOffset_bEnableTileVariants;

	internal static byte __PropertyMask_bEnableTileVariants;

	internal static int __PropertyOffset_DefaultDrawDistance;

	internal static int __PropertyOffset_DefaultMaxSearchNodes;

	internal static int __PropertyOffset_DefaultMaxHierarchicalSearchNodes;

	internal static int __PropertyOffset_RegionChunkSplits;

	internal static int __PropertyOffset_LayerChunkSplits;

	internal static int __PropertyOffset_bSortNavigationAreasByCost;

	internal static byte __PropertyMask_bSortNavigationAreasByCost;

	internal static int __PropertyOffset_bPerformVoxelFiltering;

	internal static byte __PropertyMask_bPerformVoxelFiltering;

	internal static int __PropertyOffset_bMarkLowHeightAreas;

	internal static byte __PropertyMask_bMarkLowHeightAreas;

	internal static int __PropertyOffset_bUseExtraTopCellWhenMarkingAreas;

	internal static byte __PropertyMask_bUseExtraTopCellWhenMarkingAreas;

	internal static int __PropertyOffset_bFilterLowSpanSequences;

	internal static byte __PropertyMask_bFilterLowSpanSequences;

	internal static int __PropertyOffset_bFilterLowSpanFromTileCache;

	internal static byte __PropertyMask_bFilterLowSpanFromTileCache;

	internal static int __PropertyOffset_bDoFullyAsyncNavDataGathering;

	internal static byte __PropertyMask_bDoFullyAsyncNavDataGathering;

	internal static int __PropertyOffset_bUseBetterOffsetsFromCorners;

	internal static byte __PropertyMask_bUseBetterOffsetsFromCorners;

	internal static int __PropertyOffset_bStoreEmptyTileLayers;

	internal static byte __PropertyMask_bStoreEmptyTileLayers;

	internal static int __PropertyOffset_bUseVirtualFilters;

	internal static byte __PropertyMask_bUseVirtualFilters;

	internal static int __PropertyOffset_bAllowNavLinkAsPathEnd;

	internal static byte __PropertyMask_bAllowNavLinkAsPathEnd;

	internal static int __PropertyOffset_bUseVoxelCache;

	internal static byte __PropertyMask_bUseVoxelCache;

	internal static int __PropertyOffset_TileSetUpdateInterval;

	internal static int __PropertyOffset_HeuristicScale;

	internal static int __PropertyOffset_VerticalDeviationFromGroundCompensation;

	public unsafe int WaterGeometryVersion
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_WaterGeometryVersion);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_WaterGeometryVersion) = value;
		}
	}

	public TMap<int, FName> WaterBodyIdToActorName
	{
		get
		{
			FastCheckIsValid();
			return _WaterBodyIdToActorName ?? (_WaterBodyIdToActorName = new TMap<int, FName>(NativePtr + __PropertyOffset_WaterBodyIdToActorName, this));
		}
		set
		{
			WaterBodyIdToActorName.CopyAssign(value);
		}
	}

	public unsafe bool bDrawTriangleEdges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawTriangleEdges) & __PropertyMask_bDrawTriangleEdges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawTriangleEdges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawTriangleEdges) & ~__PropertyMask_bDrawTriangleEdges) | (value ? __PropertyMask_bDrawTriangleEdges : 0));
		}
	}

	public unsafe bool bDrawPolyEdges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawPolyEdges) & __PropertyMask_bDrawPolyEdges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawPolyEdges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawPolyEdges) & ~__PropertyMask_bDrawPolyEdges) | (value ? __PropertyMask_bDrawPolyEdges : 0));
		}
	}

	public unsafe bool bDrawFilledPolys
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawFilledPolys) & __PropertyMask_bDrawFilledPolys) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawFilledPolys) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawFilledPolys) & ~__PropertyMask_bDrawFilledPolys) | (value ? __PropertyMask_bDrawFilledPolys : 0));
		}
	}

	public unsafe bool bDrawNavMeshEdges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawNavMeshEdges) & __PropertyMask_bDrawNavMeshEdges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawNavMeshEdges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawNavMeshEdges) & ~__PropertyMask_bDrawNavMeshEdges) | (value ? __PropertyMask_bDrawNavMeshEdges : 0));
		}
	}

	public unsafe bool bDrawTileBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawTileBounds) & __PropertyMask_bDrawTileBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawTileBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawTileBounds) & ~__PropertyMask_bDrawTileBounds) | (value ? __PropertyMask_bDrawTileBounds : 0));
		}
	}

	public unsafe bool bDrawPathCollidingGeometry
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawPathCollidingGeometry) & __PropertyMask_bDrawPathCollidingGeometry) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawPathCollidingGeometry) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawPathCollidingGeometry) & ~__PropertyMask_bDrawPathCollidingGeometry) | (value ? __PropertyMask_bDrawPathCollidingGeometry : 0));
		}
	}

	public unsafe bool bDrawTileLabels
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawTileLabels) & __PropertyMask_bDrawTileLabels) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawTileLabels) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawTileLabels) & ~__PropertyMask_bDrawTileLabels) | (value ? __PropertyMask_bDrawTileLabels : 0));
		}
	}

	public unsafe bool bDrawPolygonLabels
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawPolygonLabels) & __PropertyMask_bDrawPolygonLabels) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawPolygonLabels) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawPolygonLabels) & ~__PropertyMask_bDrawPolygonLabels) | (value ? __PropertyMask_bDrawPolygonLabels : 0));
		}
	}

	public unsafe bool bDrawDefaultPolygonCost
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDefaultPolygonCost) & __PropertyMask_bDrawDefaultPolygonCost) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDefaultPolygonCost) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDefaultPolygonCost) & ~__PropertyMask_bDrawDefaultPolygonCost) | (value ? __PropertyMask_bDrawDefaultPolygonCost : 0));
		}
	}

	public unsafe bool bDrawLabelsOnPathNodes
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawLabelsOnPathNodes) & __PropertyMask_bDrawLabelsOnPathNodes) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawLabelsOnPathNodes) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawLabelsOnPathNodes) & ~__PropertyMask_bDrawLabelsOnPathNodes) | (value ? __PropertyMask_bDrawLabelsOnPathNodes : 0));
		}
	}

	public unsafe bool bDrawNavLinks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawNavLinks) & __PropertyMask_bDrawNavLinks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawNavLinks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawNavLinks) & ~__PropertyMask_bDrawNavLinks) | (value ? __PropertyMask_bDrawNavLinks : 0));
		}
	}

	public unsafe bool bDrawFailedNavLinks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawFailedNavLinks) & __PropertyMask_bDrawFailedNavLinks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawFailedNavLinks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawFailedNavLinks) & ~__PropertyMask_bDrawFailedNavLinks) | (value ? __PropertyMask_bDrawFailedNavLinks : 0));
		}
	}

	public unsafe bool bDrawClusters
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawClusters) & __PropertyMask_bDrawClusters) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawClusters) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawClusters) & ~__PropertyMask_bDrawClusters) | (value ? __PropertyMask_bDrawClusters : 0));
		}
	}

	public unsafe bool bDrawOctree
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawOctree) & __PropertyMask_bDrawOctree) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawOctree) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawOctree) & ~__PropertyMask_bDrawOctree) | (value ? __PropertyMask_bDrawOctree : 0));
		}
	}

	public unsafe bool bDrawOctreeDetails
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawOctreeDetails) & __PropertyMask_bDrawOctreeDetails) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawOctreeDetails) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawOctreeDetails) & ~__PropertyMask_bDrawOctreeDetails) | (value ? __PropertyMask_bDrawOctreeDetails : 0));
		}
	}

	public unsafe bool bDrawMarkedForbiddenPolys
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawMarkedForbiddenPolys) & __PropertyMask_bDrawMarkedForbiddenPolys) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawMarkedForbiddenPolys) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawMarkedForbiddenPolys) & ~__PropertyMask_bDrawMarkedForbiddenPolys) | (value ? __PropertyMask_bDrawMarkedForbiddenPolys : 0));
		}
	}

	public unsafe bool bDrawRecastDebugData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawRecastDebugData) & __PropertyMask_bDrawRecastDebugData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawRecastDebugData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawRecastDebugData) & ~__PropertyMask_bDrawRecastDebugData) | (value ? __PropertyMask_bDrawRecastDebugData : 0));
		}
	}

	public unsafe bool bDrawEnclosedBoolean
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawEnclosedBoolean) & __PropertyMask_bDrawEnclosedBoolean) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawEnclosedBoolean) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawEnclosedBoolean) & ~__PropertyMask_bDrawEnclosedBoolean) | (value ? __PropertyMask_bDrawEnclosedBoolean : 0));
		}
	}

	public unsafe bool bDrawWaterFlooded
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawWaterFlooded) & __PropertyMask_bDrawWaterFlooded) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawWaterFlooded) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawWaterFlooded) & ~__PropertyMask_bDrawWaterFlooded) | (value ? __PropertyMask_bDrawWaterFlooded : 0));
		}
	}

	public unsafe bool bDrawWaterBasins
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawWaterBasins) & __PropertyMask_bDrawWaterBasins) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawWaterBasins) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawWaterBasins) & ~__PropertyMask_bDrawWaterBasins) | (value ? __PropertyMask_bDrawWaterBasins : 0));
		}
	}

	public unsafe bool bDrawWaterThresholdRows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawWaterThresholdRows) & __PropertyMask_bDrawWaterThresholdRows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawWaterThresholdRows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawWaterThresholdRows) & ~__PropertyMask_bDrawWaterThresholdRows) | (value ? __PropertyMask_bDrawWaterThresholdRows : 0));
		}
	}

	public unsafe bool bDrawWaterBodyIds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawWaterBodyIds) & __PropertyMask_bDrawWaterBodyIds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawWaterBodyIds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawWaterBodyIds) & ~__PropertyMask_bDrawWaterBodyIds) | (value ? __PropertyMask_bDrawWaterBodyIds : 0));
		}
	}

	public unsafe bool bDistinctlyDrawTilesBeingBuilt
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDistinctlyDrawTilesBeingBuilt) & __PropertyMask_bDistinctlyDrawTilesBeingBuilt) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDistinctlyDrawTilesBeingBuilt) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDistinctlyDrawTilesBeingBuilt) & ~__PropertyMask_bDistinctlyDrawTilesBeingBuilt) | (value ? __PropertyMask_bDistinctlyDrawTilesBeingBuilt : 0));
		}
	}

	public unsafe float DrawOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DrawOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DrawOffset) = value;
		}
	}

	public unsafe bool bFixedTilePoolSize
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFixedTilePoolSize) & __PropertyMask_bFixedTilePoolSize) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFixedTilePoolSize) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFixedTilePoolSize) & ~__PropertyMask_bFixedTilePoolSize) | (value ? __PropertyMask_bFixedTilePoolSize : 0));
		}
	}

	public unsafe int TilePoolSize
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TilePoolSize);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TilePoolSize) = value;
		}
	}

	public unsafe float TileSizeUU
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TileSizeUU);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TileSizeUU) = value;
		}
	}

	public unsafe float CellSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CellSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CellSize) = value;
		}
	}

	public unsafe float CellHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CellHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CellHeight) = value;
		}
	}

	public unsafe float AgentRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AgentRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AgentRadius) = value;
		}
	}

	public unsafe float AgentHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AgentHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AgentHeight) = value;
		}
	}

	public unsafe float AgentMaxSlope
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AgentMaxSlope);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AgentMaxSlope) = value;
		}
	}

	public unsafe float AgentMaxStepHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AgentMaxStepHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AgentMaxStepHeight) = value;
		}
	}

	public unsafe float MinRegionArea
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinRegionArea);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinRegionArea) = value;
		}
	}

	public unsafe float MergeRegionSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MergeRegionSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MergeRegionSize) = value;
		}
	}

	public unsafe float MaxSimplificationError
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSimplificationError);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSimplificationError) = value;
		}
	}

	public unsafe float DetailSampleDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DetailSampleDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DetailSampleDist) = value;
		}
	}

	public unsafe float DetailSampleMaxError
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DetailSampleMaxError);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DetailSampleMaxError) = value;
		}
	}

	public unsafe int MaxSimultaneousTileGenerationJobsCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxSimultaneousTileGenerationJobsCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxSimultaneousTileGenerationJobsCount) = value;
		}
	}

	public unsafe int TileNumberHardLimit
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TileNumberHardLimit);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TileNumberHardLimit) = value;
		}
	}

	public unsafe int PolyRefTileBits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PolyRefTileBits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PolyRefTileBits) = value;
		}
	}

	public unsafe int PolyRefNavPolyBits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PolyRefNavPolyBits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PolyRefNavPolyBits) = value;
		}
	}

	public unsafe int PolyRefSaltBits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PolyRefSaltBits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PolyRefSaltBits) = value;
		}
	}

	public unsafe FVector NavMeshOriginOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_NavMeshOriginOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_NavMeshOriginOffset) = value;
		}
	}

	public unsafe bool bEnclosedSpaceTest
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnclosedSpaceTest) & __PropertyMask_bEnclosedSpaceTest) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnclosedSpaceTest) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnclosedSpaceTest) & ~__PropertyMask_bEnclosedSpaceTest) | (value ? __PropertyMask_bEnclosedSpaceTest : 0));
		}
	}

	public unsafe bool bCullEnclosedSpace
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCullEnclosedSpace) & __PropertyMask_bCullEnclosedSpace) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCullEnclosedSpace) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCullEnclosedSpace) & ~__PropertyMask_bCullEnclosedSpace) | (value ? __PropertyMask_bCullEnclosedSpace : 0));
		}
	}

	public unsafe bool bIsWorldPartitioned
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsWorldPartitioned) & __PropertyMask_bIsWorldPartitioned) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsWorldPartitioned) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsWorldPartitioned) & ~__PropertyMask_bIsWorldPartitioned) | (value ? __PropertyMask_bIsWorldPartitioned : 0));
		}
	}

	public unsafe bool bEnableTileVariants
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableTileVariants) & __PropertyMask_bEnableTileVariants) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableTileVariants) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableTileVariants) & ~__PropertyMask_bEnableTileVariants) | (value ? __PropertyMask_bEnableTileVariants : 0));
		}
	}

	public unsafe float DefaultDrawDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultDrawDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultDrawDistance) = value;
		}
	}

	public unsafe float DefaultMaxSearchNodes
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultMaxSearchNodes);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultMaxSearchNodes) = value;
		}
	}

	public unsafe float DefaultMaxHierarchicalSearchNodes
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DefaultMaxHierarchicalSearchNodes);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DefaultMaxHierarchicalSearchNodes) = value;
		}
	}

	public unsafe int RegionChunkSplits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RegionChunkSplits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RegionChunkSplits) = value;
		}
	}

	public unsafe int LayerChunkSplits
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LayerChunkSplits);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LayerChunkSplits) = value;
		}
	}

	public unsafe bool bSortNavigationAreasByCost
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSortNavigationAreasByCost) & __PropertyMask_bSortNavigationAreasByCost) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSortNavigationAreasByCost) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSortNavigationAreasByCost) & ~__PropertyMask_bSortNavigationAreasByCost) | (value ? __PropertyMask_bSortNavigationAreasByCost : 0));
		}
	}

	public unsafe bool bPerformVoxelFiltering
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bPerformVoxelFiltering) & __PropertyMask_bPerformVoxelFiltering) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bPerformVoxelFiltering) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bPerformVoxelFiltering) & ~__PropertyMask_bPerformVoxelFiltering) | (value ? __PropertyMask_bPerformVoxelFiltering : 0));
		}
	}

	public unsafe bool bMarkLowHeightAreas
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMarkLowHeightAreas) & __PropertyMask_bMarkLowHeightAreas) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMarkLowHeightAreas) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMarkLowHeightAreas) & ~__PropertyMask_bMarkLowHeightAreas) | (value ? __PropertyMask_bMarkLowHeightAreas : 0));
		}
	}

	public unsafe bool bUseExtraTopCellWhenMarkingAreas
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseExtraTopCellWhenMarkingAreas) & __PropertyMask_bUseExtraTopCellWhenMarkingAreas) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseExtraTopCellWhenMarkingAreas) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseExtraTopCellWhenMarkingAreas) & ~__PropertyMask_bUseExtraTopCellWhenMarkingAreas) | (value ? __PropertyMask_bUseExtraTopCellWhenMarkingAreas : 0));
		}
	}

	public unsafe bool bFilterLowSpanSequences
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFilterLowSpanSequences) & __PropertyMask_bFilterLowSpanSequences) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFilterLowSpanSequences) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFilterLowSpanSequences) & ~__PropertyMask_bFilterLowSpanSequences) | (value ? __PropertyMask_bFilterLowSpanSequences : 0));
		}
	}

	public unsafe bool bFilterLowSpanFromTileCache
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bFilterLowSpanFromTileCache) & __PropertyMask_bFilterLowSpanFromTileCache) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bFilterLowSpanFromTileCache) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bFilterLowSpanFromTileCache) & ~__PropertyMask_bFilterLowSpanFromTileCache) | (value ? __PropertyMask_bFilterLowSpanFromTileCache : 0));
		}
	}

	public unsafe bool bDoFullyAsyncNavDataGathering
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDoFullyAsyncNavDataGathering) & __PropertyMask_bDoFullyAsyncNavDataGathering) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDoFullyAsyncNavDataGathering) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDoFullyAsyncNavDataGathering) & ~__PropertyMask_bDoFullyAsyncNavDataGathering) | (value ? __PropertyMask_bDoFullyAsyncNavDataGathering : 0));
		}
	}

	public unsafe bool bUseBetterOffsetsFromCorners
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseBetterOffsetsFromCorners) & __PropertyMask_bUseBetterOffsetsFromCorners) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseBetterOffsetsFromCorners) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseBetterOffsetsFromCorners) & ~__PropertyMask_bUseBetterOffsetsFromCorners) | (value ? __PropertyMask_bUseBetterOffsetsFromCorners : 0));
		}
	}

	public unsafe bool bStoreEmptyTileLayers
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStoreEmptyTileLayers) & __PropertyMask_bStoreEmptyTileLayers) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStoreEmptyTileLayers) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStoreEmptyTileLayers) & ~__PropertyMask_bStoreEmptyTileLayers) | (value ? __PropertyMask_bStoreEmptyTileLayers : 0));
		}
	}

	public unsafe bool bUseVirtualFilters
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseVirtualFilters) & __PropertyMask_bUseVirtualFilters) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseVirtualFilters) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseVirtualFilters) & ~__PropertyMask_bUseVirtualFilters) | (value ? __PropertyMask_bUseVirtualFilters : 0));
		}
	}

	public unsafe bool bAllowNavLinkAsPathEnd
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowNavLinkAsPathEnd) & __PropertyMask_bAllowNavLinkAsPathEnd) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowNavLinkAsPathEnd) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowNavLinkAsPathEnd) & ~__PropertyMask_bAllowNavLinkAsPathEnd) | (value ? __PropertyMask_bAllowNavLinkAsPathEnd : 0));
		}
	}

	public unsafe bool bUseVoxelCache
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseVoxelCache) & __PropertyMask_bUseVoxelCache) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseVoxelCache) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseVoxelCache) & ~__PropertyMask_bUseVoxelCache) | (value ? __PropertyMask_bUseVoxelCache : 0));
		}
	}

	public unsafe float TileSetUpdateInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TileSetUpdateInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TileSetUpdateInterval) = value;
		}
	}

	public unsafe float HeuristicScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HeuristicScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HeuristicScale) = value;
		}
	}

	public unsafe float VerticalDeviationFromGroundCompensation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VerticalDeviationFromGroundCompensation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VerticalDeviationFromGroundCompensation) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ARecastNavMesh()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ARecastNavMesh(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ARecastNavMesh()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.RecastNavMesh");
	}

	protected ARecastNavMesh(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
