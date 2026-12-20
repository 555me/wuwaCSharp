#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.BtSaveLoadRecord")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FBtSaveLoadRecord : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAI.BtSaveLoadRecord";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Items;

	private TArray<FBtSaveLoadRecordItem>? _Items;

	public TArray<FBtSaveLoadRecordItem> Items
	{
		get
		{
			FastCheckIsValid();
			return _Items ?? (_Items = new TArray<FBtSaveLoadRecordItem>(NativePtr + __PropertyOffset_Items, MemoryOwner ?? this));
		}
		set
		{
			Items.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAI.BtSaveLoadRecord", ref _ScriptStructPtr);
	}

	public FBtSaveLoadRecord()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBtSaveLoadRecord(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBtSaveLoadRecord(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBtSaveLoadRecord(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBtSaveLoadRecord(Pointer, MemoryOwner);
	}
}
