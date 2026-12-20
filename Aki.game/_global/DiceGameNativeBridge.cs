using System;
using System.Collections.Generic;
using UnrealEngine;

internal sealed class DiceGameNativeBridge : IDiceGameNativeBoardApi, IDisposable
{
	private readonly UDiceGameMagicDiceFlowBridge Bridge;

	private readonly Action<int, long, int, int> FinishedHandler;

	private readonly Action<int, long, int> MilestoneHandler;

	private bool Disposed;

	public bool ClientDriven { get; }

	public int SelectionConfirmDurationMs => Milliseconds(Bridge.GetSelectionConfirmDuration());

	public int ContinueScoreDurationMs => Milliseconds(Bridge.GetContinueScoreDuration());

	public event Action<int, long, int, int>? OperationFinished;

	public event Action<int, long, int>? OperationMilestone;

	internal DiceGameNativeBridge(UnrealUObject outer, bool clientDriven = true)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		ClientDriven = clientDriven;
		Bridge = new UDiceGameMagicDiceFlowBridge(outer, (string)null, (EObjectFlags)0);
		UKuroStaticLibrary.AddToRoot((UObject)(object)Bridge);
		FinishedHandler = (int token, long id, int result, int error) =>
		{
			OperationFinished?.Invoke(token, id, result, error);
		};
		MilestoneHandler = (int token, long id, int milestone) =>
		{
			OperationMilestone?.Invoke(token, id, milestone);
		};
		Bridge.OnOperationFinished.Add(FinishedHandler);
		Bridge.OnOperationMilestone.Add(MilestoneHandler);
	}

	private bool IsValid()
	{
		if (!Disposed)
		{
			return ((UnrealObject)Bridge).IsValid();
		}
		return false;
	}

	public bool ConfigureClient(UWorld world, ADiceThrowActor? anchor)
	{
		return Bridge.ConfigureClientPresentation(world, anchor);
	}

	public FDiceGameNativePlaybackState CapturePlayback(int token)
	{
		return Bridge.GetClientPlaybackState(token);
	}

	public bool BeginInitialAppearance(int token, bool animate)
	{
		return Bridge.StartClientInitialAppearance(token, animate);
	}

	public void SetPlaybackRate(int token, float playRate)
	{
		((AActor)Bridge.GetBoundBoardActor(token)).CustomTimeDilation = playRate;
	}

	public bool StartShake(int token, float riseDuration = 0f)
	{
		return Bridge.StartOrAccelerateShake(token, riseDuration, 0f);
	}

	public bool BeginVisibility(int token, bool self, bool visible)
	{
		return Bridge.UpdatePlayerDiceVisbility((!self) ? 1 : 0, visible ? 1 : 0);
	}

	public bool IsVisibilityFinished(int token, bool self)
	{
		return Bridge.GetBoundBoardActor(token).IsPlayerDiceVisibilityFinished((!self) ? 1 : 0);
	}

	public int CreateSession(IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (!IsValid())
		{
			return 0;
		}
		int num = Bridge.BeginMatchSession(selfIds.Count, opponentIds.Count, 0f, 0f, new FVector(), 0f, LongArray(selfIds), LongArray(opponentIds));
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public bool DestroySession(int token)
	{
		if (IsValid())
		{
			return Bridge.EndMatchSession(token);
		}
		return false;
	}

	public bool IsSessionValid(int token)
	{
		if (IsValid())
		{
			return Bridge.IsSessionValid(token);
		}
		return false;
	}

	public long BeginOpeningScramble(int token, IReadOnlyList<FKMDDiceScrambleTarget> selfTargets, IReadOnlyList<FKMDDiceScrambleTarget> opponentTargets)
	{
		TArray<FKMDDiceScrambleTarget> val = new TArray<FKMDDiceScrambleTarget>();
		TArray<FKMDDiceScrambleTarget> val2 = new TArray<FKMDDiceScrambleTarget>();
		foreach (FKMDDiceScrambleTarget selfTarget in selfTargets)
		{
			val.Add(selfTarget);
		}
		foreach (FKMDDiceScrambleTarget opponentTarget in opponentTargets)
		{
			val2.Add(opponentTarget);
		}
		return Bridge.BeginStageOneScramble(token, ref val, ref val2);
	}

	public long BeginOpeningExchange(int token, IReadOnlyList<int> selfIndices, IReadOnlyList<int> opponentIndices)
	{
		TArray<int> val = new TArray<int>();
		TArray<int> val2 = new TArray<int>();
		foreach (int selfIndex in selfIndices)
		{
			val.Add(selfIndex);
		}
		foreach (int opponentIndex in opponentIndices)
		{
			val2.Add(opponentIndex);
		}
		return Bridge.BeginStageOneExchange(token, ref val, ref val2);
	}

	public long BeginPrepare(int token, bool self)
	{
		return Bridge.BeginPrepareRoll(token, self);
	}

	public long BeginThrow(int token, IReadOnlyList<DiceGameDiceFaceTarget> targets)
	{
		SplitTargets(targets, out TArray<long> ids, out TArray<int> faces);
		return Bridge.BeginThrowDice(token, ref ids, ref faces);
	}

	public long BeginFaceChange(int token, IReadOnlyList<DiceGameDiceFaceTarget> targets)
	{
		SplitTargets(targets, out TArray<long> ids, out TArray<int> faces);
		return Bridge.BeginChangeDiceFaces(token, ref ids, ref faces);
	}

	public long BeginArrange(int token)
	{
		return Bridge.BeginArrangeDice(token);
	}

	public long BeginCollect(int token, IReadOnlyList<long> ids)
	{
		UDiceGameMagicDiceFlowBridge bridge = Bridge;
		TArray<long> val = LongArray(ids);
		return bridge.BeginCollectDice(token, ref val);
	}

	public long BeginRestore(int token)
	{
		return Bridge.BeginRestoreAllDice(token);
	}

	public long BeginAdd(int token, bool self, long id, int faceIndex)
	{
		return Bridge.BeginAddDie(token, self, id, faceIndex);
	}

	public long BeginAddInPrepare(int token, IReadOnlyList<long> selfIds, IReadOnlyList<long> opponentIds)
	{
		UDiceGameMagicDiceFlowBridge bridge = Bridge;
		TArray<long> val = LongArray(selfIds);
		TArray<long> val2 = LongArray(opponentIds);
		return bridge.BeginAddDiceInPrepare(token, ref val, ref val2);
	}

	public long BeginRemove(int token, long id)
	{
		return Bridge.BeginRemoveDie(token, id);
	}

	public long BeginLoadVisuals(int token, IReadOnlyList<long> ids, IReadOnlyList<string> paths)
	{
		TArray<string> val = new TArray<string>();
		foreach (string path in paths)
		{
			val.Add(path);
		}
		UDiceGameMagicDiceFlowBridge bridge = Bridge;
		TArray<long> val2 = LongArray(ids);
		return bridge.BeginLoadDiceVisuals(token, ref val2, ref val);
	}

	public long BeginDisplay(int token, DiceGameDisplayMode mode)
	{
		return Bridge.BeginSetDisplayState(token, (int)mode);
	}

	public long BeginKeepPrepare(int token)
	{
		return Bridge.BeginKeepPrepareArea(token);
	}

	public long BeginRage(int token, long id)
	{
		return Bridge.BeginDiceRage(token, id);
	}

	public long BeginScramble(int token)
	{
		return Bridge.BeginScrambleDice(token);
	}

	public long BeginPose(int token, IReadOnlyList<long> ids, DiceGameDicePose pose, float height, float scale, float duration, bool hold)
	{
		UDiceGameMagicDiceFlowBridge bridge = Bridge;
		TArray<long> val = LongArray(ids);
		return bridge.BeginDicePose(token, ref val, (int)pose, height, scale, duration, hold);
	}

	public bool SetInteraction(int token, long id, bool selectable, DiceGameDiceSelectionStyle style)
	{
		return Bridge.SetDieInteractionState(token, id, selectable, (int)style);
	}

	public bool AbortSession(int token, long id)
	{
		if (IsValid())
		{
			return Bridge.CancelOperation(token, id);
		}
		return false;
	}

	public bool SetShakeHeld(int token, bool held)
	{
		if (IsValid())
		{
			return Bridge.SetShakeHeld(token, held);
		}
		return false;
	}

	public bool IsRollReady(int token)
	{
		if (IsValid())
		{
			return Bridge.IsStageTwoIdle(token);
		}
		return false;
	}

	public bool IsShaking(int token)
	{
		if (IsValid())
		{
			return Bridge.IsStageThreeShakeActive(token);
		}
		return false;
	}

	public bool IsSettled(int token)
	{
		if (IsValid())
		{
			return Bridge.IsStageThreeSettled(token);
		}
		return false;
	}

	public bool IsSelectionReady(int token)
	{
		if (IsValid())
		{
			return Bridge.IsStageFourArranged(token);
		}
		return false;
	}

	public int GetActiveDiceCount(int token, bool self)
	{
		return Bridge.ActiveDiceCount(token, self);
	}

	public int GetError(int token)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected I4, but got Unknown
		if (IsValid())
		{
			return (int)Bridge.LastError(token);
		}
		return -1;
	}

	public bool SetSortPoint(int token, long id, int point)
	{
		return Bridge.SetDieSortPoint(token, id, point);
	}

	public bool SetVisualPath(int token, long id, string path)
	{
		return Bridge.SetDieBlueprintPath(token, id, path);
	}

	public void ApplySelection(int token, IReadOnlyList<int> selected, bool legal)
	{
		HashSet<int> hashSet = new HashSet<int>(selected);
		foreach (DiceGameDiceEntityRecord diceInfo in GetDiceInfos(token))
		{
			int num = 0;
			if (diceInfo.IncId >= int.MinValue && diceInfo.IncId <= int.MaxValue && hashSet.Contains((int)diceInfo.IncId))
			{
				num = (legal ? 1 : 2);
			}
			Bridge.SetDieInteractionState(token, diceInfo.IncId, false, num);
		}
	}

	public bool TryGetScreenPosition(int token, long id, out FVector2D position)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		position = default;
		if (IsValid())
		{
			return Bridge.GetDieScreenPosition(token, id, ref position);
		}
		return false;
	}

	public USceneComponent? GetBoardRoot(int token)
	{
		ADiceGameDiceBoardActor? board = GetBoard(token);
		if (board == null)
		{
			return null;
		}
		return ((AActor)board).K2_GetRootComponent();
	}

	public USkeletalMeshComponent? GetMesh(int token, long id)
	{
		ADiceGameDiceBoardActor? board = GetBoard(token);
		if (board == null)
		{
			return null;
		}
		return board.GetDieComponent(id);
	}

	private ADiceGameDiceBoardActor? GetBoard(int token)
	{
		if (!IsSessionValid(token))
		{
			return null;
		}
		ADiceGameDiceBoardActor boundBoardActor = Bridge.GetBoundBoardActor(token);
		if (boundBoardActor == null || !((UnrealObject)boundBoardActor).IsValid())
		{
			return null;
		}
		return boundBoardActor;
	}

	public bool TryHitDie(int token, out long id)
	{
		id = -1L;
		if (IsValid())
		{
			return Bridge.TryHitDie(token, ref id);
		}
		return false;
	}

	public bool TryHitDieAtScreenPosition(int token, FVector2D position, out long id)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		id = -1L;
		ADiceGameDiceBoardActor? board = GetBoard(token);
		if (board == null)
		{
			return false;
		}
		return board.TryHitDieAtScreenPosition(position, ref id);
	}

	public bool SetHoveredDie(int token, long id)
	{
		if (IsValid())
		{
			return Bridge.SetHoveredDie(token, id);
		}
		return false;
	}

	public IReadOnlyList<DiceGameDiceEntityRecord> GetDiceInfos(int token)
	{
		List<DiceGameDiceEntityRecord> list = new List<DiceGameDiceEntityRecord>();
		if (!IsSessionValid(token))
		{
			return list;
		}
		TArray<FDiceGameBoardDieInfo> diceInfos = Bridge.GetDiceInfos(token);
		for (int i = 0; i < diceInfos.Num(); i++)
		{
			FDiceGameBoardDieInfo val = diceInfos.Get(i);
			list.Add(new DiceGameDiceEntityRecord(val.IncId, val.bPlayer1, val.LocalIndex, val.GlobalIndex));
		}
		return list;
	}

	public void Dispose()
	{
		if (!Disposed)
		{
			if (((UnrealObject)Bridge).IsValid())
			{
				Bridge.ShutdownBridge();
				Bridge.OnOperationFinished.Remove(FinishedHandler);
				Bridge.OnOperationMilestone.Remove(MilestoneHandler);
			}
			Disposed = true;
			OperationFinished = null;
			OperationMilestone = null;
		}
	}

	private static int Milliseconds(float seconds)
	{
		return Math.Max(0, (int)Math.Round(seconds * 1000f));
	}

	private static TArray<long> LongArray(IReadOnlyList<long> source)
	{
		TArray<long> val = new TArray<long>();
		foreach (long item in source)
		{
			val.Add(item);
		}
		return val;
	}

	private static void SplitTargets(IReadOnlyList<DiceGameDiceFaceTarget> targets, out TArray<long> ids, out TArray<int> faces)
	{
		ids = new TArray<long>();
		faces = new TArray<int>();
		foreach (DiceGameDiceFaceTarget target in targets)
		{
			ids.Add(target.IncId);
			faces.Add(target.FaceIndex);
		}
	}
}
