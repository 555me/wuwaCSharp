#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAI.BtSaveLoadRecordItem")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FBtSaveLoadRecordItem : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAI.BtSaveLoadRecordItem";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_RunBehaviorNodeId;

	internal static int __PropertyOffset_SavedNodeMap;

	private TMap<int, int>? _SavedNodeMap;

	public unsafe int RunBehaviorNodeId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_RunBehaviorNodeId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_RunBehaviorNodeId) = value;
		}
	}

	public TMap<int, int> SavedNodeMap
	{
		get
		{
			FastCheckIsValid();
			return _SavedNodeMap ?? (_SavedNodeMap = new TMap<int, int>(NativePtr + __PropertyOffset_SavedNodeMap, MemoryOwner ?? this));
		}
		set
		{
			SavedNodeMap.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAI.BtSaveLoadRecordItem", ref _ScriptStructPtr);
	}

	public FBtSaveLoadRecordItem()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBtSaveLoadRecordItem(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBtSaveLoadRecordItem(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBtSaveLoadRecordItem(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBtSaveLoadRecordItem(Pointer, MemoryOwner);
	}
}
