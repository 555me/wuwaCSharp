using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/MovieSceneTracks.MovieSceneMechanismEvent")]
[UnrealStructLayout(40, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FMovieSceneMechanismEvent : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/MovieSceneTracks.MovieSceneMechanismEvent";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bAnimNotifyState;

	internal static int __PropertyOffset_EventNotifyType;

	internal static int __PropertyOffset_EventNotifyStateType;

	internal static int __PropertyOffset_EventName;

	public unsafe bool bAnimNotifyState
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAnimNotifyState);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAnimNotifyState) = value;
		}
	}

	public unsafe FName EventNotifyType
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EventNotifyType);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EventNotifyType) = value;
		}
	}

	public unsafe FName EventNotifyStateType
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EventNotifyStateType);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EventNotifyStateType) = value;
		}
	}

	public unsafe FName EventName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_EventName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_EventName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/MovieSceneTracks.MovieSceneMechanismEvent", ref _ScriptStructPtr);
	}

	public FMovieSceneMechanismEvent()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMovieSceneMechanismEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMovieSceneMechanismEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMovieSceneMechanismEvent(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMovieSceneMechanismEvent(Pointer, MemoryOwner);
	}
}
