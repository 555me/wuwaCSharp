using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxMultiplayerPrivilegeResult")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FXboxMultiplayerPrivilegeResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxMultiplayerPrivilegeResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bHasPrivilege;

	internal static int __PropertyOffset_HResult;

	internal static int __PropertyOffset_DenyReason;

	public unsafe bool bHasPrivilege
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasPrivilege);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasPrivilege) = value;
		}
	}

	public unsafe int HResult
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_HResult);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_HResult) = value;
		}
	}

	public unsafe int DenyReason
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DenyReason);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DenyReason) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxMultiplayerPrivilegeResult", ref _ScriptStructPtr);
	}

	public FXboxMultiplayerPrivilegeResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxMultiplayerPrivilegeResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxMultiplayerPrivilegeResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxMultiplayerPrivilegeResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxMultiplayerPrivilegeResult(Pointer, MemoryOwner);
	}
}
