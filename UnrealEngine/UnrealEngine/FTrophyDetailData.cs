using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.TrophyDetailData")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FTrophyDetailData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.TrophyDetailData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_trophyId;

	internal static int __PropertyOffset_trophyGrade;

	internal static int __PropertyOffset_groupId;

	internal static int __PropertyOffset_hidden;

	internal static int __PropertyOffset_hasReward;

	internal static int __PropertyOffset_progressType;

	internal static int __PropertyOffset_progress;

	internal static int __PropertyOffset_name;

	internal static int __PropertyOffset_desc;

	internal static int __PropertyOffset_reward;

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

	public unsafe int trophyGrade
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_trophyGrade);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_trophyGrade) = value;
		}
	}

	public unsafe int groupId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_groupId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_groupId) = value;
		}
	}

	public unsafe bool hidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_hidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_hidden) = value;
		}
	}

	public unsafe bool hasReward
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_hasReward);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_hasReward) = value;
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

	public unsafe string name
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_name));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_name), value);
		}
	}

	public unsafe string desc
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_desc));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_desc), value);
		}
	}

	public unsafe string reward
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_reward));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_reward), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.TrophyDetailData", ref _ScriptStructPtr);
	}

	public FTrophyDetailData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTrophyDetailData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTrophyDetailData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTrophyDetailData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTrophyDetailData(Pointer, MemoryOwner);
	}
}
