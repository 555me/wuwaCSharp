using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxPermissionCheckResult")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FXboxPermissionCheckResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxPermissionCheckResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSuccess;

	internal static int __PropertyOffset_bIsAllowed;

	internal static int __PropertyOffset_TargetXuid;

	internal static int __PropertyOffset_Permission;

	internal static int __PropertyOffset_DeniedPermission;

	internal static int __PropertyOffset_DenyReason;

	public unsafe bool bSuccess
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSuccess);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSuccess) = value;
		}
	}

	public unsafe bool bIsAllowed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsAllowed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsAllowed) = value;
		}
	}

	public unsafe long TargetXuid
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_TargetXuid);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_TargetXuid) = value;
		}
	}

	public unsafe EXboxPermission Permission
	{
		get
		{
			return *(EXboxPermission*)(NativePtr + __PropertyOffset_Permission);
		}
		set
		{
			*(EXboxPermission*)(NativePtr + __PropertyOffset_Permission) = value;
		}
	}

	public unsafe int DeniedPermission
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DeniedPermission);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DeniedPermission) = value;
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxPermissionCheckResult", ref _ScriptStructPtr);
	}

	public FXboxPermissionCheckResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxPermissionCheckResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxPermissionCheckResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxPermissionCheckResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxPermissionCheckResult(Pointer, MemoryOwner);
	}
}
