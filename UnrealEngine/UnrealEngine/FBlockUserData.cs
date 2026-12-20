#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.BlockUserData")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FBlockUserData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.BlockUserData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_nextOffset;

	internal static int __PropertyOffset_previousOffset;

	internal static int __PropertyOffset_blockUsers;

	private TArray<string>? _blockUsers;

	public unsafe int nextOffset
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_nextOffset);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_nextOffset) = value;
		}
	}

	public unsafe int previousOffset
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_previousOffset);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_previousOffset) = value;
		}
	}

	public TArray<string> blockUsers
	{
		get
		{
			FastCheckIsValid();
			return _blockUsers ?? (_blockUsers = new TArray<string>(NativePtr + __PropertyOffset_blockUsers, MemoryOwner ?? this));
		}
		set
		{
			blockUsers.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.BlockUserData", ref _ScriptStructPtr);
	}

	public FBlockUserData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FBlockUserData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBlockUserData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FBlockUserData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FBlockUserData(Pointer, MemoryOwner);
	}
}
