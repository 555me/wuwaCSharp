using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.TrophyData")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FTrophyData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.TrophyData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_trophyId;

	internal static int __PropertyOffset_unlocked;

	internal static int __PropertyOffset_progressType;

	internal static int __PropertyOffset_progress;

	internal static int __PropertyOffset_timestamp;

	public unsafe int trophyId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_trophyId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_trophyId) = value;
		}
	}

	public unsafe bool unlocked
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_unlocked);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_unlocked) = value;
		}
	}

	public unsafe int progressType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_progressType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_progressType) = value;
		}
	}

	public unsafe string progress
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_progress));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_progress), value);
		}
	}

	public unsafe string timestamp
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_timestamp));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_timestamp), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.TrophyData", ref _ScriptStructPtr);
	}

	public FTrophyData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTrophyData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTrophyData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTrophyData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTrophyData(Pointer, MemoryOwner);
	}
}
