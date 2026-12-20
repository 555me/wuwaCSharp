#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.AutomationExecutionEntry")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FAutomationExecutionEntry : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.AutomationExecutionEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Event;

	private FAutomationEvent? _Event;

	internal static int __PropertyOffset_Filename;

	internal static int __PropertyOffset_LineNumber;

	internal static int __PropertyOffset_Timestamp;

	private FDateTime? _Timestamp;

	public FAutomationEvent Event
	{
		get
		{
			FastCheckIsValid();
			return _Event ?? (_Event = new FAutomationEvent(NativePtr + __PropertyOffset_Event, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FAutomationEvent.StaticStruct(), NativePtr + __PropertyOffset_Event, value.NativePtr);
		}
	}

	public unsafe string Filename
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Filename));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Filename), value);
		}
	}

	public unsafe int LineNumber
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LineNumber);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LineNumber) = value;
		}
	}

	public FDateTime Timestamp
	{
		get
		{
			FastCheckIsValid();
			return _Timestamp ?? (_Timestamp = new FDateTime(NativePtr + __PropertyOffset_Timestamp, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FDateTime.StaticStruct(), NativePtr + __PropertyOffset_Timestamp, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.AutomationExecutionEntry", ref _ScriptStructPtr);
	}

	public FAutomationExecutionEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAutomationExecutionEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAutomationExecutionEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAutomationExecutionEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAutomationExecutionEntry(Pointer, MemoryOwner);
	}
}
