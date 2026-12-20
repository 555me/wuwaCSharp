using System;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsShadowMatchState
{
	public EDartsSide ActingSide { get; }

	public int Round { get; }

	public int RoundLimit { get; }

	public int PlayerRemain { get; private set; }

	public int OpponentRemain { get; private set; }

	public int RemainingProjectiles { get; private set; }

	public EDartsSide? Winner { get; private set; }

	public DartsBoardLocal? PlayerLastBoardLocal { get; }

	public DartsProjectilePlan? LastProjectile { get; private set; }

	public bool IsFinalRound => Round == RoundLimit;

	public int ActingRemain
	{
		get
		{
			if (ActingSide != EDartsSide.Player)
			{
				return OpponentRemain;
			}
			return PlayerRemain;
		}
	}

	public int OtherRemain
	{
		get
		{
			if (ActingSide != EDartsSide.Player)
			{
				return PlayerRemain;
			}
			return OpponentRemain;
		}
	}

	public DartsShadowMatchState(EDartsSide actingSide, int round, int roundLimit, int playerRemain, int opponentRemain, int remainingProjectiles, DartsBoardLocal? playerLastBoardLocal = null)
	{
		if (round <= 0 || roundLimit <= 0 || round > roundLimit)
		{
			throw new ArgumentOutOfRangeException("round");
		}
		if (playerRemain < 0 || opponentRemain < 0)
		{
			throw new ArgumentOutOfRangeException("playerRemain");
		}
		if (remainingProjectiles <= 0)
		{
			throw new ArgumentOutOfRangeException("remainingProjectiles");
		}
		ActingSide = actingSide;
		Round = round;
		RoundLimit = roundLimit;
		PlayerRemain = playerRemain;
		OpponentRemain = opponentRemain;
		RemainingProjectiles = remainingProjectiles;
		PlayerLastBoardLocal = playerLastBoardLocal;
	}

	public DartsShadowStateDelta Apply(DartsProjectilePlan projectile)
	{
		if (RemainingProjectiles <= 0)
		{
			throw new InvalidOperationException("No remaining projectile slot in shadow state");
		}
		int actingRemain = ActingRemain;
		EDartsSide? winner = Winner;
		int num = actingRemain;
		int appliedScore = 0;
		EDartsProjectileDisposition disposition = projectile.Disposition;
		if (!Winner.HasValue && disposition != EDartsProjectileDisposition.IgnoredAfterCheckout)
		{
			num = projectile.RemainAfter;
			appliedScore = projectile.AppliedScore;
			if (actingRemain != projectile.RemainBefore)
			{
				throw new InvalidOperationException("Projectile plan does not match shadow remain");
			}
			if (disposition == EDartsProjectileDisposition.Bust && num != actingRemain)
			{
				throw new InvalidOperationException("Bust must keep the previous remain");
			}
			if (disposition == EDartsProjectileDisposition.Checkout)
			{
				if (num != 0)
				{
					throw new InvalidOperationException("Checkout must reduce remain to zero");
				}
				Winner = ActingSide;
			}
			SetActingRemain(num);
		}
		else if (disposition != EDartsProjectileDisposition.IgnoredAfterCheckout)
		{
			throw new InvalidOperationException("Only ignored presentation slots are valid after checkout");
		}
		int remainingProjectiles = RemainingProjectiles - 1;
		RemainingProjectiles = remainingProjectiles;
		LastProjectile = projectile;
		return new DartsShadowStateDelta(actingRemain, num, appliedScore, disposition, winner, Winner);
	}

	public DartsProjectedMatchState Snapshot()
	{
		return new DartsProjectedMatchState(PlayerRemain, OpponentRemain, Winner);
	}

	private void SetActingRemain(int remain)
	{
		if (ActingSide == EDartsSide.Player)
		{
			PlayerRemain = remain;
		}
		else
		{
			OpponentRemain = remain;
		}
	}
}
