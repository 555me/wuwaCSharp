using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public sealed class RecycleSpecialPieceMechanic(int envId, int mountRound, EPieceType targetType, IReadOnlyList<CellZone> zones, string? tip) : LevelMechanic
{
	public int EnvId { get; } = envId;

	public int MountRound { get; } = mountRound;

	public EPieceType TargetType { get; } = targetType;

	public override MechanicTipEvent? CreateMountTip(int round)
	{
		if (round != MountRound || string.IsNullOrEmpty(tip))
		{
			return null;
		}
		return new MechanicTipEvent(tip, 0, 0);
	}

	public override void OnRound(int round, IMechanicContext ctx)
	{
		MechanicTipEvent? mechanicTipEvent = CreateMountTip(round);
		if (mechanicTipEvent.HasValue)
		{
			MechanicTipEvent value = mechanicTipEvent.Value;
			ctx.ShowTip(value.TextId, value.RemainingRounds, value.GenerateCount);
		}
		if (round <= MountRound)
		{
			return;
		}
		int recycleClearCount = ctx.GetRecycleClearCount(TargetType);
		if (recycleClearCount > 0)
		{
			IReadOnlyList<GridPosition> readOnlyList = ctx.PickGenerateCells(recycleClearCount, zones);
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				ctx.TransformPiece(EnvId, readOnlyList[i], TargetType);
			}
		}
	}
}
