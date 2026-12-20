using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkMidiEventBase")]
[UnrealStructLayout(2, 1, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 2)]
public class FAkMidiEventBase : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AkAudio.AkMidiEventBase";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_Chan;

	public unsafe EAkMidiEventType Type
	{
		get
		{
			return *(EAkMidiEventType*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(EAkMidiEventType*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public unsafe byte Chan
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_Chan);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_Chan) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AkAudio.AkMidiEventBase", ref _ScriptStructPtr);
	}

	public FAkMidiEventBase()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAkMidiEventBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAkMidiEventBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAkMidiEventBase(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAkMidiEventBase(Pointer, MemoryOwner);
	}
}
