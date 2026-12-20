using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

[Model(0)]
public class DartsModel : ModelBase
{
	private DartsRuntimeConfig? RuntimeConfigInternal;

	private DartsMatchState MatchStateInternal = DartsMatchStateFactory.CreateIdle();

	private DartsPendingThrowResult[] SinglePendingInput = new DartsPendingThrowResult[1];

	private List<DartsPendingThrowResult> PendingThrowBuffer = new List<DartsPendingThrowResult>(3);

	private List<DartsThrowRecord> TurnRecordBuffer = new List<DartsThrowRecord>(3);

	private List<DartsThrowRecord> AllRecordBuffer = new List<DartsThrowRecord>();

	private List<DartsBlockedRegion> PlayerBlockedRegionBuffer = new List<DartsBlockedRegion>(3);

	private List<string> CommittedThrowIdBuffer = new List<string>();

	private List<string> CommittedActionIdBuffer = new List<string>();

	private HashSet<string> CommittedThrowIdSet = new HashSet<string>();

	private HashSet<string> CommittedActionIdSet = new HashSet<string>();

	private Dictionary<string, DartsThrowRecord> CommittedRecordByThrowId = new Dictionary<string, DartsThrowRecord>();

	private static DartsModel? _Instance;

	public DartsRuntimeConfig? RuntimeConfig => RuntimeConfigInternal;

	public DartsMatchState MatchState => MatchStateInternal;

	public EDartsStage Stage => MatchStateInternal.Stage;

	public DartsPendingThrowResult? PendingThrow => MatchStateInternal.PendingThrow;

	public IReadOnlyList<DartsPendingThrowResult> PendingThrows => MatchStateInternal.PendingThrows;

	public List<DartsThrowRecord> TurnRecords => MatchStateInternal.TurnRecords;

	public static DartsModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearMatch();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearMatch();
		return true;
	}

	public DartsResult ResetMatch(DartsRuntimeConfig config, DartsFormalStartRequest request, DartsMatchIdentity identity)
	{
		if (Stage != EDartsStage.Idle)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts ResetMatch requires Idle stage");
		}
		if (!config.Rule.ModeRules.TryGetValue(request.Mode, out DartsModeRule value) || value == null)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidConfig, $"Darts mode rule is missing: {request.Mode}");
		}
		int capacity = value.RoundLimit * 3 * 2;
		PendingThrowBuffer = new List<DartsPendingThrowResult>(3);
		TurnRecordBuffer = new List<DartsThrowRecord>(3);
		AllRecordBuffer = new List<DartsThrowRecord>(capacity);
		PlayerBlockedRegionBuffer = new List<DartsBlockedRegion>(3);
		CommittedThrowIdBuffer = new List<string>(capacity);
		CommittedActionIdBuffer = new List<string>(capacity);
		CommittedThrowIdSet = new HashSet<string>(capacity);
		CommittedActionIdSet = new HashSet<string>(capacity);
		CommittedRecordByThrowId = new Dictionary<string, DartsThrowRecord>(capacity);
		RuntimeConfigInternal = config;
		MatchStateInternal = new DartsMatchState
		{
			LaunchStage = EDartsLaunchStage.Prepare,
			Stage = EDartsStage.Idle,
			MatchId = identity.MatchId,
			MatchGeneration = identity.Generation,
			MatchStartAttemptId = identity.StartAttemptId,
			MachineEntityId = request.MachineEntityId,
			Mode = request.Mode,
			Round = 1,
			RoundLimit = value.RoundLimit,
			ActingSide = EDartsSide.Player,
			PlayerRemain = value.InitialScore,
			OpponentRemain = value.InitialScore,
			PendingThrow = null,
			PendingThrows = PendingThrowBuffer,
			ActiveActionId = null,
			CommittedThrowIds = CommittedThrowIdBuffer,
			CommittedActionIds = CommittedActionIdBuffer,
			TurnRecords = TurnRecordBuffer,
			AllRecords = AllRecordBuffer,
			PlayerScoreBlockedRegions = PlayerBlockedRegionBuffer,
			Aim = null,
			Qte = null,
			SelectedDartId = request.DartId,
			SelectedOpponentId = request.OpponentId,
			SelectedCompetitorId = request.CompetitorId,
			UseOpponentHologram = request.UseOpponentHologram,
			FinishState = EDartsFinishState.None,
			CheckoutWinner = null,
			FinishPayload = null
		};
		return DartsResult.Ok();
	}

	public void SetLaunchStage(EDartsLaunchStage stage)
	{
		Update(new DartsMatchStatePatch
		{
			LaunchStage = stage
		});
	}

	public EDartsStage SetStage(EDartsStage stage)
	{
		EDartsStage stage2 = Stage;
		Update(new DartsMatchStatePatch
		{
			Stage = stage
		});
		return stage2;
	}

	public void SetThrowSimulationState(DartsAimState aim, DartsQteState qte)
	{
		Update(new DartsMatchStatePatch
		{
			Aim = aim,
			Qte = qte
		});
	}

	public DartsResult BeginTurn(EDartsSide side)
	{
		if (PendingThrow != null || PendingThrows.Count > 0)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts BeginTurn requires no pending throw");
		}
		TurnRecordBuffer.Clear();
		Update(new DartsMatchStatePatch
		{
			ActingSide = side,
			TurnRecords = TurnRecordBuffer,
			Aim = null,
			Qte = null
		});
		return DartsResult.Ok();
	}

	public DartsResult AdvanceRound()
	{
		if (MatchStateInternal.ActingSide != EDartsSide.Opponent)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts AdvanceRound can only follow the opponent turn");
		}
		Update(new DartsMatchStatePatch
		{
			Round = MatchStateInternal.Round + 1
		});
		return DartsResult.Ok();
	}

	public void ClearPlayerScoreBlockedRegions()
	{
		if (MatchStateInternal.PlayerScoreBlockedRegions.Count != 0)
		{
			PlayerBlockedRegionBuffer.Clear();
			Update(new DartsMatchStatePatch
			{
				PlayerScoreBlockedRegions = PlayerBlockedRegionBuffer
			});
		}
	}

	public DartsResult CreatePendingThrow(DartsPendingThrowResult pending)
	{
		string actionId = (string.IsNullOrEmpty(pending.ActionId) ? pending.ThrowId : pending.ActionId);
		SinglePendingInput[0] = pending;
		return CreatePendingAction(actionId, SinglePendingInput);
	}

	public bool IsActionCommitted(string actionId)
	{
		return HasCommittedAction(actionId);
	}

	public DartsResult CreatePendingAction(string actionId, IReadOnlyList<DartsPendingThrowResult> pendingThrows)
	{
		return CreatePendingActionCore(actionId, pendingThrows, pendingThrows.Count);
	}

	internal DartsResult CreatePendingAction(string actionId, DartsPendingThrowResult[] pendingThrows, int pendingThrowCount)
	{
		return CreatePendingActionCore(actionId, pendingThrows, pendingThrowCount);
	}

	private DartsResult CreatePendingActionCore(string actionId, IReadOnlyList<DartsPendingThrowResult> pendingThrows, int pendingThrowCount)
	{
		if (MatchStateInternal.ActiveActionId == actionId)
		{
			if (!IsSamePendingAction(pendingThrows, pendingThrowCount))
			{
				return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts ActionId payload changed: " + actionId);
			}
			return DartsResult.Ok();
		}
		if (HasCommittedAction(actionId))
		{
			return DartsResult.Ok();
		}
		if (PendingThrow != null || PendingThrows.Count > 0)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Only one darts pending action is allowed");
		}
		if (MatchStateInternal.CheckoutWinner.HasValue)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts match winner is already locked");
		}
		if (string.IsNullOrEmpty(actionId))
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts ActionId is required");
		}
		if (pendingThrowCount <= 0 || pendingThrowCount > 3)
		{
			return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts pending action projectile count is invalid");
		}
		int count = MatchStateInternal.TurnRecords.Count;
		for (int i = 0; i < pendingThrowCount; i++)
		{
			DartsPendingThrowResult dartsPendingThrowResult = pendingThrows[i];
			string text = (string.IsNullOrEmpty(dartsPendingThrowResult.ActionId) ? actionId : dartsPendingThrowResult.ActionId);
			int num = ((dartsPendingThrowResult.ProjectileIndex == -1) ? i : dartsPendingThrowResult.ProjectileIndex);
			if (text != actionId || num != i)
			{
				return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts pending action identity or projectile order mismatch");
			}
			if (dartsPendingThrowResult.MatchGeneration != MatchStateInternal.MatchGeneration)
			{
				return DartsResult.Fail(EDartsResultCode.StaleGuard, "Darts pending generation mismatch");
			}
			if (dartsPendingThrowResult.Owner != MatchStateInternal.ActingSide)
			{
				return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts pending owner mismatch");
			}
			if (dartsPendingThrowResult.Round != MatchStateInternal.Round || dartsPendingThrowResult.ThrowIndex != count + i)
			{
				return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts pending throw index mismatch");
			}
			if (HasCommittedThrow(dartsPendingThrowResult.ThrowId))
			{
				return DartsResult.Fail(EDartsResultCode.InvalidState, "Darts ThrowId was already committed: " + dartsPendingThrowResult.ThrowId);
			}
			for (int j = 0; j < i; j++)
			{
				if (pendingThrows[j].ThrowId == dartsPendingThrowResult.ThrowId)
				{
					return DartsResult.Fail(EDartsResultCode.InvalidState, "Duplicate Darts ThrowId: " + dartsPendingThrowResult.ThrowId);
				}
			}
		}
		PendingThrowBuffer.Clear();
		for (int k = 0; k < pendingThrowCount; k++)
		{
			PendingThrowBuffer.Add(pendingThrows[k]);
		}
		Update(new DartsMatchStatePatch
		{
			PendingThrow = PendingThrowBuffer[0],
			PendingThrows = PendingThrowBuffer,
			ActiveActionId = actionId,
			Aim = null,
			Qte = null
		});
		return DartsResult.Ok();
	}

	public DartsValueResult<DartsCommitResult> CommitPendingThrow(string throwId, int generation, string? matchId)
	{
		if (CommittedRecordByThrowId.TryGetValue(throwId, out DartsThrowRecord value))
		{
			return DartsResult.OkValue(new DartsCommitResult
			{
				Status = EDartsCommitStatus.AlreadyCommitted,
				Record = value
			});
		}
		DartsPendingThrowResult dartsPendingThrowResult = null;
		int index = -1;
		for (int i = 0; i < PendingThrows.Count; i++)
		{
			DartsPendingThrowResult dartsPendingThrowResult2 = PendingThrows[i];
			if (dartsPendingThrowResult2.ThrowId == throwId)
			{
				dartsPendingThrowResult = dartsPendingThrowResult2;
				index = i;
				break;
			}
		}
		if (dartsPendingThrowResult == null)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts pending throw not found: " + throwId);
		}
		if (generation != MatchStateInternal.MatchGeneration || matchId != MatchStateInternal.MatchId)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.StaleGuard, "Darts commit guard mismatch");
		}
		if (dartsPendingThrowResult.ThrowIndex != MatchStateInternal.TurnRecords.Count)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, $"Darts pending commit is out of order: {dartsPendingThrowResult.ProjectileIndex}");
		}
		int num = ((dartsPendingThrowResult.Owner == EDartsSide.Player) ? MatchStateInternal.PlayerRemain : MatchStateInternal.OpponentRemain);
		if (dartsPendingThrowResult.PlannedRemainBefore != -1 && dartsPendingThrowResult.PlannedRemainBefore != num)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts planned remain-before mismatch");
		}
		bool hasValue = MatchStateInternal.CheckoutWinner.HasValue;
		if (hasValue && dartsPendingThrowResult.Disposition != EDartsProjectileDisposition.IgnoredAfterCheckout)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts score write was rejected after Checkout");
		}
		if (!hasValue && dartsPendingThrowResult.Disposition == EDartsProjectileDisposition.IgnoredAfterCheckout)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts ignored projectile requires a locked Checkout winner");
		}
		int num2 = ((!hasValue) ? dartsPendingThrowResult.AppliedScore : 0);
		int num3 = num - num2;
		if (num3 < 0)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts committed remain must not be negative");
		}
		if (dartsPendingThrowResult.PlannedRemainAfter != -1 && dartsPendingThrowResult.PlannedRemainAfter != num3)
		{
			return DartsResult.FailValue<DartsCommitResult>(EDartsResultCode.InvalidState, "Darts planned remain-after mismatch");
		}
		DartsThrowRecord dartsThrowRecord = new DartsThrowRecord
		{
			ThrowId = dartsPendingThrowResult.ThrowId,
			ActionId = dartsPendingThrowResult.ActionId,
			ProjectileIndex = dartsPendingThrowResult.ProjectileIndex,
			MatchGeneration = dartsPendingThrowResult.MatchGeneration,
			Owner = dartsPendingThrowResult.Owner,
			Round = dartsPendingThrowResult.Round,
			ThrowIndex = dartsPendingThrowResult.ThrowIndex,
			BoardLocal = dartsPendingThrowResult.BoardLocal,
			Region = dartsPendingThrowResult.Region,
			RadialBand = dartsPendingThrowResult.RadialBand,
			SectorBaseScore = dartsPendingThrowResult.SectorBaseScore,
			RawScore = dartsPendingThrowResult.RawScore,
			AppliedScore = num2,
			Result = dartsPendingThrowResult.Result,
			Disposition = dartsPendingThrowResult.Disposition,
			HitMode = dartsPendingThrowResult.HitMode,
			PlannedRemainBefore = dartsPendingThrowResult.PlannedRemainBefore,
			PlannedRemainAfter = dartsPendingThrowResult.PlannedRemainAfter,
			LocksRegionNextPlayerTurn = dartsPendingThrowResult.LocksRegionNextPlayerTurn,
			ScoreBlockedByRegion = dartsPendingThrowResult.ScoreBlockedByRegion,
			Grade = dartsPendingThrowResult.Grade,
			CommittedRemain = num3,
			CommittedAtMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
		};
		PendingThrowBuffer.RemoveAt(index);
		TurnRecordBuffer.Add(dartsThrowRecord);
		AllRecordBuffer.Add(dartsThrowRecord);
		CommittedThrowIdBuffer.Add(throwId);
		CommittedThrowIdSet.Add(throwId);
		CommittedRecordByThrowId.Add(throwId, dartsThrowRecord);
		EDartsSide? checkoutWinner = MatchStateInternal.CheckoutWinner;
		if (!hasValue && dartsPendingThrowResult.Result == EDartsThrowResult.Checkout)
		{
			checkoutWinner = dartsPendingThrowResult.Owner;
		}
		bool flag = PendingThrowBuffer.Count == 0;
		if (flag && MatchStateInternal.ActiveActionId != null)
		{
			CommittedActionIdBuffer.Add(MatchStateInternal.ActiveActionId);
			CommittedActionIdSet.Add(MatchStateInternal.ActiveActionId);
		}
		if (dartsPendingThrowResult.Owner == EDartsSide.Opponent && dartsPendingThrowResult.LocksRegionNextPlayerTurn && dartsPendingThrowResult.Result != EDartsThrowResult.Bust && dartsPendingThrowResult.Region != EDartsRegion.Miss)
		{
			DartsBlockedRegion dartsBlockedRegion = new DartsBlockedRegion(dartsPendingThrowResult.Region, dartsPendingThrowResult.RadialBand, dartsPendingThrowResult.SectorBaseScore, dartsPendingThrowResult.BoardLocal);
			bool flag2 = false;
			for (int j = 0; j < PlayerBlockedRegionBuffer.Count; j++)
			{
				if (PlayerBlockedRegionBuffer[j].Equals(dartsBlockedRegion))
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				PlayerBlockedRegionBuffer.Add(dartsBlockedRegion);
			}
		}
		Update(new DartsMatchStatePatch
		{
			PlayerRemain = ((dartsPendingThrowResult.Owner == EDartsSide.Player) ? new int?(num3) : ((int?)null)),
			OpponentRemain = ((dartsPendingThrowResult.Owner == EDartsSide.Opponent) ? new int?(num3) : ((int?)null)),
			PendingThrow = ((PendingThrowBuffer.Count > 0) ? PendingThrowBuffer[0] : null),
			PendingThrows = PendingThrowBuffer,
			ActiveActionId = (flag ? null : MatchStateInternal.ActiveActionId),
			TurnRecords = TurnRecordBuffer,
			AllRecords = AllRecordBuffer,
			PlayerScoreBlockedRegions = PlayerBlockedRegionBuffer,
			CommittedThrowIds = CommittedThrowIdBuffer,
			CommittedActionIds = CommittedActionIdBuffer,
			CheckoutWinner = checkoutWinner
		});
		return DartsResult.OkValue(new DartsCommitResult
		{
			Status = EDartsCommitStatus.Committed,
			Record = dartsThrowRecord
		});
	}

	public void CancelPendingThrow(string throwId, int generation)
	{
		if (generation == MatchStateInternal.MatchGeneration && !HasCommittedThrow(throwId) && PendingThrow?.ThrowId == throwId && PendingThrows.Count == 1)
		{
			PendingThrowBuffer.Clear();
			Update(new DartsMatchStatePatch
			{
				PendingThrow = null,
				PendingThrows = PendingThrowBuffer,
				ActiveActionId = null
			});
		}
	}

	public void LockLocalFinishResult(DartsFinishPayload payload)
	{
		if (MatchStateInternal.FinishState == EDartsFinishState.None)
		{
			Update(new DartsMatchStatePatch
			{
				FinishState = EDartsFinishState.LocalResultLocked,
				FinishPayload = payload
			});
		}
	}

	public void ClearMatch()
	{
		ClearMutableCollections();
		RuntimeConfigInternal = null;
		MatchStateInternal = DartsMatchStateFactory.CreateIdle();
	}

	private bool HasCommittedThrow(string throwId)
	{
		return CommittedThrowIdSet.Contains(throwId);
	}

	public void CancelPendingAction(string actionId, int generation)
	{
		if (generation == MatchStateInternal.MatchGeneration && !(MatchStateInternal.ActiveActionId != actionId))
		{
			PendingThrowBuffer.Clear();
			Update(new DartsMatchStatePatch
			{
				PendingThrow = null,
				PendingThrows = PendingThrowBuffer,
				ActiveActionId = null
			});
		}
	}

	private bool HasCommittedAction(string actionId)
	{
		return CommittedActionIdSet.Contains(actionId);
	}

	private void ClearMutableCollections()
	{
		PendingThrowBuffer.Clear();
		TurnRecordBuffer.Clear();
		AllRecordBuffer.Clear();
		PlayerBlockedRegionBuffer.Clear();
		CommittedThrowIdBuffer.Clear();
		CommittedActionIdBuffer.Clear();
		CommittedThrowIdSet.Clear();
		CommittedActionIdSet.Clear();
		CommittedRecordByThrowId.Clear();
	}

	private bool IsSamePendingAction(IReadOnlyList<DartsPendingThrowResult> pendingThrows, int pendingThrowCount)
	{
		if (pendingThrowCount != PendingThrows.Count)
		{
			return false;
		}
		for (int i = 0; i < pendingThrowCount; i++)
		{
			if (pendingThrows[i].ThrowId != PendingThrows[i].ThrowId)
			{
				return false;
			}
		}
		return true;
	}

	private void Update(DartsMatchStatePatch patch)
	{
		MatchStateInternal = new DartsMatchState
		{
			LaunchStage = (patch.LaunchStage ?? MatchStateInternal.LaunchStage),
			Stage = (patch.Stage ?? MatchStateInternal.Stage),
			MatchId = MatchStateInternal.MatchId,
			MatchGeneration = MatchStateInternal.MatchGeneration,
			MatchStartAttemptId = MatchStateInternal.MatchStartAttemptId,
			MachineEntityId = MatchStateInternal.MachineEntityId,
			Mode = MatchStateInternal.Mode,
			Round = (patch.Round ?? MatchStateInternal.Round),
			RoundLimit = MatchStateInternal.RoundLimit,
			ActingSide = (patch.ActingSide ?? MatchStateInternal.ActingSide),
			PlayerRemain = (patch.PlayerRemain ?? MatchStateInternal.PlayerRemain),
			OpponentRemain = (patch.OpponentRemain ?? MatchStateInternal.OpponentRemain),
			PendingThrow = (patch.HasPendingThrow ? patch.PendingThrow : MatchStateInternal.PendingThrow),
			PendingThrows = (patch.HasPendingThrows ? (patch.PendingThrows ?? Array.Empty<DartsPendingThrowResult>()) : MatchStateInternal.PendingThrows),
			ActiveActionId = (patch.HasActiveActionId ? patch.ActiveActionId : MatchStateInternal.ActiveActionId),
			CommittedThrowIds = (patch.CommittedThrowIds ?? MatchStateInternal.CommittedThrowIds),
			CommittedActionIds = (patch.CommittedActionIds ?? MatchStateInternal.CommittedActionIds),
			TurnRecords = (patch.TurnRecords ?? MatchStateInternal.TurnRecords),
			AllRecords = (patch.AllRecords ?? MatchStateInternal.AllRecords),
			PlayerScoreBlockedRegions = (patch.PlayerScoreBlockedRegions ?? MatchStateInternal.PlayerScoreBlockedRegions),
			Aim = (patch.HasAim ? patch.Aim : MatchStateInternal.Aim),
			Qte = (patch.HasQte ? patch.Qte : MatchStateInternal.Qte),
			SelectedDartId = MatchStateInternal.SelectedDartId,
			SelectedOpponentId = MatchStateInternal.SelectedOpponentId,
			SelectedCompetitorId = MatchStateInternal.SelectedCompetitorId,
			UseOpponentHologram = MatchStateInternal.UseOpponentHologram,
			FinishState = (patch.FinishState ?? MatchStateInternal.FinishState),
			CheckoutWinner = (patch.CheckoutWinner ?? MatchStateInternal.CheckoutWinner),
			FinishPayload = (patch.HasFinishPayload ? patch.FinishPayload : MatchStateInternal.FinishPayload)
		};
	}

	public static DartsModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DartsModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DartsModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
