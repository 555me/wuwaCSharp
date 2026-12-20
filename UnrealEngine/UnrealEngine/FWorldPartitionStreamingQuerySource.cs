#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldPartitionStreamingQuerySource")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 224)]
public class FWorldPartitionStreamingQuerySource : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.WorldPartitionStreamingQuerySource";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_bUseGridLoadingRange;

	internal static int __PropertyOffset_bEnableDataLayerTest;

	internal static int __PropertyOffset_DataLayers;

	private TSet<FName>? _DataLayers;

	internal static int __PropertyOffset_bDataLayersOnly;

	internal static int __PropertyOffset_bSpatialQuery;

	internal static int __PropertyOffset_TargetGrids;

	private TSet<FName>? _TargetGrids;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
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

	public unsafe bool bUseGridLoadingRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseGridLoadingRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseGridLoadingRange) = value;
		}
	}

	public unsafe bool bEnableDataLayerTest
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableDataLayerTest);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableDataLayerTest) = value;
		}
	}

	public TSet<FName> DataLayers
	{
		get
		{
			FastCheckIsValid();
			return _DataLayers ?? (_DataLayers = new TSet<FName>(NativePtr + __PropertyOffset_DataLayers, MemoryOwner ?? this));
		}
		set
		{
			DataLayers.CopyAssign(value);
		}
	}

	public unsafe bool bDataLayersOnly
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDataLayersOnly);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDataLayersOnly) = value;
		}
	}

	public unsafe bool bSpatialQuery
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSpatialQuery);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSpatialQuery) = value;
		}
	}

	public TSet<FName> TargetGrids
	{
		get
		{
			FastCheckIsValid();
			return _TargetGrids ?? (_TargetGrids = new TSet<FName>(NativePtr + __PropertyOffset_TargetGrids, MemoryOwner ?? this));
		}
		set
		{
			TargetGrids.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.WorldPartitionStreamingQuerySource", ref _ScriptStructPtr);
	}

	public FWorldPartitionStreamingQuerySource()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FWorldPartitionStreamingQuerySource(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FWorldPartitionStreamingQuerySource(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FWorldPartitionStreamingQuerySource(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FWorldPartitionStreamingQuerySource(Pointer, MemoryOwner);
	}
}
