#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceThrowActor")]
[UnrealStructLayout(7568, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 7568)]
public class ADiceThrowActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMagicDice.DiceThrowActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NumD6;

	internal static int __PropertyOffset_DiceScale;

	internal static int __PropertyOffset_ServerResult;

	private TArray<int>? _ServerResult;

	internal static int __PropertyOffset_DiceMesh;

	internal static int __PropertyOffset_DiceMaterial;

	internal static int __PropertyOffset_PlaybackSpeed;

	internal static int __PropertyOffset_PlayerDiceVisibilityPlayerIndex;

	internal static int __PropertyOffset_PlayerDiceVisibility;

	internal static int __PropertyOffset_PlayerDiceVisibilityDuration;

	internal static int __PropertyOffset_PlayerDiceVisibilityCurve;

	private FKuroCurveFloat? _PlayerDiceVisibilityCurve;

	internal static int __PropertyOffset_Player1NumD6;

	internal static int __PropertyOffset_Player2NumD6;

	internal static int __PropertyOffset_FlowDiceSpacing;

	internal static int __PropertyOffset_InitSpawnDuration;

	internal static int __PropertyOffset_InitSpawnCurve;

	private FKuroCurveFloat? _InitSpawnCurve;

	internal static int __PropertyOffset_PreparePlayerIndex;

	internal static int __PropertyOffset_PrepareAddIndex;

	internal static int __PropertyOffset_PrepareAddDiceValue;

	internal static int __PropertyOffset_PrepareAddDuration;

	internal static int __PropertyOffset_PrepareAddCurve;

	private FKuroCurveFloat? _PrepareAddCurve;

	internal static int __PropertyOffset_PrepareAddReflowDuration;

	internal static int __PropertyOffset_PrepareAddReflowCurve;

	private FKuroCurveFloat? _PrepareAddReflowCurve;

	internal static int __PropertyOffset_PrepareRemoveIndex;

	internal static int __PropertyOffset_PrepareRemoveDuration;

	internal static int __PropertyOffset_PrepareRemoveCurve;

	private FKuroCurveFloat? _PrepareRemoveCurve;

	internal static int __PropertyOffset_PrepareRemoveReflowDuration;

	internal static int __PropertyOffset_PrepareRemoveReflowCurve;

	private FKuroCurveFloat? _PrepareRemoveReflowCurve;

	internal static int __PropertyOffset_StageOnePlayer0DiceArray;

	private TArray<FKMDDiceScrambleTarget>? _StageOnePlayer0DiceArray;

	internal static int __PropertyOffset_StageOnePlayer1DiceArray;

	private TArray<FKMDDiceScrambleTarget>? _StageOnePlayer1DiceArray;

	internal static int __PropertyOffset_StageOnePlayer1StartIndex;

	internal static int __PropertyOffset_StageOnePlayer1EndIndex;

	internal static int __PropertyOffset_StageOnePlayer2StartIndex;

	internal static int __PropertyOffset_StageOnePlayer2EndIndex;

	internal static int __PropertyOffset_StageOneRandomSeed;

	internal static int __PropertyOffset_StageOneFlyToShakeDuration;

	internal static int __PropertyOffset_StageOneFlyToShakeCurve;

	private FKuroCurveFloat? _StageOneFlyToShakeCurve;

	internal static int __PropertyOffset_StageOneScrambleDuration;

	internal static int __PropertyOffset_StageOneScrambleCurve;

	private FKuroCurveFloat? _StageOneScrambleCurve;

	internal static int __PropertyOffset_StageOneReturnDuration;

	internal static int __PropertyOffset_StageOneReturnCurve;

	private FKuroCurveFloat? _StageOneReturnCurve;

	internal static int __PropertyOffset_StageOneFlyArcHeight;

	internal static int __PropertyOffset_StageOneShakeGroupRadius;

	internal static int __PropertyOffset_StageOneGroupRotationTurns;

	internal static int __PropertyOffset_StageOneDiceRotationTurns;

	internal static int __PropertyOffset_StageOneShakeHeight;

	internal static int __PropertyOffset_StageOnePlayer1Values;

	private TArray<int>? _StageOnePlayer1Values;

	internal static int __PropertyOffset_StageOnePlayer2Values;

	private TArray<int>? _StageOnePlayer2Values;

	internal static int __PropertyOffset_StageOneExchangePlayer1DiceIndices;

	private TArray<int>? _StageOneExchangePlayer1DiceIndices;

	internal static int __PropertyOffset_StageOneExchangePlayer2DiceIndices;

	private TArray<int>? _StageOneExchangePlayer2DiceIndices;

	internal static int __PropertyOffset_StageOneExchangeLiftDuration;

	internal static int __PropertyOffset_StageOneExchangeLiftCurve;

	private FKuroCurveFloat? _StageOneExchangeLiftCurve;

	internal static int __PropertyOffset_StageOneExchangeMoveDuration;

	internal static int __PropertyOffset_StageOneExchangeMoveCurve;

	private FKuroCurveFloat? _StageOneExchangeMoveCurve;

	internal static int __PropertyOffset_StageOneExchangeLandDuration;

	internal static int __PropertyOffset_StageOneExchangeLandCurve;

	private FKuroCurveFloat? _StageOneExchangeLandCurve;

	internal static int __PropertyOffset_StageOneExchangeLiftHeight;

	internal static int __PropertyOffset_StageOneExchangeFlyArcHeight;

	internal static int __PropertyOffset_StageOneExchangePlayer1DiceCount;

	internal static int __PropertyOffset_StageOneExchangePlayer2DiceCount;

	internal static int __PropertyOffset_StageOneExchangePlayer1Values;

	private TArray<int>? _StageOneExchangePlayer1Values;

	internal static int __PropertyOffset_StageOneExchangePlayer2Values;

	private TArray<int>? _StageOneExchangePlayer2Values;

	internal static int __PropertyOffset_StageTwoShakeDiscRadius;

	internal static int __PropertyOffset_StageTwoShakeEnterDuration;

	internal static int __PropertyOffset_StageTwoShakeEnterCurve;

	private FKuroCurveFloat? _StageTwoShakeEnterCurve;

	internal static int __PropertyOffset_StageTwoContinueScoreDuration;

	internal static int __PropertyOffset_StageTwoShakeEnterArcHeight;

	internal static int __PropertyOffset_StageTwoShakeSpinSpeed;

	internal static int __PropertyOffset_StageTwoAddIndex;

	internal static int __PropertyOffset_StageTwoAddDiceValue;

	internal static int __PropertyOffset_StageTwoAddDuration;

	internal static int __PropertyOffset_StageTwoAddCurve;

	private FKuroCurveFloat? _StageTwoAddCurve;

	internal static int __PropertyOffset_StageTwoAddReflowDuration;

	internal static int __PropertyOffset_StageTwoAddReflowCurve;

	private FKuroCurveFloat? _StageTwoAddReflowCurve;

	internal static int __PropertyOffset_StageTwoRemoveIndex;

	internal static int __PropertyOffset_StageTwoRemoveDuration;

	internal static int __PropertyOffset_StageTwoRemoveCurve;

	private FKuroCurveFloat? _StageTwoRemoveCurve;

	internal static int __PropertyOffset_StageTwoRemoveReflowDuration;

	internal static int __PropertyOffset_StageTwoRemoveReflowCurve;

	private FKuroCurveFloat? _StageTwoRemoveReflowCurve;

	internal static int __PropertyOffset_StageTwoPlayer1DiceCount;

	internal static int __PropertyOffset_StageTwoPlayer2DiceCount;

	internal static int __PropertyOffset_StageTwoPlayer1Values;

	private TArray<int>? _StageTwoPlayer1Values;

	internal static int __PropertyOffset_StageTwoPlayer2Values;

	private TArray<int>? _StageTwoPlayer2Values;

	internal static int __PropertyOffset_StageTwoStatusDiceIndex;

	internal static int __PropertyOffset_StageThreeShakeHeight;

	internal static int __PropertyOffset_StageThreeShakeRiseDuration;

	internal static int __PropertyOffset_StageThreeShakeRiseCurve;

	private FKuroCurveFloat? _StageThreeShakeRiseCurve;

	internal static int __PropertyOffset_StageThreeShakeMinAngularSpeed;

	internal static int __PropertyOffset_StageThreeShakeAngularSpeedStep;

	internal static int __PropertyOffset_StageThreeShakeAccelerationInterval;

	internal static int __PropertyOffset_StageThreeShakeMaxAngularSpeed;

	internal static int __PropertyOffset_StageThreeDropExpectedValues;

	private TArray<int>? _StageThreeDropExpectedValues;

	internal static int __PropertyOffset_bStageThreeForceFallback;

	internal static int __PropertyOffset_StageThreeFiveToSixDiceIndex;

	internal static int __PropertyOffset_StageThreeFlipTargetValue;

	internal static int __PropertyOffset_StageThreeFlipDuration;

	internal static int __PropertyOffset_StageThreeFlipCurve;

	private FKuroCurveFloat? _StageThreeFlipCurve;

	internal static int __PropertyOffset_StageThreeTremblingWithRageDiceIndex;

	internal static int __PropertyOffset_StageThreeTremblingWithRageDuration;

	internal static int __PropertyOffset_StageThreeTremblingWithRageCurve;

	private FKuroCurveFloat? _StageThreeTremblingWithRageCurve;

	internal static int __PropertyOffset_StageThreeCopySourceDiceIndex;

	internal static int __PropertyOffset_StageThreeCopyTargetDiceIndex;

	internal static int __PropertyOffset_StageThreeCopyDuration;

	internal static int __PropertyOffset_StageThreeCopyCurve;

	private FKuroCurveFloat? _StageThreeCopyCurve;

	internal static int __PropertyOffset_StageThreePairFirstDiceIndex;

	internal static int __PropertyOffset_StageThreePairSecondDiceIndex;

	internal static int __PropertyOffset_StageFourArrangeDiceSpacing;

	internal static int __PropertyOffset_StageFourArrangeDuration;

	internal static int __PropertyOffset_StageFourArrangeCurve;

	private FKuroCurveFloat? _StageFourArrangeCurve;

	internal static int __PropertyOffset_StageFourArrangeArcHeight;

	internal static int __PropertyOffset_StageFourUpGrowDiceIndex;

	internal static int __PropertyOffset_StageFourUpGrowDuration;

	internal static int __PropertyOffset_StageFourUpGrowCurve;

	private FKuroCurveFloat? _StageFourUpGrowCurve;

	internal static int __PropertyOffset_StageFourGuangZhuDiceIndex;

	internal static int __PropertyOffset_StageFourOutlineDiceIndex;

	internal static int __PropertyOffset_AssemblySelectedOutlineColor;

	internal static int __PropertyOffset_bStageFourHotDiceAppendDice;

	internal static int __PropertyOffset_StageFourSelectionConfirmDuration;

	internal static int __PropertyOffset_StageFourResolveSelectionDuration;

	internal static int __PropertyOffset_StageFourResolveSelectionCurve;

	private FKuroCurveFloat? _StageFourResolveSelectionCurve;

	internal static int __PropertyOffset_StageFourRegroupDuration;

	internal static int __PropertyOffset_StageFourRegroupCurve;

	private FKuroCurveFloat? _StageFourRegroupCurve;

	internal static int __PropertyOffset_StageFourResolveSelectionArcHeight;

	internal static int __PropertyOffset_DiceSpacing;

	internal static int __PropertyOffset_StateTransitionDuration;

	internal static int __PropertyOffset_StateTransitionCurve;

	private FKuroCurveFloat? _StateTransitionCurve;

	internal static int __PropertyOffset_StateTransitionArcHeight;

	internal static int __PropertyOffset_EffectDiceIndex;

	internal static int __PropertyOffset_RiseEffectHeight;

	internal static int __PropertyOffset_RiseEffectDuration;

	internal static int __PropertyOffset_RiseEffectCurve;

	private FKuroCurveFloat? _RiseEffectCurve;

	internal static int __PropertyOffset_BoxInnerSize;

	internal static int __PropertyOffset_BoxWallThickness;

	internal static int __PropertyOffset_bAddLid;

	internal static int __PropertyOffset_DiscRadius;

	internal static int __PropertyOffset_DiscHalfHeight;

	internal static int __PropertyOffset_ThrowHeight;

	internal static int __PropertyOffset_Seed;

	internal static int __PropertyOffset_BakeRandomSeed;

	internal static int __PropertyOffset_ShakeMinAngVel;

	internal static int __PropertyOffset_ShakeAngVelStep;

	internal static int __PropertyOffset_ShakeMaxAngVel;

	internal static int __PropertyOffset_DiceRestitution;

	internal static int __PropertyOffset_DiceFriction;

	internal static int __PropertyOffset_AngularDamping;

	internal static int __PropertyOffset_LinearDamping;

	internal static int __PropertyOffset_DropLinJitter;

	internal static int __PropertyOffset_DropAngJitter;

	internal static int __PropertyOffset_MaxAttempts;

	internal static int __PropertyOffset_SolveBaseSeed;

	internal static int __PropertyOffset_RecordDt;

	internal static int __PropertyOffset_MaxSimSeconds;

	internal static int __PropertyOffset_MinReadingAlignment;

	internal static int __PropertyOffset_OverlapTolerance;

	internal static int __PropertyOffset_bDrawDebug;

	internal static int __PropertyOffset_DiceMeshComps;

	private TArray<USkeletalMeshComponent>? _DiceMeshComps;

	internal static int __PropertyOffset_DiceEffectAnchorComps;

	private TArray<USceneComponent>? _DiceEffectAnchorComps;

	internal static int __PropertyOffset_DiceLocationEffectAnchorComps;

	private TArray<USceneComponent>? _DiceLocationEffectAnchorComps;

	public unsafe int NumD6
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumD6);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumD6) = value;
		}
	}

	public unsafe float DiceScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiceScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiceScale) = value;
		}
	}

	public TArray<int> ServerResult
	{
		get
		{
			FastCheckIsValid();
			return _ServerResult ?? (_ServerResult = new TArray<int>(NativePtr + __PropertyOffset_ServerResult, this));
		}
		set
		{
			ServerResult.CopyAssign(value);
		}
	}

	public unsafe USkeletalMesh? DiceMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_DiceMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DiceMesh), value);
		}
	}

	public unsafe UMaterialInterface? DiceMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_DiceMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DiceMaterial), value);
		}
	}

	public unsafe float PlaybackSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlaybackSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlaybackSpeed) = value;
		}
	}

	public unsafe int PlayerDiceVisibilityPlayerIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayerDiceVisibilityPlayerIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayerDiceVisibilityPlayerIndex) = value;
		}
	}

	public unsafe int PlayerDiceVisibility
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PlayerDiceVisibility);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PlayerDiceVisibility) = value;
		}
	}

	public unsafe float PlayerDiceVisibilityDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PlayerDiceVisibilityDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PlayerDiceVisibilityDuration) = value;
		}
	}

	public FKuroCurveFloat PlayerDiceVisibilityCurve
	{
		get
		{
			FastCheckIsValid();
			return _PlayerDiceVisibilityCurve ?? (_PlayerDiceVisibilityCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_PlayerDiceVisibilityCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_PlayerDiceVisibilityCurve, value.NativePtr);
		}
	}

	public unsafe int Player1NumD6
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Player1NumD6);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Player1NumD6) = value;
		}
	}

	public unsafe int Player2NumD6
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Player2NumD6);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Player2NumD6) = value;
		}
	}

	public unsafe float FlowDiceSpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FlowDiceSpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FlowDiceSpacing) = value;
		}
	}

	public unsafe float InitSpawnDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InitSpawnDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InitSpawnDuration) = value;
		}
	}

	public FKuroCurveFloat InitSpawnCurve
	{
		get
		{
			FastCheckIsValid();
			return _InitSpawnCurve ?? (_InitSpawnCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_InitSpawnCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_InitSpawnCurve, value.NativePtr);
		}
	}

	public unsafe int PreparePlayerIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PreparePlayerIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PreparePlayerIndex) = value;
		}
	}

	public unsafe int PrepareAddIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PrepareAddIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PrepareAddIndex) = value;
		}
	}

	public unsafe int PrepareAddDiceValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PrepareAddDiceValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PrepareAddDiceValue) = value;
		}
	}

	public unsafe float PrepareAddDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrepareAddDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrepareAddDuration) = value;
		}
	}

	public FKuroCurveFloat PrepareAddCurve
	{
		get
		{
			FastCheckIsValid();
			return _PrepareAddCurve ?? (_PrepareAddCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_PrepareAddCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_PrepareAddCurve, value.NativePtr);
		}
	}

	public unsafe float PrepareAddReflowDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrepareAddReflowDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrepareAddReflowDuration) = value;
		}
	}

	public FKuroCurveFloat PrepareAddReflowCurve
	{
		get
		{
			FastCheckIsValid();
			return _PrepareAddReflowCurve ?? (_PrepareAddReflowCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_PrepareAddReflowCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_PrepareAddReflowCurve, value.NativePtr);
		}
	}

	public unsafe int PrepareRemoveIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PrepareRemoveIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PrepareRemoveIndex) = value;
		}
	}

	public unsafe float PrepareRemoveDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrepareRemoveDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrepareRemoveDuration) = value;
		}
	}

	public FKuroCurveFloat PrepareRemoveCurve
	{
		get
		{
			FastCheckIsValid();
			return _PrepareRemoveCurve ?? (_PrepareRemoveCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_PrepareRemoveCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_PrepareRemoveCurve, value.NativePtr);
		}
	}

	public unsafe float PrepareRemoveReflowDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PrepareRemoveReflowDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PrepareRemoveReflowDuration) = value;
		}
	}

	public FKuroCurveFloat PrepareRemoveReflowCurve
	{
		get
		{
			FastCheckIsValid();
			return _PrepareRemoveReflowCurve ?? (_PrepareRemoveReflowCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_PrepareRemoveReflowCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_PrepareRemoveReflowCurve, value.NativePtr);
		}
	}

	public TArray<FKMDDiceScrambleTarget> StageOnePlayer0DiceArray
	{
		get
		{
			FastCheckIsValid();
			return _StageOnePlayer0DiceArray ?? (_StageOnePlayer0DiceArray = new TArray<FKMDDiceScrambleTarget>(NativePtr + __PropertyOffset_StageOnePlayer0DiceArray, this));
		}
		set
		{
			StageOnePlayer0DiceArray.CopyAssign(value);
		}
	}

	public TArray<FKMDDiceScrambleTarget> StageOnePlayer1DiceArray
	{
		get
		{
			FastCheckIsValid();
			return _StageOnePlayer1DiceArray ?? (_StageOnePlayer1DiceArray = new TArray<FKMDDiceScrambleTarget>(NativePtr + __PropertyOffset_StageOnePlayer1DiceArray, this));
		}
		set
		{
			StageOnePlayer1DiceArray.CopyAssign(value);
		}
	}

	public unsafe int StageOnePlayer1StartIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOnePlayer1StartIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOnePlayer1StartIndex) = value;
		}
	}

	public unsafe int StageOnePlayer1EndIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOnePlayer1EndIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOnePlayer1EndIndex) = value;
		}
	}

	public unsafe int StageOnePlayer2StartIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOnePlayer2StartIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOnePlayer2StartIndex) = value;
		}
	}

	public unsafe int StageOnePlayer2EndIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOnePlayer2EndIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOnePlayer2EndIndex) = value;
		}
	}

	public unsafe int StageOneRandomSeed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOneRandomSeed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOneRandomSeed) = value;
		}
	}

	public unsafe float StageOneFlyToShakeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneFlyToShakeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneFlyToShakeDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneFlyToShakeCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneFlyToShakeCurve ?? (_StageOneFlyToShakeCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneFlyToShakeCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneFlyToShakeCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneScrambleDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneScrambleDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneScrambleDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneScrambleCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneScrambleCurve ?? (_StageOneScrambleCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneScrambleCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneScrambleCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneReturnDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneReturnDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneReturnDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneReturnCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneReturnCurve ?? (_StageOneReturnCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneReturnCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneReturnCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneFlyArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneFlyArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneFlyArcHeight) = value;
		}
	}

	public unsafe float StageOneShakeGroupRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneShakeGroupRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneShakeGroupRadius) = value;
		}
	}

	public unsafe float StageOneGroupRotationTurns
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneGroupRotationTurns);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneGroupRotationTurns) = value;
		}
	}

	public unsafe float StageOneDiceRotationTurns
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneDiceRotationTurns);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneDiceRotationTurns) = value;
		}
	}

	public unsafe float StageOneShakeHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneShakeHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneShakeHeight) = value;
		}
	}

	public TArray<int> StageOnePlayer1Values
	{
		get
		{
			FastCheckIsValid();
			return _StageOnePlayer1Values ?? (_StageOnePlayer1Values = new TArray<int>(NativePtr + __PropertyOffset_StageOnePlayer1Values, this));
		}
		set
		{
			StageOnePlayer1Values.CopyAssign(value);
		}
	}

	public TArray<int> StageOnePlayer2Values
	{
		get
		{
			FastCheckIsValid();
			return _StageOnePlayer2Values ?? (_StageOnePlayer2Values = new TArray<int>(NativePtr + __PropertyOffset_StageOnePlayer2Values, this));
		}
		set
		{
			StageOnePlayer2Values.CopyAssign(value);
		}
	}

	public TArray<int> StageOneExchangePlayer1DiceIndices
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangePlayer1DiceIndices ?? (_StageOneExchangePlayer1DiceIndices = new TArray<int>(NativePtr + __PropertyOffset_StageOneExchangePlayer1DiceIndices, this));
		}
		set
		{
			StageOneExchangePlayer1DiceIndices.CopyAssign(value);
		}
	}

	public TArray<int> StageOneExchangePlayer2DiceIndices
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangePlayer2DiceIndices ?? (_StageOneExchangePlayer2DiceIndices = new TArray<int>(NativePtr + __PropertyOffset_StageOneExchangePlayer2DiceIndices, this));
		}
		set
		{
			StageOneExchangePlayer2DiceIndices.CopyAssign(value);
		}
	}

	public unsafe float StageOneExchangeLiftDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneExchangeLiftDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneExchangeLiftDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneExchangeLiftCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangeLiftCurve ?? (_StageOneExchangeLiftCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneExchangeLiftCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneExchangeLiftCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneExchangeMoveDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneExchangeMoveDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneExchangeMoveDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneExchangeMoveCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangeMoveCurve ?? (_StageOneExchangeMoveCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneExchangeMoveCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneExchangeMoveCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneExchangeLandDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneExchangeLandDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneExchangeLandDuration) = value;
		}
	}

	public FKuroCurveFloat StageOneExchangeLandCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangeLandCurve ?? (_StageOneExchangeLandCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageOneExchangeLandCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageOneExchangeLandCurve, value.NativePtr);
		}
	}

	public unsafe float StageOneExchangeLiftHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneExchangeLiftHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneExchangeLiftHeight) = value;
		}
	}

	public unsafe float StageOneExchangeFlyArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageOneExchangeFlyArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageOneExchangeFlyArcHeight) = value;
		}
	}

	public unsafe int StageOneExchangePlayer1DiceCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOneExchangePlayer1DiceCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOneExchangePlayer1DiceCount) = value;
		}
	}

	public unsafe int StageOneExchangePlayer2DiceCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageOneExchangePlayer2DiceCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageOneExchangePlayer2DiceCount) = value;
		}
	}

	public TArray<int> StageOneExchangePlayer1Values
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangePlayer1Values ?? (_StageOneExchangePlayer1Values = new TArray<int>(NativePtr + __PropertyOffset_StageOneExchangePlayer1Values, this));
		}
		set
		{
			StageOneExchangePlayer1Values.CopyAssign(value);
		}
	}

	public TArray<int> StageOneExchangePlayer2Values
	{
		get
		{
			FastCheckIsValid();
			return _StageOneExchangePlayer2Values ?? (_StageOneExchangePlayer2Values = new TArray<int>(NativePtr + __PropertyOffset_StageOneExchangePlayer2Values, this));
		}
		set
		{
			StageOneExchangePlayer2Values.CopyAssign(value);
		}
	}

	public unsafe float StageTwoShakeDiscRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoShakeDiscRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoShakeDiscRadius) = value;
		}
	}

	public unsafe float StageTwoShakeEnterDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoShakeEnterDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoShakeEnterDuration) = value;
		}
	}

	public FKuroCurveFloat StageTwoShakeEnterCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoShakeEnterCurve ?? (_StageTwoShakeEnterCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageTwoShakeEnterCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageTwoShakeEnterCurve, value.NativePtr);
		}
	}

	public unsafe float StageTwoContinueScoreDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoContinueScoreDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoContinueScoreDuration) = value;
		}
	}

	public unsafe float StageTwoShakeEnterArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoShakeEnterArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoShakeEnterArcHeight) = value;
		}
	}

	public unsafe float StageTwoShakeSpinSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoShakeSpinSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoShakeSpinSpeed) = value;
		}
	}

	public unsafe int StageTwoAddIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoAddIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoAddIndex) = value;
		}
	}

	public unsafe int StageTwoAddDiceValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoAddDiceValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoAddDiceValue) = value;
		}
	}

	public unsafe float StageTwoAddDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoAddDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoAddDuration) = value;
		}
	}

	public FKuroCurveFloat StageTwoAddCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoAddCurve ?? (_StageTwoAddCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageTwoAddCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageTwoAddCurve, value.NativePtr);
		}
	}

	public unsafe float StageTwoAddReflowDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoAddReflowDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoAddReflowDuration) = value;
		}
	}

	public FKuroCurveFloat StageTwoAddReflowCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoAddReflowCurve ?? (_StageTwoAddReflowCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageTwoAddReflowCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageTwoAddReflowCurve, value.NativePtr);
		}
	}

	public unsafe int StageTwoRemoveIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoRemoveIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoRemoveIndex) = value;
		}
	}

	public unsafe float StageTwoRemoveDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoRemoveDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoRemoveDuration) = value;
		}
	}

	public FKuroCurveFloat StageTwoRemoveCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoRemoveCurve ?? (_StageTwoRemoveCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageTwoRemoveCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageTwoRemoveCurve, value.NativePtr);
		}
	}

	public unsafe float StageTwoRemoveReflowDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageTwoRemoveReflowDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageTwoRemoveReflowDuration) = value;
		}
	}

	public FKuroCurveFloat StageTwoRemoveReflowCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoRemoveReflowCurve ?? (_StageTwoRemoveReflowCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageTwoRemoveReflowCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageTwoRemoveReflowCurve, value.NativePtr);
		}
	}

	public unsafe int StageTwoPlayer1DiceCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoPlayer1DiceCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoPlayer1DiceCount) = value;
		}
	}

	public unsafe int StageTwoPlayer2DiceCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoPlayer2DiceCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoPlayer2DiceCount) = value;
		}
	}

	public TArray<int> StageTwoPlayer1Values
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoPlayer1Values ?? (_StageTwoPlayer1Values = new TArray<int>(NativePtr + __PropertyOffset_StageTwoPlayer1Values, this));
		}
		set
		{
			StageTwoPlayer1Values.CopyAssign(value);
		}
	}

	public TArray<int> StageTwoPlayer2Values
	{
		get
		{
			FastCheckIsValid();
			return _StageTwoPlayer2Values ?? (_StageTwoPlayer2Values = new TArray<int>(NativePtr + __PropertyOffset_StageTwoPlayer2Values, this));
		}
		set
		{
			StageTwoPlayer2Values.CopyAssign(value);
		}
	}

	public unsafe int StageTwoStatusDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageTwoStatusDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageTwoStatusDiceIndex) = value;
		}
	}

	public unsafe float StageThreeShakeHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeHeight) = value;
		}
	}

	public unsafe float StageThreeShakeRiseDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeRiseDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeRiseDuration) = value;
		}
	}

	public FKuroCurveFloat StageThreeShakeRiseCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageThreeShakeRiseCurve ?? (_StageThreeShakeRiseCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageThreeShakeRiseCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageThreeShakeRiseCurve, value.NativePtr);
		}
	}

	public unsafe float StageThreeShakeMinAngularSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeMinAngularSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeMinAngularSpeed) = value;
		}
	}

	public unsafe float StageThreeShakeAngularSpeedStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeAngularSpeedStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeAngularSpeedStep) = value;
		}
	}

	public unsafe float StageThreeShakeAccelerationInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeAccelerationInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeAccelerationInterval) = value;
		}
	}

	public unsafe float StageThreeShakeMaxAngularSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeShakeMaxAngularSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeShakeMaxAngularSpeed) = value;
		}
	}

	public TArray<int> StageThreeDropExpectedValues
	{
		get
		{
			FastCheckIsValid();
			return _StageThreeDropExpectedValues ?? (_StageThreeDropExpectedValues = new TArray<int>(NativePtr + __PropertyOffset_StageThreeDropExpectedValues, this));
		}
		set
		{
			StageThreeDropExpectedValues.CopyAssign(value);
		}
	}

	public unsafe bool bStageThreeForceFallback
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStageThreeForceFallback);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStageThreeForceFallback) = value;
		}
	}

	public unsafe int StageThreeFiveToSixDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreeFiveToSixDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreeFiveToSixDiceIndex) = value;
		}
	}

	public unsafe int StageThreeFlipTargetValue
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreeFlipTargetValue);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreeFlipTargetValue) = value;
		}
	}

	public unsafe float StageThreeFlipDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeFlipDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeFlipDuration) = value;
		}
	}

	public FKuroCurveFloat StageThreeFlipCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageThreeFlipCurve ?? (_StageThreeFlipCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageThreeFlipCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageThreeFlipCurve, value.NativePtr);
		}
	}

	public unsafe int StageThreeTremblingWithRageDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreeTremblingWithRageDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreeTremblingWithRageDiceIndex) = value;
		}
	}

	public unsafe float StageThreeTremblingWithRageDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeTremblingWithRageDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeTremblingWithRageDuration) = value;
		}
	}

	public FKuroCurveFloat StageThreeTremblingWithRageCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageThreeTremblingWithRageCurve ?? (_StageThreeTremblingWithRageCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageThreeTremblingWithRageCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageThreeTremblingWithRageCurve, value.NativePtr);
		}
	}

	public unsafe int StageThreeCopySourceDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreeCopySourceDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreeCopySourceDiceIndex) = value;
		}
	}

	public unsafe int StageThreeCopyTargetDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreeCopyTargetDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreeCopyTargetDiceIndex) = value;
		}
	}

	public unsafe float StageThreeCopyDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageThreeCopyDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageThreeCopyDuration) = value;
		}
	}

	public FKuroCurveFloat StageThreeCopyCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageThreeCopyCurve ?? (_StageThreeCopyCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageThreeCopyCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageThreeCopyCurve, value.NativePtr);
		}
	}

	public unsafe int StageThreePairFirstDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreePairFirstDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreePairFirstDiceIndex) = value;
		}
	}

	public unsafe int StageThreePairSecondDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageThreePairSecondDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageThreePairSecondDiceIndex) = value;
		}
	}

	public unsafe float StageFourArrangeDiceSpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourArrangeDiceSpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourArrangeDiceSpacing) = value;
		}
	}

	public unsafe float StageFourArrangeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourArrangeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourArrangeDuration) = value;
		}
	}

	public FKuroCurveFloat StageFourArrangeCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageFourArrangeCurve ?? (_StageFourArrangeCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageFourArrangeCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageFourArrangeCurve, value.NativePtr);
		}
	}

	public unsafe float StageFourArrangeArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourArrangeArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourArrangeArcHeight) = value;
		}
	}

	public unsafe int StageFourUpGrowDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageFourUpGrowDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageFourUpGrowDiceIndex) = value;
		}
	}

	public unsafe float StageFourUpGrowDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourUpGrowDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourUpGrowDuration) = value;
		}
	}

	public FKuroCurveFloat StageFourUpGrowCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageFourUpGrowCurve ?? (_StageFourUpGrowCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageFourUpGrowCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageFourUpGrowCurve, value.NativePtr);
		}
	}

	public unsafe int StageFourGuangZhuDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageFourGuangZhuDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageFourGuangZhuDiceIndex) = value;
		}
	}

	public unsafe int StageFourOutlineDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StageFourOutlineDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StageFourOutlineDiceIndex) = value;
		}
	}

	public unsafe FLinearColor AssemblySelectedOutlineColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_AssemblySelectedOutlineColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_AssemblySelectedOutlineColor) = value;
		}
	}

	public unsafe bool bStageFourHotDiceAppendDice
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStageFourHotDiceAppendDice);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStageFourHotDiceAppendDice) = value;
		}
	}

	public unsafe float StageFourSelectionConfirmDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourSelectionConfirmDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourSelectionConfirmDuration) = value;
		}
	}

	public unsafe float StageFourResolveSelectionDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourResolveSelectionDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourResolveSelectionDuration) = value;
		}
	}

	public FKuroCurveFloat StageFourResolveSelectionCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageFourResolveSelectionCurve ?? (_StageFourResolveSelectionCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageFourResolveSelectionCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageFourResolveSelectionCurve, value.NativePtr);
		}
	}

	public unsafe float StageFourRegroupDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourRegroupDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourRegroupDuration) = value;
		}
	}

	public FKuroCurveFloat StageFourRegroupCurve
	{
		get
		{
			FastCheckIsValid();
			return _StageFourRegroupCurve ?? (_StageFourRegroupCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StageFourRegroupCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StageFourRegroupCurve, value.NativePtr);
		}
	}

	public unsafe float StageFourResolveSelectionArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StageFourResolveSelectionArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StageFourResolveSelectionArcHeight) = value;
		}
	}

	public unsafe float DiceSpacing
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiceSpacing);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiceSpacing) = value;
		}
	}

	public unsafe float StateTransitionDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StateTransitionDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StateTransitionDuration) = value;
		}
	}

	public FKuroCurveFloat StateTransitionCurve
	{
		get
		{
			FastCheckIsValid();
			return _StateTransitionCurve ?? (_StateTransitionCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_StateTransitionCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_StateTransitionCurve, value.NativePtr);
		}
	}

	public unsafe float StateTransitionArcHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_StateTransitionArcHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_StateTransitionArcHeight) = value;
		}
	}

	public unsafe int EffectDiceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EffectDiceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EffectDiceIndex) = value;
		}
	}

	public unsafe float RiseEffectHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RiseEffectHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RiseEffectHeight) = value;
		}
	}

	public unsafe float RiseEffectDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RiseEffectDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RiseEffectDuration) = value;
		}
	}

	public FKuroCurveFloat RiseEffectCurve
	{
		get
		{
			FastCheckIsValid();
			return _RiseEffectCurve ?? (_RiseEffectCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_RiseEffectCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_RiseEffectCurve, value.NativePtr);
		}
	}

	public unsafe FVector BoxInnerSize
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BoxInnerSize);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BoxInnerSize) = value;
		}
	}

	public unsafe float BoxWallThickness
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BoxWallThickness);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BoxWallThickness) = value;
		}
	}

	public unsafe bool bAddLid
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAddLid);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAddLid) = value;
		}
	}

	public unsafe float DiscRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiscRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiscRadius) = value;
		}
	}

	public unsafe float DiscHalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiscHalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiscHalfHeight) = value;
		}
	}

	public unsafe float ThrowHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ThrowHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ThrowHeight) = value;
		}
	}

	public unsafe int Seed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Seed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Seed) = value;
		}
	}

	public unsafe int BakeRandomSeed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BakeRandomSeed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BakeRandomSeed) = value;
		}
	}

	public unsafe float ShakeMinAngVel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShakeMinAngVel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShakeMinAngVel) = value;
		}
	}

	public unsafe float ShakeAngVelStep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShakeAngVelStep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShakeAngVelStep) = value;
		}
	}

	public unsafe float ShakeMaxAngVel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShakeMaxAngVel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShakeMaxAngVel) = value;
		}
	}

	public unsafe float DiceRestitution
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiceRestitution);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiceRestitution) = value;
		}
	}

	public unsafe float DiceFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiceFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiceFriction) = value;
		}
	}

	public unsafe float AngularDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AngularDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AngularDamping) = value;
		}
	}

	public unsafe float LinearDamping
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LinearDamping);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LinearDamping) = value;
		}
	}

	public unsafe float DropLinJitter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DropLinJitter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DropLinJitter) = value;
		}
	}

	public unsafe float DropAngJitter
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DropAngJitter);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DropAngJitter) = value;
		}
	}

	public unsafe int MaxAttempts
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxAttempts);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxAttempts) = value;
		}
	}

	public unsafe int SolveBaseSeed
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SolveBaseSeed);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SolveBaseSeed) = value;
		}
	}

	public unsafe float RecordDt
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecordDt);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecordDt) = value;
		}
	}

	public unsafe float MaxSimSeconds
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSimSeconds);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSimSeconds) = value;
		}
	}

	public unsafe float MinReadingAlignment
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinReadingAlignment);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinReadingAlignment) = value;
		}
	}

	public unsafe float OverlapTolerance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OverlapTolerance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OverlapTolerance) = value;
		}
	}

	public unsafe bool bDrawDebug
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDrawDebug);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDrawDebug) = value;
		}
	}

	public TArray<USkeletalMeshComponent> DiceMeshComps
	{
		get
		{
			FastCheckIsValid();
			return _DiceMeshComps ?? (_DiceMeshComps = new TArray<USkeletalMeshComponent>(NativePtr + __PropertyOffset_DiceMeshComps, this));
		}
		set
		{
			DiceMeshComps.CopyAssign(value);
		}
	}

	public TArray<USceneComponent> DiceEffectAnchorComps
	{
		get
		{
			FastCheckIsValid();
			return _DiceEffectAnchorComps ?? (_DiceEffectAnchorComps = new TArray<USceneComponent>(NativePtr + __PropertyOffset_DiceEffectAnchorComps, this));
		}
		set
		{
			DiceEffectAnchorComps.CopyAssign(value);
		}
	}

	public TArray<USceneComponent> DiceLocationEffectAnchorComps
	{
		get
		{
			FastCheckIsValid();
			return _DiceLocationEffectAnchorComps ?? (_DiceLocationEffectAnchorComps = new TArray<USceneComponent>(NativePtr + __PropertyOffset_DiceLocationEffectAnchorComps, this));
		}
		set
		{
			DiceLocationEffectAnchorComps.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ADiceThrowActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ADiceThrowActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UsePreRecordedAnimation()
	{
		__UsePreRecordedAnimation_Internal(NativePtr);
	}

	public bool UpdatePlayerDiceVisbility(int PlayerIndex, int Visibility)
	{
		return __UpdatePlayerDiceVisbility_Internal(NativePtr, PlayerIndex, Visibility);
	}

	public void StartMagicDiceManager()
	{
		__StartMagicDiceManager_Internal(NativePtr);
	}

	public void ShakeState()
	{
		__ShakeState_Internal(NativePtr);
	}

	public void Shake()
	{
		__Shake_Internal(NativePtr);
	}

	public void SelectionState()
	{
		__SelectionState_Internal(NativePtr);
	}

	public void RestartMagicDiceManager()
	{
		__RestartMagicDiceManager_Internal(NativePtr);
	}

	public void ResetAll()
	{
		__ResetAll_Internal(NativePtr);
	}

	public void Replay()
	{
		__Replay_Internal(NativePtr);
	}

	public void RemoveStageTwoShakeDice()
	{
		__RemoveStageTwoShakeDice_Internal(NativePtr);
	}

	public void RemovePrepareDice()
	{
		__RemovePrepareDice_Internal(NativePtr);
	}

	public void PreviewThrow()
	{
		__PreviewThrow_Internal(NativePtr);
	}

	public void Prepare()
	{
		__Prepare_Internal(NativePtr);
	}

	public void PlayStageThreeTremblingWithRage()
	{
		__PlayStageThreeTremblingWithRage_Internal(NativePtr);
	}

	public void PlayStageThreeShake()
	{
		__PlayStageThreeShake_Internal(NativePtr);
	}

	public void PlayStageThreePurplePair()
	{
		__PlayStageThreePurplePair_Internal(NativePtr);
	}

	public void PlayStageThreeFlipToValue()
	{
		__PlayStageThreeFlipToValue_Internal(NativePtr);
	}

	public void PlayStageThreeDrop()
	{
		__PlayStageThreeDrop_Internal(NativePtr);
	}

	public void PlayStageThreeCopy()
	{
		__PlayStageThreeCopy_Internal(NativePtr);
	}

	public void PlayStageThreeBluePair()
	{
		__PlayStageThreeBluePair_Internal(NativePtr);
	}

	public void PlayStageOneScramble()
	{
		__PlayStageOneScramble_Internal(NativePtr);
	}

	public void PlayStageOneExchange()
	{
		__PlayStageOneExchange_Internal(NativePtr);
	}

	public void PlayStageFourUpGrowRed()
	{
		__PlayStageFourUpGrowRed_Internal(NativePtr);
	}

	public void PlayStageFourUpGrowGreen()
	{
		__PlayStageFourUpGrowGreen_Internal(NativePtr);
	}

	public void PlayStageFourUpGrowGold()
	{
		__PlayStageFourUpGrowGold_Internal(NativePtr);
	}

	public void PlayStageFourResolveSelection()
	{
		__PlayStageFourResolveSelection_Internal(NativePtr);
	}

	public void PlayStageFourRedOutline()
	{
		__PlayStageFourRedOutline_Internal(NativePtr);
	}

	public void PlayStageFourHotDice()
	{
		__PlayStageFourHotDice_Internal(NativePtr);
	}

	public void PlayStageFourGuangZhu()
	{
		__PlayStageFourGuangZhu_Internal(NativePtr);
	}

	public void PlayStageFourGreenOutline()
	{
		__PlayStageFourGreenOutline_Internal(NativePtr);
	}

	public void PlayStageFourArrange()
	{
		__PlayStageFourArrange_Internal(NativePtr);
	}

	public void PlayRiseEffect()
	{
		__PlayRiseEffect_Internal(NativePtr);
	}

	public void InitializeFlow()
	{
		__InitializeFlow_Internal(NativePtr);
	}

	public void EnterStageTwoShake()
	{
		__EnterStageTwoShake_Internal(NativePtr);
	}

	public void EndMagicDiceManager()
	{
		__EndMagicDiceManager_Internal(NativePtr);
	}

	public void Drop()
	{
		__Drop_Internal(NativePtr);
	}

	public void DeletePreRecordedAnimation()
	{
		__DeletePreRecordedAnimation_Internal(NativePtr);
	}

	public void ClearStageTwoDebuff()
	{
		__ClearStageTwoDebuff_Internal(NativePtr);
	}

	public void ClearStageTwoBuff()
	{
		__ClearStageTwoBuff_Internal(NativePtr);
	}

	public void ClearStageFourUpGrow()
	{
		__ClearStageFourUpGrow_Internal(NativePtr);
	}

	public void ClearStageFourOutline()
	{
		__ClearStageFourOutline_Internal(NativePtr);
	}

	public void ClearStageFourGuangZhu()
	{
		__ClearStageFourGuangZhu_Internal(NativePtr);
	}

	public void BakeAllPreRecordedAnimations()
	{
		__BakeAllPreRecordedAnimations_Internal(NativePtr);
	}

	public void AddStageTwoShakeDice()
	{
		__AddStageTwoShakeDice_Internal(NativePtr);
	}

	public void AddStageTwoDebuff()
	{
		__AddStageTwoDebuff_Internal(NativePtr);
	}

	public void AddStageTwoBuff()
	{
		__AddStageTwoBuff_Internal(NativePtr);
	}

	public void AddPrepareDice()
	{
		__AddPrepareDice_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UsePreRecordedAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdatePlayerDiceVisbility_Internal(nint @this, int PlayerIndex, int Visibility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StartMagicDiceManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShakeState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Shake_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SelectionState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RestartMagicDiceManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetAll_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Replay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveStageTwoShakeDice_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemovePrepareDice_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreviewThrow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Prepare_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeTremblingWithRage_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeShake_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreePurplePair_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeFlipToValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeDrop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeCopy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageThreeBluePair_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageOneScramble_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageOneExchange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourUpGrowRed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourUpGrowGreen_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourUpGrowGold_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourResolveSelection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourRedOutline_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourHotDice_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourGuangZhu_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourGreenOutline_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayStageFourArrange_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayRiseEffect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeFlow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EnterStageTwoShake_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndMagicDiceManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Drop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeletePreRecordedAnimation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStageTwoDebuff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStageTwoBuff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStageFourUpGrow_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStageFourOutline_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearStageFourGuangZhu_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BakeAllPreRecordedAnimations_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddStageTwoShakeDice_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddStageTwoDebuff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddStageTwoBuff_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPrepareDice_Internal(nint @this);

	static ADiceThrowActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMagicDice.DiceThrowActor");
	}

	protected ADiceThrowActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
