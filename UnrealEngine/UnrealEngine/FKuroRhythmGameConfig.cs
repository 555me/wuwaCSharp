#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRhythmGame.KuroRhythmGameConfig")]
[UnrealStructLayout(272, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 272)]
public class FKuroRhythmGameConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRhythmGame.KuroRhythmGameConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GlobalTimeOffset;

	internal static int __PropertyOffset_ScorePerfect;

	internal static int __PropertyOffset_ScoreGreat;

	internal static int __PropertyOffset_ScoreGood;

	internal static int __PropertyOffset_ScoreBad;

	internal static int __PropertyOffset_ScoreMiss;

	internal static int __PropertyOffset_LineHoldScorePerHalfBeatPerfect;

	internal static int __PropertyOffset_LineHoldScorePerHalfBeatGreat;

	internal static int __PropertyOffset_LineHoldScorePerHalfBeatGood;

	internal static int __PropertyOffset_LineHoldScorePerHalfBeatBad;

	internal static int __PropertyOffset_EarlyMiss;

	internal static int __PropertyOffset_EarlyBad;

	internal static int __PropertyOffset_EarlyGood;

	internal static int __PropertyOffset_EarlyGreat;

	internal static int __PropertyOffset_Perfect;

	internal static int __PropertyOffset_LateGreat;

	internal static int __PropertyOffset_LateGood;

	internal static int __PropertyOffset_LateBad;

	internal static int __PropertyOffset_Miss;

	internal static int __PropertyOffset_HiddenScore;

	private FKuroRhythmGameHiddenScore? _HiddenScore;

	internal static int __PropertyOffset_FeverScoreMax;

	internal static int __PropertyOffset_FeverConsumptionPerSecond;

	internal static int __PropertyOffset_CurvatureDeltaDistance;

	internal static int __PropertyOffset_CurvatureMultiplier;

	internal static int __PropertyOffset_TrackWidth;

	internal static int __PropertyOffset_TrackCount;

	internal static int __PropertyOffset_TrackSwitchDuration;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_ShipZAxisOffset;

	internal static int __PropertyOffset_EffectSystem;

	internal static int __PropertyOffset_JumpHeightCurve;

	public unsafe float GlobalTimeOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GlobalTimeOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GlobalTimeOffset) = value;
		}
	}

	public unsafe int ScorePerfect
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScorePerfect);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScorePerfect) = value;
		}
	}

	public unsafe int ScoreGreat
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScoreGreat);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScoreGreat) = value;
		}
	}

	public unsafe int ScoreGood
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScoreGood);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScoreGood) = value;
		}
	}

	public unsafe int ScoreBad
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScoreBad);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScoreBad) = value;
		}
	}

	public unsafe int ScoreMiss
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ScoreMiss);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ScoreMiss) = value;
		}
	}

	public unsafe int LineHoldScorePerHalfBeatPerfect
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatPerfect);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatPerfect) = value;
		}
	}

	public unsafe int LineHoldScorePerHalfBeatGreat
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatGreat);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatGreat) = value;
		}
	}

	public unsafe int LineHoldScorePerHalfBeatGood
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatGood);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatGood) = value;
		}
	}

	public unsafe int LineHoldScorePerHalfBeatBad
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatBad);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LineHoldScorePerHalfBeatBad) = value;
		}
	}

	public unsafe float EarlyMiss
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EarlyMiss);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EarlyMiss) = value;
		}
	}

	public unsafe float EarlyBad
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EarlyBad);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EarlyBad) = value;
		}
	}

	public unsafe float EarlyGood
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EarlyGood);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EarlyGood) = value;
		}
	}

	public unsafe float EarlyGreat
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EarlyGreat);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EarlyGreat) = value;
		}
	}

	public unsafe float Perfect
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Perfect);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Perfect) = value;
		}
	}

	public unsafe float LateGreat
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateGreat);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateGreat) = value;
		}
	}

	public unsafe float LateGood
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateGood);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateGood) = value;
		}
	}

	public unsafe float LateBad
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LateBad);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LateBad) = value;
		}
	}

	public unsafe float Miss
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Miss);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Miss) = value;
		}
	}

	public FKuroRhythmGameHiddenScore HiddenScore
	{
		get
		{
			FastCheckIsValid();
			return _HiddenScore ?? (_HiddenScore = new FKuroRhythmGameHiddenScore(NativePtr + __PropertyOffset_HiddenScore, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroRhythmGameHiddenScore.StaticStruct(), NativePtr + __PropertyOffset_HiddenScore, value.NativePtr);
		}
	}

	public unsafe int FeverScoreMax
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FeverScoreMax);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FeverScoreMax) = value;
		}
	}

	public unsafe int FeverConsumptionPerSecond
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_FeverConsumptionPerSecond);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_FeverConsumptionPerSecond) = value;
		}
	}

	public unsafe float CurvatureDeltaDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurvatureDeltaDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurvatureDeltaDistance) = value;
		}
	}

	public unsafe float CurvatureMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurvatureMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurvatureMultiplier) = value;
		}
	}

	public unsafe float TrackWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackWidth) = value;
		}
	}

	public unsafe int TrackCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TrackCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TrackCount) = value;
		}
	}

	public unsafe float TrackSwitchDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TrackSwitchDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TrackSwitchDuration) = value;
		}
	}

	public unsafe float Acceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe float ShipZAxisOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShipZAxisOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShipZAxisOffset) = value;
		}
	}

	public unsafe UNiagaraSystem? EffectSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(NativePtr + __PropertyOffset_EffectSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EffectSystem), value);
		}
	}

	public unsafe UCurveFloat? JumpHeightCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_JumpHeightCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_JumpHeightCurve), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRhythmGame.KuroRhythmGameConfig", ref _ScriptStructPtr);
	}

	public FKuroRhythmGameConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroRhythmGameConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRhythmGameConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroRhythmGameConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroRhythmGameConfig(Pointer, MemoryOwner);
	}
}
