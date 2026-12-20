using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.AutomationEvent")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FAutomationEvent : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.AutomationEvent";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_Message;

	internal static int __PropertyOffset_Context;

	internal static int __PropertyOffset_Artifact;

	public unsafe EAutomationEventType Type
	{
		get
		{
			return *(EAutomationEventType*)(NativePtr + __PropertyOffset_Type);
		}
		set
		{
			*(EAutomationEventType*)(NativePtr + __PropertyOffset_Type) = value;
		}
	}

	public unsafe string Message
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Message));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Message), value);
		}
	}

	public unsafe string Context
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Context));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Context), value);
		}
	}

	public unsafe FGuid Artifact
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_Artifact);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_Artifact) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.AutomationEvent", ref _ScriptStructPtr);
	}

	public FAutomationEvent()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAutomationEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAutomationEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAutomationEvent(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAutomationEvent(Pointer, MemoryOwner);
	}
}
