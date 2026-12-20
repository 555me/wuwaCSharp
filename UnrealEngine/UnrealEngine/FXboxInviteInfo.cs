using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxInviteInfo")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FXboxInviteInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxInviteInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bHasInvite;

	internal static int __PropertyOffset_HandleId;

	internal static int __PropertyOffset_InvitedXuid;

	internal static int __PropertyOffset_SenderXuid;

	internal static int __PropertyOffset_Context;

	internal static int __PropertyOffset_ConnectionString;

	internal static int __PropertyOffset_RawInviteUri;

	public unsafe bool bHasInvite
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasInvite);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasInvite) = value;
		}
	}

	public unsafe string HandleId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_HandleId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_HandleId), value);
		}
	}

	public unsafe long InvitedXuid
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_InvitedXuid);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_InvitedXuid) = value;
		}
	}

	public unsafe long SenderXuid
	{
		get
		{
			return *(long*)(NativePtr + __PropertyOffset_SenderXuid);
		}
		set
		{
			*(long*)(NativePtr + __PropertyOffset_SenderXuid) = value;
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

	public unsafe string ConnectionString
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ConnectionString));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ConnectionString), value);
		}
	}

	public unsafe string RawInviteUri
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_RawInviteUri));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_RawInviteUri), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxInviteInfo", ref _ScriptStructPtr);
	}

	public FXboxInviteInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxInviteInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxInviteInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxInviteInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxInviteInfo(Pointer, MemoryOwner);
	}
}
