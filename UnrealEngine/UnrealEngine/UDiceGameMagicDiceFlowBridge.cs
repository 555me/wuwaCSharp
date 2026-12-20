#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMagicDice.DiceGameMagicDiceFlowBridge")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public class UDiceGameMagicDiceFlowBridge : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMagicDice.DiceGameMagicDiceFlowBridge";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnDieClicked;

	private FDiceGameBridgeDieClicked? _OnDieClicked;

	internal static int __PropertyOffset_OnDieDetailsRequested;

	private FDiceGameBridgeDieClicked? _OnDieDetailsRequested;

	internal static int __PropertyOffset_OnDiePressProgress;

	private FDiceGameBridgeDiePressProgress? _OnDiePressProgress;

	internal static int __PropertyOffset_OnOperationFinished;

	private FDiceGameOperationFinished? _OnOperationFinished;

	internal static int __PropertyOffset_OnOperationMilestone;

	private FDiceGameOperationMilestone? _OnOperationMilestone;

	public FDiceGameBridgeDieClicked OnDieClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnDieClicked ?? (_OnDieClicked = new FDiceGameBridgeDieClicked(NativePtr + __PropertyOffset_OnDieClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDieClicked, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameBridgeDieClicked OnDieDetailsRequested
	{
		get
		{
			FastCheckIsValid();
			return _OnDieDetailsRequested ?? (_OnDieDetailsRequested = new FDiceGameBridgeDieClicked(NativePtr + __PropertyOffset_OnDieDetailsRequested, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDieDetailsRequested, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameBridgeDiePressProgress OnDiePressProgress
	{
		get
		{
			FastCheckIsValid();
			return _OnDiePressProgress ?? (_OnDiePressProgress = new FDiceGameBridgeDiePressProgress(NativePtr + __PropertyOffset_OnDiePressProgress, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnDiePressProgress, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameOperationFinished OnOperationFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnOperationFinished ?? (_OnOperationFinished = new FDiceGameOperationFinished(NativePtr + __PropertyOffset_OnOperationFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnOperationFinished, value?.NativePtr ?? 0);
		}
	}

	public FDiceGameOperationMilestone OnOperationMilestone
	{
		get
		{
			FastCheckIsValid();
			return _OnOperationMilestone ?? (_OnOperationMilestone = new FDiceGameOperationMilestone(NativePtr + __PropertyOffset_OnOperationMilestone, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnOperationMilestone, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDiceGameMagicDiceFlowBridge()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDiceGameMagicDiceFlowBridge(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public bool Wobble(int SessionToken, long IncId, float Duration)
	{
		return __Wobble_Internal(NativePtr, SessionToken, IncId, Duration);
	}

	public bool UpdatePlayerDiceVisbility(int PlayerIndex, int Visibility)
	{
		return __UpdatePlayerDiceVisbility_Internal(NativePtr, PlayerIndex, Visibility);
	}

	public unsafe bool TryHitDie(int SessionToken, ref long OutIncId)
	{
		fixed (long* ptr = &OutIncId)
		{
			void* ptr2 = ptr;
			return __TryHitDie_Internal(NativePtr, SessionToken, ref OutIncId);
		}
	}

	public bool StartOrAccelerateShake(int SessionToken, float RiseDuration, float ShakeHeight)
	{
		return __StartOrAccelerateShake_Internal(NativePtr, SessionToken, RiseDuration, ShakeHeight);
	}

	public bool StartManager()
	{
		return __StartManager_Internal(NativePtr);
	}

	public bool StartClientInitialAppearance(int SessionToken, bool bAnimate)
	{
		return __StartClientInitialAppearance_Internal(NativePtr, SessionToken, bAnimate);
	}

	public void ShutdownBridge()
	{
		__ShutdownBridge_Internal(NativePtr);
	}

	public bool SetShakeHeld(int SessionToken, bool bHeld)
	{
		return __SetShakeHeld_Internal(NativePtr, SessionToken, bHeld);
	}

	public bool SetHoveredDie(int SessionToken, long IncId)
	{
		return __SetHoveredDie_Internal(NativePtr, SessionToken, IncId);
	}

	public bool SetDieSortPoint(int SessionToken, long IncId, int Point)
	{
		return __SetDieSortPoint_Internal(NativePtr, SessionToken, IncId, Point);
	}

	public bool SetDieInteractionState(int SessionToken, long IncId, bool bSelectable, int SelectionState)
	{
		return __SetDieInteractionState_Internal(NativePtr, SessionToken, IncId, bSelectable, SelectionState);
	}

	public unsafe bool SetDieBlueprintPath(int SessionToken, long IncId, string DiceBlueprintPath)
	{
		FString DiceBlueprintPath2 = FString.AllocTemp(DiceBlueprintPath);
		bool result = __SetDieBlueprintPath_Internal(NativePtr, SessionToken, IncId, in DiceBlueprintPath2);
		FString.NativeDestruct(&DiceBlueprintPath2);
		return result;
	}

	public bool SetBoardPresentationState(int SessionToken, int State)
	{
		return __SetBoardPresentationState_Internal(NativePtr, SessionToken, State);
	}

	public bool SetBoardInteractionEnabled(int SessionToken, bool bEnabled)
	{
		return __SetBoardInteractionEnabled_Internal(NativePtr, SessionToken, bEnabled);
	}

	public bool ResolveSelection(int SessionToken, in TArray<long>? IncIds, float Duration)
	{
		return __ResolveSelection_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr, Duration);
	}

	public bool ResolveHotDice(int SessionToken)
	{
		return __ResolveHotDice_Internal(NativePtr, SessionToken);
	}

	public bool RemoveShakeDice(int SessionToken, long IncId)
	{
		return __RemoveShakeDice_Internal(NativePtr, SessionToken, IncId);
	}

	public bool PrepareHotDiceForAdd(int SessionToken)
	{
		return __PrepareHotDiceForAdd_Internal(NativePtr, SessionToken);
	}

	public bool PlayStageOneScramble(int SessionToken, in TArray<FKMDDiceScrambleTarget>? Player0DiceArray, in TArray<FKMDDiceScrambleTarget>? Player1DiceArray)
	{
		return __PlayStageOneScramble_Internal(NativePtr, SessionToken, (Player0DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr, (Player1DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr);
	}

	public EDiceGameFlowError LastError(int SessionToken)
	{
		return __LastError_Internal(NativePtr, SessionToken);
	}

	public bool IsStageTwoIdle(int SessionToken)
	{
		return __IsStageTwoIdle_Internal(NativePtr, SessionToken);
	}

	public bool IsStageThreeShakeActive(int SessionToken)
	{
		return __IsStageThreeShakeActive_Internal(NativePtr, SessionToken);
	}

	public bool IsStageThreeSettled(int SessionToken)
	{
		return __IsStageThreeSettled_Internal(NativePtr, SessionToken);
	}

	public bool IsStageFourArranged(int SessionToken)
	{
		return __IsStageFourArranged_Internal(NativePtr, SessionToken);
	}

	public bool IsSessionValid(int SessionToken)
	{
		return __IsSessionValid_Internal(NativePtr, SessionToken);
	}

	public bool IsManagerStarted()
	{
		return __IsManagerStarted_Internal(NativePtr);
	}

	public bool IsFlowAnimating(int SessionToken)
	{
		return __IsFlowAnimating_Internal(NativePtr, SessionToken);
	}

	public bool HasAddedDiceAppeared(int SessionToken)
	{
		return __HasAddedDiceAppeared_Internal(NativePtr, SessionToken);
	}

	public void HandleBoardDiePressProgress(long IncId, float Progress)
	{
		__HandleBoardDiePressProgress_Internal(NativePtr, IncId, Progress);
	}

	public void HandleBoardDieDetailsRequested(long IncId)
	{
		__HandleBoardDieDetailsRequested_Internal(NativePtr, IncId);
	}

	public void HandleBoardDieClicked(long IncId)
	{
		__HandleBoardDieClicked_Internal(NativePtr, IncId);
	}

	public bool GetStageOneScrambleTargets(int SessionToken, ref TArray<FKMDDiceScrambleTarget>? OutPlayer0DiceArray, ref TArray<FKMDDiceScrambleTarget>? OutPlayer1DiceArray)
	{
		return __GetStageOneScrambleTargets_Internal(NativePtr, SessionToken, (OutPlayer0DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr, (OutPlayer1DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr);
	}

	public float GetSelectionConfirmDuration()
	{
		return __GetSelectionConfirmDuration_Internal(NativePtr);
	}

	public unsafe bool GetDieScreenPosition(int SessionToken, long IncId, ref FVector2D OutScreenPosition)
	{
		fixed (FVector2D* ptr = &OutScreenPosition)
		{
			void* ptr2 = ptr;
			return __GetDieScreenPosition_Internal(NativePtr, SessionToken, IncId, ref OutScreenPosition);
		}
	}

	public TArray<FDiceGameBoardDieInfo> GetDiceInfos(int SessionToken)
	{
		return new TArray<FDiceGameBoardDieInfo>(__GetDiceInfos_Internal(NativePtr, SessionToken), null);
	}

	public float GetContinueScoreDuration()
	{
		return __GetContinueScoreDuration_Internal(NativePtr);
	}

	public FDiceGameNativePlaybackState GetClientPlaybackState(int SessionToken)
	{
		return new FDiceGameNativePlaybackState(__GetClientPlaybackState_Internal(NativePtr, SessionToken), null);
	}

	public ADiceGameDiceBoardActor? GetBoundBoardActor(int SessionToken)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ADiceGameDiceBoardActor>(__GetBoundBoardActor_Internal(NativePtr, SessionToken));
	}

	public bool FlipToValue(int SessionToken, long IncId, int TargetValue)
	{
		return __FlipToValue_Internal(NativePtr, SessionToken, IncId, TargetValue);
	}

	public bool FiveToSixBatch(int SessionToken, in TArray<long>? IncIds)
	{
		return __FiveToSixBatch_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr);
	}

	public bool FiveToSix(int SessionToken, long IncId)
	{
		return __FiveToSix_Internal(NativePtr, SessionToken, IncId);
	}

	public bool EnterStageTwo(int SessionToken, bool bPlayer1, float DiscRadius, float EnterDuration)
	{
		return __EnterStageTwo_Internal(NativePtr, SessionToken, bPlayer1, DiscRadius, EnterDuration);
	}

	public bool EndMatchSession(int SessionToken)
	{
		return __EndMatchSession_Internal(NativePtr, SessionToken);
	}

	public void EndManager()
	{
		__EndManager_Internal(NativePtr);
	}

	public bool Drop(int SessionToken, bool bPlayer1, in TArray<int>? ExpectedValues)
	{
		return __Drop_Internal(NativePtr, SessionToken, bPlayer1, (ExpectedValues ?? new TArray<int>()).NativePtr);
	}

	public bool ConfigureClientPresentation(UWorld? World, ADiceThrowActor? Anchor)
	{
		return __ConfigureClientPresentation_Internal(NativePtr, World?.NativePtr ?? IntPtr.Zero, Anchor?.NativePtr ?? IntPtr.Zero);
	}

	public bool CancelOperation(int SessionToken, long OperationId)
	{
		return __CancelOperation_Internal(NativePtr, SessionToken, OperationId);
	}

	public bool BindBoardActor(int SessionToken, ADiceGameDiceBoardActor? BoardActor)
	{
		return __BindBoardActor_Internal(NativePtr, SessionToken, BoardActor?.NativePtr ?? IntPtr.Zero);
	}

	public long BeginThrowDice(int SessionToken, in TArray<long>? IncIds, in TArray<int>? FaceIndices)
	{
		return __BeginThrowDice_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr, (FaceIndices ?? new TArray<int>()).NativePtr);
	}

	public long BeginStageOneScramble(int SessionToken, in TArray<FKMDDiceScrambleTarget>? Player0DiceArray, in TArray<FKMDDiceScrambleTarget>? Player1DiceArray)
	{
		return __BeginStageOneScramble_Internal(NativePtr, SessionToken, (Player0DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr, (Player1DiceArray ?? new TArray<FKMDDiceScrambleTarget>()).NativePtr);
	}

	public long BeginStageOneExchange(int SessionToken, in TArray<int>? Player0Indices, in TArray<int>? Player1Indices)
	{
		return __BeginStageOneExchange_Internal(NativePtr, SessionToken, (Player0Indices ?? new TArray<int>()).NativePtr, (Player1Indices ?? new TArray<int>()).NativePtr);
	}

	public long BeginSetDisplayState(int SessionToken, int State)
	{
		return __BeginSetDisplayState_Internal(NativePtr, SessionToken, State);
	}

	public long BeginScrambleDice(int SessionToken)
	{
		return __BeginScrambleDice_Internal(NativePtr, SessionToken);
	}

	public long BeginRestoreAllDice(int SessionToken)
	{
		return __BeginRestoreAllDice_Internal(NativePtr, SessionToken);
	}

	public long BeginRemoveDie(int SessionToken, long IncId)
	{
		return __BeginRemoveDie_Internal(NativePtr, SessionToken, IncId);
	}

	public long BeginPrepareRoll(int SessionToken, bool bPlayer1)
	{
		return __BeginPrepareRoll_Internal(NativePtr, SessionToken, bPlayer1);
	}

	public int BeginMatchSession(int Player1DiceCount, int Player2DiceCount, float DiceScale, float DiceSpacing, FVector BoxInnerSize, float BoxWallThickness, TArray<long>? Player1IncIds, TArray<long>? Player2IncIds)
	{
		return __BeginMatchSession_Internal(NativePtr, Player1DiceCount, Player2DiceCount, DiceScale, DiceSpacing, BoxInnerSize, BoxWallThickness, (Player1IncIds ?? new TArray<long>()).NativePtr, (Player2IncIds ?? new TArray<long>()).NativePtr);
	}

	public long BeginLoadDiceVisuals(int SessionToken, in TArray<long>? IncIds, in TArray<string>? BlueprintPaths)
	{
		return __BeginLoadDiceVisuals_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr, (BlueprintPaths ?? new TArray<string>()).NativePtr);
	}

	public long BeginKeepPrepareArea(int SessionToken)
	{
		return __BeginKeepPrepareArea_Internal(NativePtr, SessionToken);
	}

	public long BeginDiceRage(int SessionToken, long IncId)
	{
		return __BeginDiceRage_Internal(NativePtr, SessionToken, IncId);
	}

	public long BeginDicePose(int SessionToken, in TArray<long>? IncIds, int Mode, float Height, float Scale, float Duration, bool bHold)
	{
		return __BeginDicePose_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr, Mode, Height, Scale, Duration, bHold);
	}

	public long BeginCollectDice(int SessionToken, in TArray<long>? IncIds)
	{
		return __BeginCollectDice_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr);
	}

	public long BeginChangeDiceFaces(int SessionToken, in TArray<long>? IncIds, in TArray<int>? FaceIndices)
	{
		return __BeginChangeDiceFaces_Internal(NativePtr, SessionToken, (IncIds ?? new TArray<long>()).NativePtr, (FaceIndices ?? new TArray<int>()).NativePtr);
	}

	public long BeginArrangeDice(int SessionToken)
	{
		return __BeginArrangeDice_Internal(NativePtr, SessionToken);
	}

	public long BeginAddDie(int SessionToken, bool bPlayer1, long IncId, int FaceIndex)
	{
		return __BeginAddDie_Internal(NativePtr, SessionToken, bPlayer1, IncId, FaceIndex);
	}

	public long BeginAddDiceInPrepare(int SessionToken, in TArray<long>? Player1IncIds, in TArray<long>? Player2IncIds)
	{
		return __BeginAddDiceInPrepare_Internal(NativePtr, SessionToken, (Player1IncIds ?? new TArray<long>()).NativePtr, (Player2IncIds ?? new TArray<long>()).NativePtr);
	}

	public bool Arrange(int SessionToken, float DiceSpacing, float Duration)
	{
		return __Arrange_Internal(NativePtr, SessionToken, DiceSpacing, Duration);
	}

	public bool AppendHotDice(int SessionToken)
	{
		return __AppendHotDice_Internal(NativePtr, SessionToken);
	}

	public bool AddShakeDice(int SessionToken, long IncId, int DiceValue)
	{
		return __AddShakeDice_Internal(NativePtr, SessionToken, IncId, DiceValue);
	}

	public bool AddDieToSide(int SessionToken, bool bPlayer1, long IncId, int DiceValue)
	{
		return __AddDieToSide_Internal(NativePtr, SessionToken, bPlayer1, IncId, DiceValue);
	}

	public bool AddDiceInPrepare(int SessionToken, in TArray<long>? Player1IncIds, in TArray<long>? Player2IncIds, int DiceValue)
	{
		return __AddDiceInPrepare_Internal(NativePtr, SessionToken, (Player1IncIds ?? new TArray<long>()).NativePtr, (Player2IncIds ?? new TArray<long>()).NativePtr, DiceValue);
	}

	public int ActiveDiceCount(int SessionToken, bool bPlayer1)
	{
		return __ActiveDiceCount_Internal(NativePtr, SessionToken, bPlayer1);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Wobble_Internal(nint @this, int SessionToken, long IncId, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UpdatePlayerDiceVisbility_Internal(nint @this, int PlayerIndex, int Visibility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryHitDie_Internal(nint @this, int SessionToken, ref long OutIncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartOrAccelerateShake_Internal(nint @this, int SessionToken, float RiseDuration, float ShakeHeight);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __StartClientInitialAppearance_Internal(nint @this, int SessionToken, bool bAnimate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ShutdownBridge_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetShakeHeld_Internal(nint @this, int SessionToken, bool bHeld);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetHoveredDie_Internal(nint @this, int SessionToken, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetDieSortPoint_Internal(nint @this, int SessionToken, long IncId, int Point);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetDieInteractionState_Internal(nint @this, int SessionToken, long IncId, bool bSelectable, int SelectionState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetDieBlueprintPath_Internal(nint @this, int SessionToken, long IncId, in FString DiceBlueprintPath);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoardPresentationState_Internal(nint @this, int SessionToken, int State);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetBoardInteractionEnabled_Internal(nint @this, int SessionToken, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ResolveSelection_Internal(nint @this, int SessionToken, nint IncIds, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ResolveHotDice_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveShakeDice_Internal(nint @this, int SessionToken, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PrepareHotDiceForAdd_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __PlayStageOneScramble_Internal(nint @this, int SessionToken, nint Player0DiceArray, nint Player1DiceArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EDiceGameFlowError __LastError_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStageTwoIdle_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStageThreeShakeActive_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStageThreeSettled_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStageFourArranged_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSessionValid_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsManagerStarted_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsFlowAnimating_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasAddedDiceAppeared_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleBoardDiePressProgress_Internal(nint @this, long IncId, float Progress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleBoardDieDetailsRequested_Internal(nint @this, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __HandleBoardDieClicked_Internal(nint @this, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetStageOneScrambleTargets_Internal(nint @this, int SessionToken, nint OutPlayer0DiceArray, nint OutPlayer1DiceArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSelectionConfirmDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetDieScreenPosition_Internal(nint @this, int SessionToken, long IncId, ref FVector2D OutScreenPosition);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDiceInfos_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetContinueScoreDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetClientPlaybackState_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBoundBoardActor_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FlipToValue_Internal(nint @this, int SessionToken, long IncId, int TargetValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FiveToSixBatch_Internal(nint @this, int SessionToken, nint IncIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FiveToSix_Internal(nint @this, int SessionToken, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EnterStageTwo_Internal(nint @this, int SessionToken, bool bPlayer1, float DiscRadius, float EnterDuration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __EndMatchSession_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __EndManager_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Drop_Internal(nint @this, int SessionToken, bool bPlayer1, nint ExpectedValues);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ConfigureClientPresentation_Internal(nint @this, nint World, nint Anchor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CancelOperation_Internal(nint @this, int SessionToken, long OperationId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BindBoardActor_Internal(nint @this, int SessionToken, nint BoardActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginThrowDice_Internal(nint @this, int SessionToken, nint IncIds, nint FaceIndices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginStageOneScramble_Internal(nint @this, int SessionToken, nint Player0DiceArray, nint Player1DiceArray);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginStageOneExchange_Internal(nint @this, int SessionToken, nint Player0Indices, nint Player1Indices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginSetDisplayState_Internal(nint @this, int SessionToken, int State);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginScrambleDice_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginRestoreAllDice_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginRemoveDie_Internal(nint @this, int SessionToken, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginPrepareRoll_Internal(nint @this, int SessionToken, bool bPlayer1);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __BeginMatchSession_Internal(nint @this, int Player1DiceCount, int Player2DiceCount, float DiceScale, float DiceSpacing, FVector BoxInnerSize, float BoxWallThickness, nint Player1IncIds, nint Player2IncIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginLoadDiceVisuals_Internal(nint @this, int SessionToken, nint IncIds, nint BlueprintPaths);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginKeepPrepareArea_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginDiceRage_Internal(nint @this, int SessionToken, long IncId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginDicePose_Internal(nint @this, int SessionToken, nint IncIds, int Mode, float Height, float Scale, float Duration, bool bHold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginCollectDice_Internal(nint @this, int SessionToken, nint IncIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginChangeDiceFaces_Internal(nint @this, int SessionToken, nint IncIds, nint FaceIndices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginArrangeDice_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginAddDie_Internal(nint @this, int SessionToken, bool bPlayer1, long IncId, int FaceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern long __BeginAddDiceInPrepare_Internal(nint @this, int SessionToken, nint Player1IncIds, nint Player2IncIds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __Arrange_Internal(nint @this, int SessionToken, float DiceSpacing, float Duration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AppendHotDice_Internal(nint @this, int SessionToken);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddShakeDice_Internal(nint @this, int SessionToken, long IncId, int DiceValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddDieToSide_Internal(nint @this, int SessionToken, bool bPlayer1, long IncId, int DiceValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddDiceInPrepare_Internal(nint @this, int SessionToken, nint Player1IncIds, nint Player2IncIds, int DiceValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __ActiveDiceCount_Internal(nint @this, int SessionToken, bool bPlayer1);

	static UDiceGameMagicDiceFlowBridge()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMagicDice.DiceGameMagicDiceFlowBridge");
	}

	protected UDiceGameMagicDiceFlowBridge(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
