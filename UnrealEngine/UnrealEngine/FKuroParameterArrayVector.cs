#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroParameterArrayVector")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FKuroParameterArrayVector : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroParameterArrayVector";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Name;

	internal static int __PropertyOffset_Value;

	private TArray<FVector>? _Value;

	public unsafe FName Name
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Name);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Name) = value;
		}
	}

	public TArray<FVector> Value
	{
		get
		{
			FastCheckIsValid();
			return _Value ?? (_Value = new TArray<FVector>(NativePtr + __PropertyOffset_Value, MemoryOwner ?? this));
		}
		set
		{
			Value.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroParameterArrayVector", ref _ScriptStructPtr);
	}

	public FKuroParameterArrayVector()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroParameterArrayVector(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroParameterArrayVector(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroParameterArrayVector(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroParameterArrayVector(Pointer, MemoryOwner);
	}
}
