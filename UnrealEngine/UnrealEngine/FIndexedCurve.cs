using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.IndexedCurve")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FIndexedCurve : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.IndexedCurve";

	private static nint _ScriptStructPtr;

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.IndexedCurve", ref _ScriptStructPtr);
	}

	public FIndexedCurve()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FIndexedCurve(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FIndexedCurve(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FIndexedCurve(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FIndexedCurve(Pointer, MemoryOwner);
	}
}
