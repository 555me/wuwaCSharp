#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroCodeFunctionResult")]
[UnrealStructLayout(904, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 904)]
public class FKuroCodeFunctionResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroCodeFunctionResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Success;

	internal static int __PropertyOffset_ErrorMessage;

	internal static int __PropertyOffset_Values;

	private FKuroCodeFunctionPayload? _Values;

	public unsafe bool Success
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Success);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Success) = value;
		}
	}

	public unsafe string ErrorMessage
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_ErrorMessage));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_ErrorMessage), value);
		}
	}

	public FKuroCodeFunctionPayload Values
	{
		get
		{
			FastCheckIsValid();
			return _Values ?? (_Values = new FKuroCodeFunctionPayload(NativePtr + __PropertyOffset_Values, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCodeFunctionPayload.StaticStruct(), NativePtr + __PropertyOffset_Values, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroCodeFunctionResult", ref _ScriptStructPtr);
	}

	public FKuroCodeFunctionResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroCodeFunctionResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroCodeFunctionResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroCodeFunctionResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroCodeFunctionResult(Pointer, MemoryOwner);
	}
}
