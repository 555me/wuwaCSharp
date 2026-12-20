using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameNote")]
[UnrealStructLayout(32, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FKuroRhythmGameNote : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameNote";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Beat;

	internal static int __PropertyOffset_NoteType;

	internal static int __PropertyOffset_TrackIndex;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_Critical;

	internal static int __PropertyOffset_bHit;

	internal static int __PropertyOffset_EventValue;

	internal static int __PropertyOffset_AbsoluteTime;

	internal static int __PropertyOffset_AbsoluteEndTime;

	public unsafe float Beat
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Beat);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Beat) = value;
		}
	}

	public unsafe EKuroRhythmGameNoteType NoteType
	{
		get
		{
			return *(EKuroRhythmGameNoteType*)(NativePtr + __PropertyOffset_NoteType);
		}
		set
		{
			*(EKuroRhythmGameNoteType*)(NativePtr + __PropertyOffset_NoteType) = value;
		}
	}

	public unsafe int TrackIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TrackIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TrackIndex) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool Critical
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Critical);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Critical) = value;
		}
	}

	public unsafe bool bHit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHit) = value;
		}
	}

	public unsafe float EventValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EventValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EventValue) = value;
		}
	}

	public unsafe float AbsoluteTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AbsoluteTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AbsoluteTime) = value;
		}
	}

	public unsafe float AbsoluteEndTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AbsoluteEndTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AbsoluteEndTime) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmGameNote", ref _ScriptStructPtr);
	}

	public FKuroRhythmGameNote()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmGameNote(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmGameNote(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmGameNote(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmGameNote(Pointer, MemoryOwner);
	}
}
