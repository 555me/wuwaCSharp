using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMidiNoteOnOff")]
[UnrealStructLayout(4, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 4)]
public class FAkMidiNoteOnOff : FAkMidiEventBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkMidiNoteOnOff";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Note;

	internal static int __PropertyOffset_Velocity;

	public unsafe byte Note
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_Note);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_Note) = value;
		}
	}

	public unsafe byte Velocity
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_Velocity);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_Velocity) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AkAudio.AkMidiNoteOnOff", ref _ScriptStructPtr);
	}

	public FAkMidiNoteOnOff()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAkMidiNoteOnOff(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAkMidiNoteOnOff(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAkMidiNoteOnOff(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAkMidiNoteOnOff(Pointer, MemoryOwner);
	}
}
