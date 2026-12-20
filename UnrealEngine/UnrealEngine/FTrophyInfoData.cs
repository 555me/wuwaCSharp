#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.TrophyInfoData")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FTrophyInfoData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.TrophyInfoData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_offset;

	internal static int __PropertyOffset_count;

	internal static int __PropertyOffset_trophyDetail;

	private TArray<FTrophyDetailData>? _trophyDetail;

	internal static int __PropertyOffset_trophyData;

	private TArray<FTrophyData>? _trophyData;

	public unsafe int offset
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_offset);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_offset) = value;
		}
	}

	public unsafe int count
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_count);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_count) = value;
		}
	}

	public TArray<FTrophyDetailData> trophyDetail
	{
		get
		{
			FastCheckIsValid();
			return _trophyDetail ?? (_trophyDetail = new TArray<FTrophyDetailData>(NativePtr + __PropertyOffset_trophyDetail, MemoryOwner ?? this));
		}
		set
		{
			trophyDetail.CopyAssign(value);
		}
	}

	public TArray<FTrophyData> trophyData
	{
		get
		{
			FastCheckIsValid();
			return _trophyData ?? (_trophyData = new TArray<FTrophyData>(NativePtr + __PropertyOffset_trophyData, MemoryOwner ?? this));
		}
		set
		{
			trophyData.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.TrophyInfoData", ref _ScriptStructPtr);
	}

	public FTrophyInfoData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FTrophyInfoData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTrophyInfoData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FTrophyInfoData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FTrophyInfoData(Pointer, MemoryOwner);
	}
}
