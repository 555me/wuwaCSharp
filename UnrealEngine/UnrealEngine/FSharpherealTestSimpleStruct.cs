using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestSimpleStruct")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FSharpherealTestSimpleStruct : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestSimpleStruct";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Vector;

	internal static int __PropertyOffset_String;

	public unsafe FVector Vector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Vector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Vector) = value;
		}
	}

	public unsafe string String
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_String));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_String), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestSimpleStruct", ref _ScriptStructPtr);
	}

	public FSharpherealTestSimpleStruct()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestSimpleStruct(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestSimpleStruct(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestSimpleStruct(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestSimpleStruct(Pointer, MemoryOwner);
	}
}
