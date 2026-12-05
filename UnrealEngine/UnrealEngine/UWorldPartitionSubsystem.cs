using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldPartitionSubsystem")]
[UnrealStructLayout(1152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1152)]
public class UWorldPartitionSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.WorldPartitionSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWorldPartitionSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWorldPartitionSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe void SetStreamingEnable(bool StreamingEnable, string Reason = "")
	{
		FString Reason2 = FString.AllocTemp(Reason);
		__SetStreamingEnable_Internal(NativePtr, StreamingEnable, in Reason2);
		FString.NativeDestruct(&Reason2);
	}

	public void ReloadActorStreamingCells()
	{
		__ReloadActorStreamingCells_Internal(NativePtr);
	}

	public void MarkActorStreamingCellsDirty(UWorld? InWorld, ref TArray<FName>? ModifiedActors)
	{
		__MarkActorStreamingCellsDirty_Internal(NativePtr, InWorld?.NativePtr ?? IntPtr.Zero, (ModifiedActors ?? new TArray<FName>()).NativePtr);
	}

	public bool IsStreamingEnable()
	{
		return __IsStreamingEnable_Internal(NativePtr);
	}

	public bool IsStreamingCompletedWithPhysicsReady(EWorldPartitionRuntimeCellState QueryState, in TArray<FWorldPartitionStreamingQuerySource>? QuerySources)
	{
		return __IsStreamingCompletedWithPhysicsReady_Internal(NativePtr, QueryState, (QuerySources ?? new TArray<FWorldPartitionStreamingQuerySource>()).NativePtr);
	}

	public unsafe bool IsStreamingCompleted(EWorldPartitionRuntimeCellState QueryState, in TArray<FWorldPartitionStreamingQuerySource>? QuerySources, bool bReturnCellDetail, ref int CellNum, ref int MatchCellNum, bool bExactState, bool bEnableDataLayerTest = false)
	{
		fixed (int* ptr = &CellNum)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &MatchCellNum)
			{
				void* ptr4 = ptr3;
				return __IsStreamingCompleted_Internal(NativePtr, QueryState, (QuerySources ?? new TArray<FWorldPartitionStreamingQuerySource>()).NativePtr, bReturnCellDetail, ref CellNum, ref MatchCellNum, bExactState, bEnableDataLayerTest);
			}
		}
	}

	public bool IsRenderAssetsStreamingCompletedForQuerySources(in TArray<FWorldPartitionStreamingQuerySource>? QuerySources, bool bIgnoreQuerySource, bool bQueryMeshOnly, bool bForceStopQuery)
	{
		return __IsRenderAssetsStreamingCompletedForQuerySources_Internal(NativePtr, (QuerySources ?? new TArray<FWorldPartitionStreamingQuerySource>()).NativePtr, bIgnoreQuerySource, bQueryMeshOnly, bForceStopQuery);
	}

	public bool IsRenderAssetsStreamingCompleted(in FWorldPartitionStreamingQuerySource? QuerySource, bool bIgnoreQuerySource, bool bQueryMeshOnly, bool bForceStopQuery)
	{
		return __IsRenderAssetsStreamingCompleted_Internal(NativePtr, (QuerySource ?? new FWorldPartitionStreamingQuerySource()).NativePtr, bIgnoreQuerySource, bQueryMeshOnly, bForceStopQuery);
	}

	public bool IsAllStreamingCompleted(bool bWaitForLevelInstanceWP = true)
	{
		return __IsAllStreamingCompleted_Internal(NativePtr, bWaitForLevelInstanceWP);
	}

	public void FlushUnloadingStreamingCells()
	{
		__FlushUnloadingStreamingCells_Internal(NativePtr);
	}

	public void D_AddOrRemoveRenderAssetsQueryViewInfo(in FVectorDouble ViewOrigin, float Duration = 0f, float BoostFactor = 1.2f)
	{
		__D_AddOrRemoveRenderAssetsQueryViewInfo_Internal(NativePtr, in ViewOrigin, Duration, BoostFactor);
	}

	public void AddOrRemoveRenderAssetsQueryViewInfo(in FVector ViewOrigin, float Duration = 0f, float BoostFactor = 1.2f)
	{
		__AddOrRemoveRenderAssetsQueryViewInfo_Internal(NativePtr, in ViewOrigin, Duration, BoostFactor);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStreamingEnable_Internal(nint @this, bool StreamingEnable, in FString Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReloadActorStreamingCells_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkActorStreamingCellsDirty_Internal(nint @this, nint InWorld, nint ModifiedActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingCompletedWithPhysicsReady_Internal(nint @this, EWorldPartitionRuntimeCellState QueryState, nint QuerySources);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingCompleted_Internal(nint @this, EWorldPartitionRuntimeCellState QueryState, nint QuerySources, bool bReturnCellDetail, ref int CellNum, ref int MatchCellNum, bool bExactState, bool bEnableDataLayerTest);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRenderAssetsStreamingCompletedForQuerySources_Internal(nint @this, nint QuerySources, bool bIgnoreQuerySource, bool bQueryMeshOnly, bool bForceStopQuery);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRenderAssetsStreamingCompleted_Internal(nint @this, nint QuerySource, bool bIgnoreQuerySource, bool bQueryMeshOnly, bool bForceStopQuery);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsAllStreamingCompleted_Internal(nint @this, bool bWaitForLevelInstanceWP);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushUnloadingStreamingCells_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_AddOrRemoveRenderAssetsQueryViewInfo_Internal(nint @this, in FVectorDouble ViewOrigin, float Duration, float BoostFactor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddOrRemoveRenderAssetsQueryViewInfo_Internal(nint @this, in FVector ViewOrigin, float Duration, float BoostFactor);

	static UWorldPartitionSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldPartitionSubsystem");
	}

	protected UWorldPartitionSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
