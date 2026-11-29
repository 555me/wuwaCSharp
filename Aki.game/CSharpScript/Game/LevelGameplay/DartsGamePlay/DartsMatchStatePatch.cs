using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

internal class DartsMatchStatePatch
{
	private DartsPendingThrowResult? PendingThrowInternal;

	private IReadOnlyList<DartsPendingThrowResult>? PendingThrowsInternal;

	private string? ActiveActionIdInternal;

	private DartsAimState? AimInternal;

	private DartsQteState? QteInternal;

	private DartsFinishPayload? FinishPayloadInternal;

	public EDartsLaunchStage? LaunchStage { get; init; }

	public EDartsStage? Stage { get; init; }

	public int? Round { get; init; }

	public EDartsSide? ActingSide { get; init; }

	public int? PlayerRemain { get; init; }

	public int? OpponentRemain { get; init; }

	public DartsPendingThrowResult? PendingThrow
	{
		get
		{
			return PendingThrowInternal;
		}
		init
		{
			PendingThrowInternal = value;
			HasPendingThrow = true;
		}
	}

	public IReadOnlyList<DartsPendingThrowResult>? PendingThrows
	{
		get
		{
			return PendingThrowsInternal;
		}
		init
		{
			PendingThrowsInternal = value;
			HasPendingThrows = true;
		}
	}

	public string? ActiveActionId
	{
		get
		{
			return ActiveActionIdInternal;
		}
		init
		{
			ActiveActionIdInternal = value;
			HasActiveActionId = true;
		}
	}

	public List<DartsThrowRecord>? TurnRecords { get; init; }

	public List<DartsThrowRecord>? AllRecords { get; init; }

	public IReadOnlyList<DartsBlockedRegion>? PlayerScoreBlockedRegions { get; init; }

	public List<string>? CommittedThrowIds { get; init; }

	public IReadOnlyList<string>? CommittedActionIds { get; init; }

	public DartsAimState? Aim
	{
		get
		{
			return AimInternal;
		}
		init
		{
			AimInternal = value;
			HasAim = true;
		}
	}

	public DartsQteState? Qte
	{
		get
		{
			return QteInternal;
		}
		init
		{
			QteInternal = value;
			HasQte = true;
		}
	}

	public EDartsFinishState? FinishState { get; init; }

	public EDartsSide? CheckoutWinner { get; init; }

	public DartsFinishPayload? FinishPayload
	{
		get
		{
			return FinishPayloadInternal;
		}
		init
		{
			FinishPayloadInternal = value;
			HasFinishPayload = true;
		}
	}

	public bool HasPendingThrow { get; private init; }

	public bool HasPendingThrows { get; private init; }

	public bool HasActiveActionId { get; private init; }

	public bool HasAim { get; private init; }

	public bool HasQte { get; private init; }

	public bool HasFinishPayload { get; private init; }
}
