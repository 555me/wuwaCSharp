using System;
using System.Collections.Generic;
using UnrealEngine;

internal interface IDiceGameNativeBoardApi : IDisposable
{
	bool ClientDriven => false;

	int SelectionConfirmDurationMs { get; }

	int ContinueScoreDurationMs { get; }

	event Action<int, long, int, int>? OperationFinished;

	event Action<int, long, int>? OperationMilestone;

	bool ConfigureClient(UWorld world, ADiceThrowActor? anchor)
	{
		return false;
	}

	FDiceGameNativePlaybackState CapturePlayback(int token)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return new FDiceGameNativePlaybackState();
	}

	bool BeginInitialAppearance(int token, bool animate)
	{
		return false;
	}

	bool StartShake(int token, float riseDuration = 0f)
	{
		return false;
	}

	void SetPlaybackRate(int token, float playRate)
	{
	}

	bool BeginVisibility(int token, bool self, bool visible)
	{
		return false;
	}

	bool IsVisibilityFinished(int token, bool self)
	{
		return true;
	}

	int CreateSession(IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds);

	bool DestroySession(int token);

	bool IsSessionValid(int token);

	long BeginPrepare(int token, bool self);

	long BeginThrow(int token, IReadOnlyList<DiceGameDiceFaceTarget> targets);

	long BeginFaceChange(int token, IReadOnlyList<DiceGameDiceFaceTarget> targets);

	long BeginArrange(int token);

	long BeginCollect(int token, IReadOnlyList<long> ids);

	long BeginRestore(int token);

	long BeginAdd(int token, bool self, long id, int faceIndex);

	long BeginAddInPrepare(int token, IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds);

	long BeginRemove(int token, long id);

	long BeginLoadVisuals(int token, IReadOnlyList<long> ids, IReadOnlyList<string> paths);

	long BeginDisplay(int token, DiceGameDisplayMode mode);

	long BeginKeepPrepare(int token);

	long BeginRage(int token, long id);

	long BeginScramble(int token);

	long BeginOpeningScramble(int token, IReadOnlyList<FKMDDiceScrambleTarget> selfTargets, IReadOnlyList<FKMDDiceScrambleTarget> opponentTargets)
	{
		return 0L;
	}

	long BeginOpeningExchange(int token, IReadOnlyList<int> selfIndices, IReadOnlyList<int> opponentIndices)
	{
		return 0L;
	}

	long BeginPose(int token, IReadOnlyList<long> ids, DiceGameDicePose pose, float height, float scale, float duration, bool hold);

	bool SetInteraction(int token, long id, bool selectable, DiceGameDiceSelectionStyle style);

	bool AbortSession(int token, long id);

	bool SetShakeHeld(int token, bool held);

	bool IsRollReady(int token);

	bool IsShaking(int token);

	bool IsSettled(int token);

	bool IsSelectionReady(int token);

	int GetActiveDiceCount(int token, bool self);

	IReadOnlyList<DiceGameDiceEntityRecord> GetDiceInfos(int token);

	bool SetSortPoint(int token, long id, int point);

	bool SetVisualPath(int token, long id, string path);

	void ApplySelection(int token, IReadOnlyList<int> selected, bool legal);

	bool TryGetScreenPosition(int token, long id, out FVector2D position);

	USceneComponent? GetBoardRoot(int token);

	USkeletalMeshComponent? GetMesh(int token, long id);

	bool TryHitDie(int token, out long id);

	bool TryHitDieAtScreenPosition(int token, FVector2D position, out long id);

	bool SetHoveredDie(int token, long id);

	int GetError(int token);
}
