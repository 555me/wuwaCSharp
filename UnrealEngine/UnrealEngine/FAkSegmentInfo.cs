using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkSegmentInfo")]
[UnrealStructLayout(36, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 36)]
public class FAkSegmentInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AkAudio.AkSegmentInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CurrentPosition;

	internal static int __PropertyOffset_PreEntryDuration;

	internal static int __PropertyOffset_ActiveDuration;

	internal static int __PropertyOffset_PostExitDuration;

	internal static int __PropertyOffset_RemainingLookAheadTime;

	internal static int __PropertyOffset_BeatDuration;

	internal static int __PropertyOffset_BarDuration;

	internal static int __PropertyOffset_GridDuration;

	internal static int __PropertyOffset_GridOffset;

	public unsafe int CurrentPosition
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentPosition);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentPosition) = value;
		}
	}

	public unsafe int PreEntryDuration
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PreEntryDuration);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PreEntryDuration) = value;
		}
	}

	public unsafe int ActiveDuration
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ActiveDuration);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ActiveDuration) = value;
		}
	}

	public unsafe int PostExitDuration
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PostExitDuration);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PostExitDuration) = value;
		}
	}

	public unsafe int RemainingLookAheadTime
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RemainingLookAheadTime);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RemainingLookAheadTime) = value;
		}
	}

	public unsafe float BeatDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BeatDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BeatDuration) = value;
		}
	}

	public unsafe float BarDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BarDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BarDuration) = value;
		}
	}

	public unsafe float GridDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridDuration) = value;
		}
	}

	public unsafe float GridOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GridOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GridOffset) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AkAudio.AkSegmentInfo", ref _ScriptStructPtr);
	}

	public FAkSegmentInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAkSegmentInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAkSegmentInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAkSegmentInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAkSegmentInfo(Pointer, MemoryOwner);
	}
}
