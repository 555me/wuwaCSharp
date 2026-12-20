using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/InputCore.Key")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FKey : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/InputCore.Key";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_KeyName;

	public unsafe FName KeyName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_KeyName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_KeyName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/InputCore.Key", ref _ScriptStructPtr);
	}

	public FKey()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKey(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKey(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKey(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKey(Pointer, MemoryOwner);
	}
}
