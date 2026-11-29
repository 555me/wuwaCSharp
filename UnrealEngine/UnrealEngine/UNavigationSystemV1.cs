#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.NavigationSystemV1")]
[UnrealStructLayout(5904, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 5904)]
public class UNavigationSystemV1 : UNavigationSystemBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.NavigationSystemV1";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MainNavData;

	internal static int __PropertyOffset_AbstractNavData;

	internal static int __PropertyOffset_DefaultAgentName;

	internal static int __PropertyOffset_WorldPartitionRecastFolder;

	internal static int __PropertyOffset_bAutoCreateNavigationData;

	internal static byte __PropertyMask_bAutoCreateNavigationData;

	internal static int __PropertyOffset_bSpawnNavDataInNavBoundsLevel;

	internal static byte __PropertyMask_bSpawnNavDataInNavBoundsLevel;

	internal static int __PropertyOffset_bAllowClientSideNavigation;

	internal static byte __PropertyMask_bAllowClientSideNavigation;

	internal static int __PropertyOffset_bShouldDiscardSubLevelNavData;

	internal static byte __PropertyMask_bShouldDiscardSubLevelNavData;

	internal static int __PropertyOffset_bTickWhilePaused;

	internal static byte __PropertyMask_bTickWhilePaused;

	internal static int __PropertyOffset_bSupportRebuilding;

	internal static byte __PropertyMask_bSupportRebuilding;

	internal static int __PropertyOffset_bInitialBuildingLocked;

	internal static byte __PropertyMask_bInitialBuildingLocked;

	internal static int __PropertyOffset_bSkipAgentHeightCheckWhenPickingNavData;

	internal static byte __PropertyMask_bSkipAgentHeightCheckWhenPickingNavData;

	internal static int __PropertyOffset_bGenerateNavigationOnlyAroundNavigationInvokers;

	internal static byte __PropertyMask_bGenerateNavigationOnlyAroundNavigationInvokers;

	internal static int __PropertyOffset_ActiveTilesUpdateInterval;

	internal static int __PropertyOffset_DirtyAreaWarningSizeThreshold;

	internal static int __PropertyOffset_bEnableNavMeshMultiPlatform;

	internal static byte __PropertyMask_bEnableNavMeshMultiPlatform;

	internal static int __PropertyOffset_BuildBounds;

	internal static int __PropertyOffset_NavDataSet;

	private TArray<ANavigationData>? _NavDataSet;

	internal static int __PropertyOffset_NavDataRegistrationQueue;

	private TArray<ANavigationData>? _NavDataRegistrationQueue;

	internal static int __PropertyOffset_OnNavDataRegisteredEvent;

	private FOnNavDataGenericEvent? _OnNavDataRegisteredEvent;

	internal static int __PropertyOffset_OnNavigationGenerationFinishedDelegate;

	private FOnNavDataGenericEvent? _OnNavigationGenerationFinishedDelegate;

	internal static int __PropertyOffset_OnCustomNavigationInitDone;

	private FOnCustomNavigationInitDone? _OnCustomNavigationInitDone;

	internal static int __PropertyOffset_DirtyAreasUpdateFreq;

	public unsafe ANavigationData? MainNavData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ANavigationData>((void**)(NativePtr + __PropertyOffset_MainNavData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MainNavData), value);
		}
	}

	public unsafe ANavigationData? AbstractNavData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ANavigationData>((void**)(NativePtr + __PropertyOffset_AbstractNavData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AbstractNavData), value);
		}
	}

	public unsafe FName DefaultAgentName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_DefaultAgentName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_DefaultAgentName) = value;
		}
	}

	public unsafe FName WorldPartitionRecastFolder
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_WorldPartitionRecastFolder);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_WorldPartitionRecastFolder) = value;
		}
	}

	public unsafe bool bAutoCreateNavigationData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoCreateNavigationData) & __PropertyMask_bAutoCreateNavigationData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoCreateNavigationData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoCreateNavigationData) & ~__PropertyMask_bAutoCreateNavigationData) | (value ? __PropertyMask_bAutoCreateNavigationData : 0));
		}
	}

	public unsafe bool bSpawnNavDataInNavBoundsLevel
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSpawnNavDataInNavBoundsLevel) & __PropertyMask_bSpawnNavDataInNavBoundsLevel) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSpawnNavDataInNavBoundsLevel) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSpawnNavDataInNavBoundsLevel) & ~__PropertyMask_bSpawnNavDataInNavBoundsLevel) | (value ? __PropertyMask_bSpawnNavDataInNavBoundsLevel : 0));
		}
	}

	public unsafe bool bAllowClientSideNavigation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowClientSideNavigation) & __PropertyMask_bAllowClientSideNavigation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowClientSideNavigation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowClientSideNavigation) & ~__PropertyMask_bAllowClientSideNavigation) | (value ? __PropertyMask_bAllowClientSideNavigation : 0));
		}
	}

	public unsafe bool bShouldDiscardSubLevelNavData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldDiscardSubLevelNavData) & __PropertyMask_bShouldDiscardSubLevelNavData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldDiscardSubLevelNavData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldDiscardSubLevelNavData) & ~__PropertyMask_bShouldDiscardSubLevelNavData) | (value ? __PropertyMask_bShouldDiscardSubLevelNavData : 0));
		}
	}

	public unsafe bool bTickWhilePaused
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTickWhilePaused) & __PropertyMask_bTickWhilePaused) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTickWhilePaused) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTickWhilePaused) & ~__PropertyMask_bTickWhilePaused) | (value ? __PropertyMask_bTickWhilePaused : 0));
		}
	}

	public unsafe bool bSupportRebuilding
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportRebuilding) & __PropertyMask_bSupportRebuilding) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportRebuilding) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportRebuilding) & ~__PropertyMask_bSupportRebuilding) | (value ? __PropertyMask_bSupportRebuilding : 0));
		}
	}

	public unsafe bool bInitialBuildingLocked
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInitialBuildingLocked) & __PropertyMask_bInitialBuildingLocked) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInitialBuildingLocked) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInitialBuildingLocked) & ~__PropertyMask_bInitialBuildingLocked) | (value ? __PropertyMask_bInitialBuildingLocked : 0));
		}
	}

	public unsafe bool bSkipAgentHeightCheckWhenPickingNavData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipAgentHeightCheckWhenPickingNavData) & __PropertyMask_bSkipAgentHeightCheckWhenPickingNavData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipAgentHeightCheckWhenPickingNavData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipAgentHeightCheckWhenPickingNavData) & ~__PropertyMask_bSkipAgentHeightCheckWhenPickingNavData) | (value ? __PropertyMask_bSkipAgentHeightCheckWhenPickingNavData : 0));
		}
	}

	public unsafe bool bGenerateNavigationOnlyAroundNavigationInvokers
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateNavigationOnlyAroundNavigationInvokers) & __PropertyMask_bGenerateNavigationOnlyAroundNavigationInvokers) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateNavigationOnlyAroundNavigationInvokers) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateNavigationOnlyAroundNavigationInvokers) & ~__PropertyMask_bGenerateNavigationOnlyAroundNavigationInvokers) | (value ? __PropertyMask_bGenerateNavigationOnlyAroundNavigationInvokers : 0));
		}
	}

	public unsafe float ActiveTilesUpdateInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ActiveTilesUpdateInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ActiveTilesUpdateInterval) = value;
		}
	}

	public unsafe float DirtyAreaWarningSizeThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DirtyAreaWarningSizeThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DirtyAreaWarningSizeThreshold) = value;
		}
	}

	public unsafe bool bEnableNavMeshMultiPlatform
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) & __PropertyMask_bEnableNavMeshMultiPlatform) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) & ~__PropertyMask_bEnableNavMeshMultiPlatform) | (value ? __PropertyMask_bEnableNavMeshMultiPlatform : 0));
		}
	}

	public unsafe FBox BuildBounds
	{
		get
		{
			return *(FBox*)(NativePtr + __PropertyOffset_BuildBounds);
		}
		set
		{
			*(FBox*)(NativePtr + __PropertyOffset_BuildBounds) = value;
		}
	}

	public TArray<ANavigationData> NavDataSet
	{
		get
		{
			FastCheckIsValid();
			return _NavDataSet ?? (_NavDataSet = new TArray<ANavigationData>(NativePtr + __PropertyOffset_NavDataSet, this));
		}
		set
		{
			NavDataSet.CopyAssign(value);
		}
	}

	public TArray<ANavigationData> NavDataRegistrationQueue
	{
		get
		{
			FastCheckIsValid();
			return _NavDataRegistrationQueue ?? (_NavDataRegistrationQueue = new TArray<ANavigationData>(NativePtr + __PropertyOffset_NavDataRegistrationQueue, this));
		}
		set
		{
			NavDataRegistrationQueue.CopyAssign(value);
		}
	}

	public FOnNavDataGenericEvent OnNavDataRegisteredEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnNavDataRegisteredEvent ?? (_OnNavDataRegisteredEvent = new FOnNavDataGenericEvent(NativePtr + __PropertyOffset_OnNavDataRegisteredEvent, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnNavDataRegisteredEvent, value?.NativePtr ?? 0);
		}
	}

	public FOnNavDataGenericEvent OnNavigationGenerationFinishedDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnNavigationGenerationFinishedDelegate ?? (_OnNavigationGenerationFinishedDelegate = new FOnNavDataGenericEvent(NativePtr + __PropertyOffset_OnNavigationGenerationFinishedDelegate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnNavigationGenerationFinishedDelegate, value?.NativePtr ?? 0);
		}
	}

	public FOnCustomNavigationInitDone OnCustomNavigationInitDone
	{
		get
		{
			FastCheckIsValid();
			return _OnCustomNavigationInitDone ?? (_OnCustomNavigationInitDone = new FOnCustomNavigationInitDone(NativePtr + __PropertyOffset_OnCustomNavigationInitDone, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCustomNavigationInitDone, value?.NativePtr ?? 0);
		}
	}

	public unsafe float DirtyAreasUpdateFreq
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DirtyAreasUpdateFreq);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DirtyAreasUpdateFreq) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNavigationSystemV1()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNavigationSystemV1(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterNavigationInvoker(AActor? Invoker)
	{
		__UnregisterNavigationInvoker_Internal(NativePtr, Invoker?.NativePtr ?? IntPtr.Zero);
	}

	public static void SimpleMoveToLocation(AController? Controller, in FVector Goal)
	{
		__SimpleMoveToLocation_Internal(Controller?.NativePtr ?? IntPtr.Zero, in Goal);
	}

	public static void SimpleMoveToActor(AController? Controller, AActor? Goal)
	{
		__SimpleMoveToActor_Internal(Controller?.NativePtr ?? IntPtr.Zero, Goal?.NativePtr ?? IntPtr.Zero);
	}

	public void SetMaxSimultaneousTileGenerationJobsCount(int MaxNumberOfJobs)
	{
		__SetMaxSimultaneousTileGenerationJobsCount_Internal(NativePtr, MaxNumberOfJobs);
	}

	public static void SetGameLoadingFlag(UObject? WorldContextObject, bool bIsLoading)
	{
		__SetGameLoadingFlag_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, bIsLoading);
	}

	public void ResetMaxSimultaneousTileGenerationJobsCount()
	{
		__ResetMaxSimultaneousTileGenerationJobsCount_Internal(NativePtr);
	}

	public void RegisterNavigationInvoker(AActor? Invoker, float TileGenerationRadius = 3000f, float TileRemovalRadius = 5000f)
	{
		__RegisterNavigationInvoker_Internal(NativePtr, Invoker?.NativePtr ?? IntPtr.Zero, TileGenerationRadius, TileRemovalRadius);
	}

	public static FVector ProjectPointToNavigation(UObject? WorldContextObject, in FVector Point, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), FVector QueryExtent = default(FVector))
	{
		return __ProjectPointToNavigation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Point, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, QueryExtent);
	}

	public unsafe static bool NavigationRaycast(UObject? WorldContextObject, in FVector RayStart, in FVector RayEnd, ref FVector HitLocation, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), AController? Querier = null)
	{
		fixed (FVector* ptr = &HitLocation)
		{
			void* ptr2 = ptr;
			return __NavigationRaycast_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in RayStart, in RayEnd, ref HitLocation, FilterClass._NativePtr, Querier?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe static bool NavigationGetWaterDeep(UObject? WorldContextObject, in FVector Pos, in FVector Extend, ref float WaterTop, ref float WaterBottom, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (float* ptr = &WaterTop)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &WaterBottom)
			{
				void* ptr4 = ptr3;
				return __NavigationGetWaterDeep_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Pos, in Extend, ref WaterTop, ref WaterBottom, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
			}
		}
	}

	public unsafe static bool K2_ProjectPointToNavigation(UObject? WorldContextObject, in FVector Point, ref FVector ProjectedLocation, ANavigationData? NavData, TSubclassOf<UNavigationQueryFilter> FilterClass, FVector QueryExtent = default(FVector), float MaxError = -1f)
	{
		fixed (FVector* ptr = &ProjectedLocation)
		{
			void* ptr2 = ptr;
			return __K2_ProjectPointToNavigation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Point, ref ProjectedLocation, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, QueryExtent, MaxError);
		}
	}

	public static bool K2_ProjectPointMulti(UObject? WorldContextObject, in FVectorDouble Point, ref TArray<FVectorDouble>? ProjectedLocations, double MinZ, double MaxZ, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), FVectorDouble QueryExtent = default(FVectorDouble))
	{
		return __K2_ProjectPointMulti_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Point, (ProjectedLocations ?? new TArray<FVectorDouble>()).NativePtr, MinZ, MaxZ, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, QueryExtent);
	}

	public unsafe static bool K2_GetRandomReachablePointInRadius(UObject? WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (FVector* ptr = &RandomLocation)
		{
			void* ptr2 = ptr;
			return __K2_GetRandomReachablePointInRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, ref RandomLocation, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
		}
	}

	public unsafe static bool K2_GetRandomPointInNavigableRadius(UObject? WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (FVector* ptr = &RandomLocation)
		{
			void* ptr2 = ptr;
			return __K2_GetRandomPointInNavigableRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, ref RandomLocation, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
		}
	}

	public unsafe static bool K2_GetRandomLocationInNavigableRadius(UObject? WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (FVector* ptr = &RandomLocation)
		{
			void* ptr2 = ptr;
			return __K2_GetRandomLocationInNavigableRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, ref RandomLocation, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
		}
	}

	public static bool IsStraightReachable(UObject? WorldContextObject, in FVector PathStart, in FVector PathEnd, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), in FVector FinderHalfExtent = default(FVector))
	{
		return __IsStraightReachable_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, in FinderHalfExtent);
	}

	public static bool IsNavigationBeingBuiltOrLocked(UObject? WorldContextObject)
	{
		return __IsNavigationBeingBuiltOrLocked_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsNavigationBeingBuilt(UObject? WorldContextObject)
	{
		return __IsNavigationBeingBuilt_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsLevelInstanceNavDataEnabled()
	{
		return __IsLevelInstanceNavDataEnabled_Internal(NativePtr);
	}

	public static bool IsGameLoading(UObject? WorldContextObject)
	{
		return __IsGameLoading_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static void ImportNavPartitionTilesForVisualization(UObject? WorldContextObject)
	{
		__ImportNavPartitionTilesForVisualization_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public bool GetWorldInitDone()
	{
		return __GetWorldInitDone_Internal(NativePtr);
	}

	public unsafe bool GetWaterRegionInfoBelowLocation(in FVector Location, ref TArray<int>? OutWaterBodyIds, ref FVector OutWaterBottomLocation, float QueryDownDistance = 5000f)
	{
		fixed (FVector* ptr = &OutWaterBottomLocation)
		{
			void* ptr2 = ptr;
			return __GetWaterRegionInfoBelowLocation_Internal(NativePtr, in Location, (OutWaterBodyIds ?? new TArray<int>()).NativePtr, ref OutWaterBottomLocation, QueryDownDistance);
		}
	}

	public unsafe bool GetWaterDepthAtLocation(in FVector Location, ref float OutWaterDepth, ref float OutWaterBottomDepth, float QueryDownDistance = 5000f)
	{
		fixed (float* ptr = &OutWaterDepth)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutWaterBottomDepth)
			{
				void* ptr4 = ptr3;
				return __GetWaterDepthAtLocation_Internal(NativePtr, in Location, ref OutWaterDepth, ref OutWaterBottomDepth, QueryDownDistance);
			}
		}
	}

	public static FVector GetRandomReachablePointInRadius(UObject? WorldContextObject, in FVector Origin, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		return __GetRandomReachablePointInRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
	}

	public static FVector GetRandomPointInNavigableRadius(UObject? WorldContextObject, in FVector Origin, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		return __GetRandomPointInNavigableRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
	}

	public static UNavigationSystemV1? GetNavigationSystem(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationSystemV1>(__GetNavigationSystem_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static UNavigationPath? FindPathToLocationSynchronously(UObject? WorldContextObject, in FVector PathStart, in FVector PathEnd, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), bool bReturnPartial = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationPath>(__FindPathToLocationSynchronously_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, bReturnPartial));
	}

	public static UNavigationPath? FindPathToActorSynchronously(UObject? WorldContextObject, in FVector PathStart, AActor? GoalActor, float TetherDistance = 50f, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationPath>(__FindPathToActorSynchronously_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, GoalActor?.NativePtr ?? IntPtr.Zero, TetherDistance, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr));
	}

	public static UNavigationPath? FindLongPathToLocationSynchronously(UObject? WorldContextObject, in FVector PathStart, in FVector PathEnd, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationPath>(__FindLongPathToLocationSynchronously_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr));
	}

	public static bool DestroyStreamingDungeonNavSystem(UWorld? WorldOwner)
	{
		return __DestroyStreamingDungeonNavSystem_Internal(WorldOwner?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static bool D_NavigationGetWaterSurface(UObject? WorldContextObject, in FVectorDouble Pos, in FVectorDouble Extend, ref float WaterTop, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), float WaterBottomTolerance = 150f)
	{
		fixed (float* ptr = &WaterTop)
		{
			void* ptr2 = ptr;
			return __D_NavigationGetWaterSurface_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Pos, in Extend, ref WaterTop, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, WaterBottomTolerance);
		}
	}

	public unsafe static bool D_NavigationGetWaterDeep(UObject? WorldContextObject, in FVectorDouble Pos, in FVectorDouble Extend, ref float WaterTop, ref float WaterBottom, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (float* ptr = &WaterTop)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &WaterBottom)
			{
				void* ptr4 = ptr3;
				return __D_NavigationGetWaterDeep_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Pos, in Extend, ref WaterTop, ref WaterBottom, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
			}
		}
	}

	public unsafe static bool D_K2_ProjectPointToNavigation(UObject? WorldContextObject, in FVectorDouble Point, ref FVectorDouble ProjectedLocation, ANavigationData? NavData, TSubclassOf<UNavigationQueryFilter> FilterClass, FVectorDouble QueryExtent = default(FVectorDouble), double MaxError = -1.0)
	{
		fixed (FVectorDouble* ptr = &ProjectedLocation)
		{
			void* ptr2 = ptr;
			return __D_K2_ProjectPointToNavigation_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Point, ref ProjectedLocation, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, QueryExtent, MaxError);
		}
	}

	public unsafe static bool D_K2_GetRandomLocationInNavigableRadius(UObject? WorldContextObject, in FVectorDouble Origin, ref FVectorDouble RandomLocation, float Radius, ANavigationData? NavData = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>))
	{
		fixed (FVectorDouble* ptr = &RandomLocation)
		{
			void* ptr2 = ptr;
			return __D_K2_GetRandomLocationInNavigableRadius_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Origin, ref RandomLocation, Radius, NavData?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr);
		}
	}

	public static bool D_IsStraightReachable(UObject? WorldContextObject, in FVectorDouble PathStart, in FVectorDouble PathEnd, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), in FVectorDouble FinderHalfExtent = default(FVectorDouble))
	{
		return __D_IsStraightReachable_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, in FinderHalfExtent);
	}

	public unsafe static bool D_GetNearestPolyAreaID(UObject? WorldContextObject, in FVectorDouble Point, FVectorDouble QueryExtent, ref int AreaID, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), ANavigationData? NavData = null, UObject? Querier = null)
	{
		fixed (int* ptr = &AreaID)
		{
			void* ptr2 = ptr;
			return __D_GetNearestPolyAreaID_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in Point, QueryExtent, ref AreaID, FilterClass._NativePtr, NavData?.NativePtr ?? IntPtr.Zero, Querier?.NativePtr ?? IntPtr.Zero);
		}
	}

	public static UNavigationPath? D_FindPathToLocationSynchronously(UObject? WorldContextObject, in FVectorDouble PathStart, in FVectorDouble PathEnd, AActor? PathfindingContext = null, TSubclassOf<UNavigationQueryFilter> FilterClass = default(TSubclassOf<UNavigationQueryFilter>), bool bReturnPartial = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationPath>(__D_FindPathToLocationSynchronously_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in PathStart, in PathEnd, PathfindingContext?.NativePtr ?? IntPtr.Zero, FilterClass._NativePtr, bReturnPartial));
	}

	public static bool CreateAndUseStreamingDungeonNavSystem(UWorld? WPWorld, UWorld? DungeonWorld, UNavigationSystemConfig? NavigationSystemConfig)
	{
		return __CreateAndUseStreamingDungeonNavSystem_Internal(WPWorld?.NativePtr ?? IntPtr.Zero, DungeonWorld?.NativePtr ?? IntPtr.Zero, NavigationSystemConfig?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterNavigationInvoker_Internal(nint @this, nint Invoker);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimpleMoveToLocation_Internal(nint Controller, in FVector Goal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimpleMoveToActor_Internal(nint Controller, nint Goal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxSimultaneousTileGenerationJobsCount_Internal(nint @this, int MaxNumberOfJobs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGameLoadingFlag_Internal(nint WorldContextObject, bool bIsLoading);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetMaxSimultaneousTileGenerationJobsCount_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterNavigationInvoker_Internal(nint @this, nint Invoker, float TileGenerationRadius, float TileRemovalRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __ProjectPointToNavigation_Internal(nint WorldContextObject, in FVector Point, nint NavData, nint FilterClass, FVector QueryExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NavigationRaycast_Internal(nint WorldContextObject, in FVector RayStart, in FVector RayEnd, ref FVector HitLocation, nint FilterClass, nint Querier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __NavigationGetWaterDeep_Internal(nint WorldContextObject, in FVector Pos, in FVector Extend, ref float WaterTop, ref float WaterBottom, nint PathfindingContext, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_ProjectPointToNavigation_Internal(nint WorldContextObject, in FVector Point, ref FVector ProjectedLocation, nint NavData, nint FilterClass, FVector QueryExtent, float MaxError);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_ProjectPointMulti_Internal(nint WorldContextObject, in FVectorDouble Point, nint ProjectedLocations, double MinZ, double MaxZ, nint NavData, nint FilterClass, FVectorDouble QueryExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_GetRandomReachablePointInRadius_Internal(nint WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_GetRandomPointInNavigableRadius_Internal(nint WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __K2_GetRandomLocationInNavigableRadius_Internal(nint WorldContextObject, in FVector Origin, ref FVector RandomLocation, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStraightReachable_Internal(nint WorldContextObject, in FVector PathStart, in FVector PathEnd, nint PathfindingContext, nint FilterClass, in FVector FinderHalfExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNavigationBeingBuiltOrLocked_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNavigationBeingBuilt_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLevelInstanceNavDataEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGameLoading_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ImportNavPartitionTilesForVisualization_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWorldInitDone_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWaterRegionInfoBelowLocation_Internal(nint @this, in FVector Location, nint OutWaterBodyIds, ref FVector OutWaterBottomLocation, float QueryDownDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetWaterDepthAtLocation_Internal(nint @this, in FVector Location, ref float OutWaterDepth, ref float OutWaterBottomDepth, float QueryDownDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRandomReachablePointInRadius_Internal(nint WorldContextObject, in FVector Origin, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRandomPointInNavigableRadius_Internal(nint WorldContextObject, in FVector Origin, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNavigationSystem_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindPathToLocationSynchronously_Internal(nint WorldContextObject, in FVector PathStart, in FVector PathEnd, nint PathfindingContext, nint FilterClass, bool bReturnPartial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindPathToActorSynchronously_Internal(nint WorldContextObject, in FVector PathStart, nint GoalActor, float TetherDistance, nint PathfindingContext, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __FindLongPathToLocationSynchronously_Internal(nint WorldContextObject, in FVector PathStart, in FVector PathEnd, nint PathfindingContext, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __DestroyStreamingDungeonNavSystem_Internal(nint WorldOwner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_NavigationGetWaterSurface_Internal(nint WorldContextObject, in FVectorDouble Pos, in FVectorDouble Extend, ref float WaterTop, nint PathfindingContext, nint FilterClass, float WaterBottomTolerance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_NavigationGetWaterDeep_Internal(nint WorldContextObject, in FVectorDouble Pos, in FVectorDouble Extend, ref float WaterTop, ref float WaterBottom, nint PathfindingContext, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_ProjectPointToNavigation_Internal(nint WorldContextObject, in FVectorDouble Point, ref FVectorDouble ProjectedLocation, nint NavData, nint FilterClass, FVectorDouble QueryExtent, double MaxError);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_K2_GetRandomLocationInNavigableRadius_Internal(nint WorldContextObject, in FVectorDouble Origin, ref FVectorDouble RandomLocation, float Radius, nint NavData, nint FilterClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_IsStraightReachable_Internal(nint WorldContextObject, in FVectorDouble PathStart, in FVectorDouble PathEnd, nint PathfindingContext, nint FilterClass, in FVectorDouble FinderHalfExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_GetNearestPolyAreaID_Internal(nint WorldContextObject, in FVectorDouble Point, FVectorDouble QueryExtent, ref int AreaID, nint FilterClass, nint NavData, nint Querier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_FindPathToLocationSynchronously_Internal(nint WorldContextObject, in FVectorDouble PathStart, in FVectorDouble PathEnd, nint PathfindingContext, nint FilterClass, bool bReturnPartial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CreateAndUseStreamingDungeonNavSystem_Internal(nint WPWorld, nint DungeonWorld, nint NavigationSystemConfig);

	static UNavigationSystemV1()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.NavigationSystemV1");
	}

	protected UNavigationSystemV1(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
