#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.InputAxisKeyMapping")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FInputAxisKeyMapping : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.InputAxisKeyMapping";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AxisName;

	internal static int __PropertyOffset_Scale;

	internal static int __PropertyOffset_Key;

	private FKey? _Key;

	public unsafe FName AxisName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_AxisName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_AxisName) = value;
		}
	}

	public unsafe float Scale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Scale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Scale) = value;
		}
	}

	public FKey Key
	{
		get
		{
			FastCheckIsValid();
			return _Key ?? (_Key = new FKey(NativePtr + __PropertyOffset_Key, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKey.StaticStruct(), NativePtr + __PropertyOffset_Key, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.InputAxisKeyMapping", ref _ScriptStructPtr);
	}

	public FInputAxisKeyMapping()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FInputAxisKeyMapping(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FInputAxisKeyMapping(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FInputAxisKeyMapping(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FInputAxisKeyMapping(Pointer, MemoryOwner);
	}
}
