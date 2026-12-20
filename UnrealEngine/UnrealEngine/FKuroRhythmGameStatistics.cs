using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameStatistics")]
[UnrealStructLayout(44, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 44)]
public class FKuroRhythmGameStatistics : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameStatistics";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PerfectCount;

	internal static int __PropertyOffset_GreatCount;

	internal static int __PropertyOffset_GoodCount;

	internal static int __PropertyOffset_BadCount;

	internal static int __PropertyOffset_MissCount;

	internal static int __PropertyOffset_TotalNotes;

	internal static int __PropertyOffset_TotalScore;

	internal static int __PropertyOffset_Accuracy;

	internal static int __PropertyOffset_Combo;

	internal static int __PropertyOffset_MaxCombo;

	internal static int __PropertyOffset_CurrentHiddenScoreLevel;

	public unsafe int PerfectCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PerfectCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PerfectCount) = value;
		}
	}

	public unsafe int GreatCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GreatCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GreatCount) = value;
		}
	}

	public unsafe int GoodCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_GoodCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_GoodCount) = value;
		}
	}

	public unsafe int BadCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BadCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BadCount) = value;
		}
	}

	public unsafe int MissCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MissCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MissCount) = value;
		}
	}

	public unsafe int TotalNotes
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TotalNotes);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TotalNotes) = value;
		}
	}

	public unsafe int TotalScore
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TotalScore);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TotalScore) = value;
		}
	}

	public unsafe float Accuracy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Accuracy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Accuracy) = value;
		}
	}

	public unsafe int Combo
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Combo);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Combo) = value;
		}
	}

	public unsafe int MaxCombo
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxCombo);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxCombo) = value;
		}
	}

	public unsafe int CurrentHiddenScoreLevel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentHiddenScoreLevel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentHiddenScoreLevel) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmGameStatistics", ref _ScriptStructPtr);
	}

	public FKuroRhythmGameStatistics()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmGameStatistics(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmGameStatistics(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmGameStatistics(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmGameStatistics(Pointer, MemoryOwner);
	}
}
