#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimSlotGroup")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FAnimSlotGroup : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.AnimSlotGroup";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GroupName;

	internal static int __PropertyOffset_SlotNames;

	private TArray<FName>? _SlotNames;

	public unsafe FName GroupName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_GroupName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_GroupName) = value;
		}
	}

	public TArray<FName> SlotNames
	{
		get
		{
			FastCheckIsValid();
			return _SlotNames ?? (_SlotNames = new TArray<FName>(NativePtr + __PropertyOffset_SlotNames, MemoryOwner ?? this));
		}
		set
		{
			SlotNames.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimSlotGroup", ref _ScriptStructPtr);
	}

	public FAnimSlotGroup()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimSlotGroup(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimSlotGroup(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimSlotGroup(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimSlotGroup(Pointer, MemoryOwner);
	}
}
