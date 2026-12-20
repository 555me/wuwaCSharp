using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AssetRegistry.TagAndValue")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FTagAndValue : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/AssetRegistry.TagAndValue";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_Value;

	public unsafe FName Tag
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_Tag);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_Tag) = value;
		}
	}

	public unsafe string Value
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Value));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Value), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/AssetRegistry.TagAndValue", ref _ScriptStructPtr);
	}

	public FTagAndValue()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTagAndValue(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTagAndValue(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTagAndValue(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTagAndValue(Pointer, MemoryOwner);
	}
}
