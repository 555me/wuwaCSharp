using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.CachedInputState")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FCachedInputState : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.CachedInputState";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PressEventTime;

	internal static int __PropertyOffset_ReleaseEventTime;

	internal static int __PropertyOffset_bFinalState;

	public unsafe float PressEventTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PressEventTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PressEventTime) = value;
		}
	}

	public unsafe float ReleaseEventTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReleaseEventTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReleaseEventTime) = value;
		}
	}

	public unsafe bool bFinalState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bFinalState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bFinalState) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.CachedInputState", ref _ScriptStructPtr);
	}

	public FCachedInputState()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCachedInputState(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCachedInputState(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCachedInputState(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCachedInputState(Pointer, MemoryOwner);
	}
}
