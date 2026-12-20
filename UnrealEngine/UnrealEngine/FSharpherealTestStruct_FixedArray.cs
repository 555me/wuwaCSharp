#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/SharpherealTest.SharpherealTestStruct_FixedArray")]
[UnrealStructLayout(96, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FSharpherealTestStruct_FixedArray : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/SharpherealTest.SharpherealTestStruct_FixedArray";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_V;

	internal static int __PropertyOffset_Q;

	private TFixedArray<FQuat>? _Q;

	internal static int __PropertyOffset_S;

	internal static int __PropertyOffset_O;

	private TFixedArray<UObject>? _O;

	public unsafe FVector V
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_V);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_V) = value;
		}
	}

	public TFixedArray<FQuat> Q
	{
		get
		{
			FastCheckIsValid();
			return _Q ?? (_Q = new TFixedArray<FQuat>(NativePtr + __PropertyOffset_Q, 2, MemoryOwner ?? this));
		}
		set
		{
			Q.CopyAssign(value);
		}
	}

	public unsafe string S
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_S));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_S), value);
		}
	}

	public TFixedArray<UObject> O
	{
		get
		{
			FastCheckIsValid();
			return _O ?? (_O = new TFixedArray<UObject>(NativePtr + __PropertyOffset_O, 3, MemoryOwner ?? this));
		}
		set
		{
			O.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/SharpherealTest.SharpherealTestStruct_FixedArray", ref _ScriptStructPtr);
	}

	public FSharpherealTestStruct_FixedArray()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSharpherealTestStruct_FixedArray(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealTestStruct_FixedArray(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSharpherealTestStruct_FixedArray(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSharpherealTestStruct_FixedArray(Pointer, MemoryOwner);
	}
}
