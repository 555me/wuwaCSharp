using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxGamertagResult")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FXboxGamertagResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxGamertagResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSuccess;

	internal static int __PropertyOffset_Gamertag;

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

	public unsafe string Gamertag
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Gamertag));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Gamertag), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxGamertagResult", ref _ScriptStructPtr);
	}

	public FXboxGamertagResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxGamertagResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxGamertagResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxGamertagResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxGamertagResult(Pointer, MemoryOwner);
	}
}
