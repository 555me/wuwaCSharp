using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/SequenceDialogue.SpineData")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FSpineData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SequenceDialogue.SpineData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_NeedLoop;

	public unsafe string Name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Name), value);
		}
	}

	public unsafe bool NeedLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_NeedLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_NeedLoop) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SequenceDialogue.SpineData", ref _ScriptStructPtr);
	}

	public FSpineData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSpineData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSpineData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSpineData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSpineData(Pointer, MemoryOwner);
	}
}
