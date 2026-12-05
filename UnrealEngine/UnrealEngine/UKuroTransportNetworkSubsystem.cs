using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroTransportNetworkSubsystem")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 64)]
public class UKuroTransportNetworkSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroTransportNetworkSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTransportNetworkSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTransportNetworkSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetRoadwayEnable(TArray<int>? RoadwayIds, bool bEnable)
	{
		__SetRoadwayEnable_Internal(NativePtr, (RoadwayIds ?? new TArray<int>()).NativePtr, bEnable);
	}

	public void InitTransportNetwork()
	{
		__InitTransportNetwork_Internal(NativePtr);
	}

	public bool GetRoadwaysAtSameIntersection(int InstersectionId, ref TArray<int>? OutputRoads)
	{
		return __GetRoadwaysAtSameIntersection_Internal(NativePtr, InstersectionId, (OutputRoads ?? new TArray<int>()).NativePtr);
	}

	public UKuroRoadwayIntersection? GetRoadWayIntersection(int RoadwayId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadwayIntersection>(__GetRoadWayIntersection_Internal(NativePtr, RoadwayId));
	}

	public UKuroRoadway? GetRoadWay(int RoadwayId)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(__GetRoadWay_Internal(NativePtr, RoadwayId));
	}

	public int GetIntersectionId(int RoadwayId)
	{
		return __GetIntersectionId_Internal(NativePtr, RoadwayId);
	}

	public bool GetCrossingRoads(int RoadwayId, ref TArray<int>? OutputCrossingRoads)
	{
		return __GetCrossingRoads_Internal(NativePtr, RoadwayId, (OutputCrossingRoads ?? new TArray<int>()).NativePtr);
	}

	public UAutopilotRoute? GetAssembleAutopilotRoute(TArray<int>? RoadwayIds, bool bClosedLoop = true, bool bDebugDraw = false, float DebugLifeTime = 60f)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UAutopilotRoute>(__GetAssembleAutopilotRoute_Internal(NativePtr, (RoadwayIds ?? new TArray<int>()).NativePtr, bClosedLoop, bDebugDraw, DebugLifeTime));
	}

	public unsafe UKuroRoadway? D_GetNearestRoadwayAtWorldPosition(FVectorDouble WorldPosition, ref FVectorDouble OutputNearestPosition, ref float OutputNearestPointKey, ref float OutputDistance, bool bForAutopilot = true, int MaxSearExtent = 5000)
	{
		fixed (FVectorDouble* ptr = &OutputNearestPosition)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutputNearestPointKey)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &OutputDistance)
				{
					void* ptr6 = ptr5;
					return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(__D_GetNearestRoadwayAtWorldPosition_Internal(NativePtr, WorldPosition, ref OutputNearestPosition, ref OutputNearestPointKey, ref OutputDistance, bForAutopilot, MaxSearExtent));
				}
			}
		}
	}

	public unsafe float D_FindPathForAutopilotRoute(FVectorDouble Source, FVectorDouble Destination, ref FVectorDouble RoadStartPoint, ref FVectorDouble RoadEndPoint, ref TArray<UKuroRoadway>? OutputPaths, bool bDebugDraw = false, float DebugLifeTime = 60f)
	{
		fixed (FVectorDouble* ptr = &RoadStartPoint)
		{
			void* ptr2 = ptr;
			fixed (FVectorDouble* ptr3 = &RoadEndPoint)
			{
				void* ptr4 = ptr3;
				return __D_FindPathForAutopilotRoute_Internal(NativePtr, Source, Destination, ref RoadStartPoint, ref RoadEndPoint, (OutputPaths ?? new TArray<UKuroRoadway>()).NativePtr, bDebugDraw, DebugLifeTime);
			}
		}
	}

	public unsafe void D_FindPath(FVectorDouble Source, FVectorDouble Destination, ref FVectorDouble RoadStartPoint, ref FVectorDouble RoadEndPoint, ref TArray<UKuroRoadway>? OutputPaths, bool bDebugDraw = false, float DebugLifeTime = 60f)
	{
		fixed (FVectorDouble* ptr = &RoadStartPoint)
		{
			void* ptr2 = ptr;
			fixed (FVectorDouble* ptr3 = &RoadEndPoint)
			{
				void* ptr4 = ptr3;
				__D_FindPath_Internal(NativePtr, Source, Destination, ref RoadStartPoint, ref RoadEndPoint, (OutputPaths ?? new TArray<UKuroRoadway>()).NativePtr, bDebugDraw, DebugLifeTime);
			}
		}
	}

	public void CleanUpTransportNetwork()
	{
		__CleanUpTransportNetwork_Internal(NativePtr);
	}

	public void AddRoadwayData(ref FRoadwayCreateParam? Param)
	{
		__AddRoadwayData_Internal(NativePtr, (Param ?? new FRoadwayCreateParam()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRoadwayEnable_Internal(nint @this, nint RoadwayIds, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitTransportNetwork_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetRoadwaysAtSameIntersection_Internal(nint @this, int InstersectionId, nint OutputRoads);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRoadWayIntersection_Internal(nint @this, int RoadwayId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRoadWay_Internal(nint @this, int RoadwayId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIntersectionId_Internal(nint @this, int RoadwayId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCrossingRoads_Internal(nint @this, int RoadwayId, nint OutputCrossingRoads);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAssembleAutopilotRoute_Internal(nint @this, nint RoadwayIds, bool bClosedLoop, bool bDebugDraw, float DebugLifeTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_GetNearestRoadwayAtWorldPosition_Internal(nint @this, FVectorDouble WorldPosition, ref FVectorDouble OutputNearestPosition, ref float OutputNearestPointKey, ref float OutputDistance, bool bForAutopilot, int MaxSearExtent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindPathForAutopilotRoute_Internal(nint @this, FVectorDouble Source, FVectorDouble Destination, ref FVectorDouble RoadStartPoint, ref FVectorDouble RoadEndPoint, nint OutputPaths, bool bDebugDraw, float DebugLifeTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_FindPath_Internal(nint @this, FVectorDouble Source, FVectorDouble Destination, ref FVectorDouble RoadStartPoint, ref FVectorDouble RoadEndPoint, nint OutputPaths, bool bDebugDraw, float DebugLifeTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanUpTransportNetwork_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddRoadwayData_Internal(nint @this, nint Param);

	static UKuroTransportNetworkSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroTransportNetworkSubsystem");
	}

	protected UKuroTransportNetworkSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
