#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.InputActionKeyMapping")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FInputActionKeyMapping : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.InputActionKeyMapping";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActionName;

	internal static int __PropertyOffset_bShift;

	internal static byte __PropertyMask_bShift;

	internal static int __PropertyOffset_bCtrl;

	internal static byte __PropertyMask_bCtrl;

	internal static int __PropertyOffset_bAlt;

	internal static byte __PropertyMask_bAlt;

	internal static int __PropertyOffset_bCmd;

	internal static byte __PropertyMask_bCmd;

	internal static int __PropertyOffset_Key;

	private FKey? _Key;

	public unsafe FName ActionName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_ActionName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_ActionName) = value;
		}
	}

	public unsafe bool bShift
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShift) & __PropertyMask_bShift) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShift) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShift) & ~__PropertyMask_bShift) | (value ? __PropertyMask_bShift : 0));
		}
	}

	public unsafe bool bCtrl
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCtrl) & __PropertyMask_bCtrl) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCtrl) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCtrl) & ~__PropertyMask_bCtrl) | (value ? __PropertyMask_bCtrl : 0));
		}
	}

	public unsafe bool bAlt
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlt) & __PropertyMask_bAlt) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlt) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlt) & ~__PropertyMask_bAlt) | (value ? __PropertyMask_bAlt : 0));
		}
	}

	public unsafe bool bCmd
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCmd) & __PropertyMask_bCmd) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCmd) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCmd) & ~__PropertyMask_bCmd) | (value ? __PropertyMask_bCmd : 0));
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
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.InputActionKeyMapping", ref _ScriptStructPtr);
	}

	public FInputActionKeyMapping()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FInputActionKeyMapping(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FInputActionKeyMapping(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FInputActionKeyMapping(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FInputActionKeyMapping(Pointer, MemoryOwner);
	}
}
