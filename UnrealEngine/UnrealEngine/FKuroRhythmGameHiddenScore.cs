using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameHiddenScore")]
[UnrealStructLayout(120, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 120)]
public class FKuroRhythmGameHiddenScore : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameHiddenScore";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CurrentScore;

	internal static int __PropertyOffset_Level2Threshold;

	internal static int __PropertyOffset_Level3Threshold;

	internal static int __PropertyOffset_Level4Threshold;

	internal static int __PropertyOffset_MaxScore;

	internal static int __PropertyOffset_Level1ScoreMultiplier;

	internal static int __PropertyOffset_Level2ScoreMultiplier;

	internal static int __PropertyOffset_Level3ScoreMultiplier;

	internal static int __PropertyOffset_Level4ScoreMultiplier;

	internal static int __PropertyOffset_Level5ScoreMultiplier;

	public unsafe int CurrentScore
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CurrentScore);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CurrentScore) = value;
		}
	}

	public unsafe int Level2Threshold
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level2Threshold);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level2Threshold) = value;
		}
	}

	public unsafe int Level3Threshold
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level3Threshold);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level3Threshold) = value;
		}
	}

	public unsafe int Level4Threshold
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level4Threshold);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level4Threshold) = value;
		}
	}

	public unsafe int MaxScore
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxScore);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxScore) = value;
		}
	}

	public unsafe int Level1ScoreMultiplier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level1ScoreMultiplier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level1ScoreMultiplier) = value;
		}
	}

	public unsafe int Level2ScoreMultiplier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level2ScoreMultiplier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level2ScoreMultiplier) = value;
		}
	}

	public unsafe int Level3ScoreMultiplier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level3ScoreMultiplier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level3ScoreMultiplier) = value;
		}
	}

	public unsafe int Level4ScoreMultiplier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level4ScoreMultiplier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level4ScoreMultiplier) = value;
		}
	}

	public unsafe int Level5ScoreMultiplier
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Level5ScoreMultiplier);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Level5ScoreMultiplier) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmGameHiddenScore", ref _ScriptStructPtr);
	}

	public FKuroRhythmGameHiddenScore()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmGameHiddenScore(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmGameHiddenScore(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmGameHiddenScore(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmGameHiddenScore(Pointer, MemoryOwner);
	}
}
