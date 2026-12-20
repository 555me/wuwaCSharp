#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.XboxAvoidListResult")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FXboxAvoidListResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.XboxAvoidListResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bSuccess;

	internal static int __PropertyOffset_Xuids;

	private TArray<long>? _Xuids;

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

	public TArray<long> Xuids
	{
		get
		{
			FastCheckIsValid();
			return _Xuids ?? (_Xuids = new TArray<long>(NativePtr + __PropertyOffset_Xuids, MemoryOwner ?? this));
		}
		set
		{
			Xuids.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.XboxAvoidListResult", ref _ScriptStructPtr);
	}

	public FXboxAvoidListResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FXboxAvoidListResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FXboxAvoidListResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FXboxAvoidListResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FXboxAvoidListResult(Pointer, MemoryOwner);
	}
}
