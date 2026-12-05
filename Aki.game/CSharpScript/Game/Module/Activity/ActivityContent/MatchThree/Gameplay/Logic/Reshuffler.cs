using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class Reshuffler(SequenceDetector detector, GameRandom rng)
{
	private const int MAX_ATTEMPTS = 20;

	private readonly SequenceDetector Detector = detector;

	private readonly GameRandom Rng = rng;

	private readonly ReshuffleJob ReshuffleJob = new ReshuffleJob();

	private readonly List<IJob> Jobs = new List<IJob>();

	public bool LastLayoutFailed;

	private readonly List<GridPosition> Slots = new List<GridPosition>();

	private readonly List<Piece> Pieces = new List<Piece>();

	private readonly List<Piece> Pool = new List<Piece>();

	public List<IJob> Reshuffle(Board board)
	{
		Slots.Clear();
		Pieces.Clear();
		LastLayoutFailed = true;
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = board.GetPiece(i, j);
				if (piece != null && MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type) && !piece.Has(EPieceCaps.Block))
				{
					Slots.Add(new GridPosition(i, j));
					Pieces.Add(piece);
				}
			}
		}
		int k;
		for (k = 0; k < 20; k++)
		{
			if (TryFillOnce(board) && Detector.HasAnyValidMove(board))
			{
				LastLayoutFailed = false;
				break;
			}
		}
		Jobs.Clear();
		if (!LastLayoutFailed)
		{
			Jobs.Add(ReshuffleJob);
			return Jobs;
		}
		for (int l = 0; l < Slots.Count; l++)
		{
			board.SetPiece(Slots[l].Row, Slots[l].Col, Pieces[l]);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("棋子数", Pieces.Count);
		buffer[1] = ("尝试次数", k);
		instance.Error((ELogModule)346, (ELogAuthor)88, "[Reshuffle] 重试耗尽未凑出可玩排布，放弃重排并还原盘面", (ReadOnlySpan<(string, object)>)buffer);
		return Jobs;
	}

	private bool TryFillOnce(Board board)
	{
		Pool.Clear();
		Pool.AddRange(Pieces);
		for (int i = 0; i < Slots.Count; i++)
		{
			board.SetPiece(Slots[i].Row, Slots[i].Col, null);
		}
		bool flag = true;
		for (int j = 0; j < Slots.Count; j++)
		{
			GridPosition gridPosition = Slots[j];
			int count = Pool.Count;
			int num = Rng.Next(count);
			int index = num;
			bool flag2 = false;
			for (int k = 0; k < count; k++)
			{
				int num2 = num + k;
				if (num2 >= count)
				{
					num2 -= count;
				}
				if (IsSafe(board, gridPosition.Row, gridPosition.Col, Pool[num2]))
				{
					index = num2;
					flag2 = true;
					break;
				}
			}
			flag &= flag2;
			board.SetPiece(gridPosition.Row, gridPosition.Col, Pool[index]);
			Pool[index] = Pool[count - 1];
			Pool.RemoveAt(count - 1);
		}
		return flag;
	}

	private bool IsSafe(Board board, int r, int c, Piece piece)
	{
		if (piece.IsMatchable)
		{
			return !Detector.HasMatchAt(board, r, c, piece.Type);
		}
		return true;
	}
}
