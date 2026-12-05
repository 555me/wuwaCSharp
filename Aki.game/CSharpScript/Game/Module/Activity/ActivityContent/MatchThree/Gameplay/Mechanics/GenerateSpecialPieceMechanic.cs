using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public sealed class GenerateSpecialPieceMechanic(int envId, int triggerRound, int delayRounds, int count, EPieceType targetType, IReadOnlyList<CellZone> zones, string? tip) : LevelMechanic
{
	public int EnvId { get; } = envId;

	public int MountRound { get; } = triggerRound;

	public int FireRound { get; } = triggerRound + delayRounds;

	public EPieceType TargetType { get; } = targetType;

	public int GenerateCount { get; } = count;

	public int Period { get; } = Math.Max(1, delayRounds);

	public override MechanicTipEvent? CreateMountTip(int round)
	{
		if (round != MountRound || string.IsNullOrEmpty(tip))
		{
			return null;
		}
		return new MechanicTipEvent(tip, FireRound - round, GenerateCount);
	}

	public int RoundsUntilFire(int round)
	{
		if (round >= FireRound)
		{
			return Period - (round - FireRound) % Period;
		}
		return FireRound - round;
	}

	public override void OnRound(int round, IMechanicContext ctx)
	{
		MechanicTipEvent? mechanicTipEvent = CreateMountTip(round);
		if (mechanicTipEvent.HasValue)
		{
			MechanicTipEvent value = mechanicTipEvent.Value;
			ctx.ShowTip(value.TextId, value.RemainingRounds, value.GenerateCount);
		}
		if (round >= FireRound && (round - FireRound) % Period == 0)
		{
			IReadOnlyList<GridPosition> readOnlyList = ctx.PickGenerateCells(GenerateCount, zones);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ctx.TransformPiece(EnvId, readOnlyList[i], TargetType);
			}
		}
	}
}
