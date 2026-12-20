using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxUserIdResult")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FXboxUserIdResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxUserIdResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSuccess;

	internal static int __PropertyOffset_UserId;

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

	public unsafe long UserId
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_UserId);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_UserId) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxUserIdResult", ref _ScriptStructPtr);
	}

	public FXboxUserIdResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxUserIdResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxUserIdResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxUserIdResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxUserIdResult(Pointer, MemoryOwner);
	}
}
