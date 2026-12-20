using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/Engine.StreamingSourceShape")]
[UnrealStructLayout(44, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 44)]
public class FStreamingSourceShape : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.StreamingSourceShape";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bUseGridLoadingRange;

	internal static int __PropertyOffset_LoadingRangeScale;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_bIsSector;

	internal static int __PropertyOffset_SectorAngle;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Rotation;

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

	public unsafe float LoadingRangeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LoadingRangeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LoadingRangeScale) = value;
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

	public unsafe bool bIsSector
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsSector);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsSector) = value;
		}
	}

	public unsafe float SectorAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SectorAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SectorAngle) = value;
		}
	}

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

	public unsafe FRotator Rotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_Rotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_Rotation) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.StreamingSourceShape", ref _ScriptStructPtr);
	}

	public FStreamingSourceShape()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FStreamingSourceShape(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FStreamingSourceShape(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FStreamingSourceShape(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FStreamingSourceShape(Pointer, MemoryOwner);
	}
}
