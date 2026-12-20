using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxTokenAndSignatureResult")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FXboxTokenAndSignatureResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxTokenAndSignatureResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSuccess;

	internal static int __PropertyOffset_Token;

	internal static int __PropertyOffset_Signature;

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

	public unsafe string Token
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Token));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Token), value);
		}
	}

	public unsafe string Signature
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Signature));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Signature), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxTokenAndSignatureResult", ref _ScriptStructPtr);
	}

	public FXboxTokenAndSignatureResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxTokenAndSignatureResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxTokenAndSignatureResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxTokenAndSignatureResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxTokenAndSignatureResult(Pointer, MemoryOwner);
	}
}
