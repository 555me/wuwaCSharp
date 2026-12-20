#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.FindFloorResult")]
[UnrealStructLayout(160, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 160)]
public class FFindFloorResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.FindFloorResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bBlockingHit;

	internal static byte __PropertyMask_bBlockingHit;

	internal static int __PropertyOffset_bWalkableFloor;

	internal static byte __PropertyMask_bWalkableFloor;

	internal static int __PropertyOffset_bLineTrace;

	internal static byte __PropertyMask_bLineTrace;

	internal static int __PropertyOffset_FloorDist;

	internal static int __PropertyOffset_LineDist;

	internal static int __PropertyOffset_HitResult;

	private FHitResult? _HitResult;

	public unsafe bool bBlockingHit
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bBlockingHit) & __PropertyMask_bBlockingHit) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bBlockingHit) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bBlockingHit) & ~__PropertyMask_bBlockingHit) | (value ? __PropertyMask_bBlockingHit : 0));
		}
	}

	public unsafe bool bWalkableFloor
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWalkableFloor) & __PropertyMask_bWalkableFloor) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWalkableFloor) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWalkableFloor) & ~__PropertyMask_bWalkableFloor) | (value ? __PropertyMask_bWalkableFloor : 0));
		}
	}

	public unsafe bool bLineTrace
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLineTrace) & __PropertyMask_bLineTrace) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLineTrace) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLineTrace) & ~__PropertyMask_bLineTrace) | (value ? __PropertyMask_bLineTrace : 0));
		}
	}

	public unsafe float FloorDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FloorDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FloorDist) = value;
		}
	}

	public unsafe float LineDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LineDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LineDist) = value;
		}
	}

	public FHitResult HitResult
	{
		get
		{
			FastCheckIsValid();
			return _HitResult ?? (_HitResult = new FHitResult(NativePtr + __PropertyOffset_HitResult, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), NativePtr + __PropertyOffset_HitResult, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.FindFloorResult", ref _ScriptStructPtr);
	}

	public FFindFloorResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FFindFloorResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FFindFloorResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FFindFloorResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FFindFloorResult(Pointer, MemoryOwner);
	}
}
