using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/KuroInput.InputModeReply")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FInputModeReply : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroInput.InputModeReply";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_HandleID;

	internal static int __PropertyOffset_Reason;

	internal static int __PropertyOffset_IsLockMouseToViewport;

	internal static int __PropertyOffset_IsHideCursorDuringCapture;

	public unsafe int HandleID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HandleID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HandleID) = value;
		}
	}

	public unsafe string Reason
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Reason));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Reason), value);
		}
	}

	public unsafe bool IsLockMouseToViewport
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsLockMouseToViewport);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsLockMouseToViewport) = value;
		}
	}

	public unsafe bool IsHideCursorDuringCapture
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsHideCursorDuringCapture);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsHideCursorDuringCapture) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInput.InputModeReply", ref _ScriptStructPtr);
	}

	public FInputModeReply()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FInputModeReply(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FInputModeReply(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FInputModeReply(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FInputModeReply(Pointer, MemoryOwner);
	}
}
