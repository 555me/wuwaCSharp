using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class SequenceDetector
{
	private const int MinMatch = 3;

	private readonly List<(int Row, int Col, int Len)> HRuns = new List<(int, int, int)>();

	private readonly List<(int Row, int Col, int Len)> VRuns = new List<(int, int, int)>();

	private readonly HashSet<int> UsedH = new HashSet<int>();

	private readonly HashSet<int> UsedV = new HashSet<int>();

	public void DetectInto(Board board, int rowStart, int rowEnd, HashSet<int> cols, List<ItemSequence> result)
	{
		HRuns.Clear();
		VRuns.Clear();
		UsedV.Clear();
		ScanHorizontal(board, rowStart, rowEnd);
		ScanVertical(board, cols);
		MergeAndClassify(board, result);
	}

	public void DetectAll(Board board, List<ItemSequence> result)
	{
		HRuns.Clear();
		VRuns.Clear();
		UsedV.Clear();
		ScanHorizontal(board, 0, 6);
		for (int i = 0; i < 8; i++)
		{
			ScanVerticalColumn(board, i);
		}
		MergeAndClassify(board, result);
	}

	private void ScanHorizontal(Board board, int rowStart, int rowEnd)
	{
		rowStart = ((rowStart >= 0) ? rowStart : 0);
		rowEnd = ((rowEnd >= 7) ? 6 : rowEnd);
		for (int i = rowStart; i <= rowEnd; i++)
		{
			int num = 0;
			while (num < 8)
			{
				if (!TryMatchType(board, i, num, out var type))
				{
					num++;
					continue;
				}
				int j;
				for (j = num + 1; j < 8 && SameMatch(board, i, j, type); j++)
				{
				}
				int num2 = j - num;
				if (num2 >= 3)
				{
					HRuns.Add((i, num, num2));
				}
				num = j;
			}
		}
	}

	private void ScanVertical(Board board, HashSet<int> cols)
	{
		foreach (int col in cols)
		{
			if (col >= 0 && col < 8)
			{
				ScanVerticalColumn(board, col);
			}
		}
	}

	private void ScanVerticalColumn(Board board, int c)
	{
		int num = 0;
		while (num < 7)
		{
			if (!TryMatchType(board, num, c, out var type))
			{
				num++;
				continue;
			}
			int i;
			for (i = num + 1; i < 7 && SameMatch(board, i, c, type); i++)
			{
			}
			int num2 = i - num;
			if (num2 >= 3)
			{
				VRuns.Add((num, c, num2));
			}
			num = i;
		}
	}

	private bool TryMatchType(Board board, int r, int c, out EPieceType type)
	{
		Piece piece = board.GetPiece(r, c);
		if (piece == null || !piece.IsMatchable)
		{
			type = (EPieceType)0;
			return false;
		}
		type = piece.Type;
		return true;
	}

	private bool SameMatch(Board board, int r, int c, EPieceType type)
	{
		Piece piece = board.GetPiece(r, c);
		if (piece != null && piece.IsMatchable)
		{
			return piece.Type == type;
		}
		return false;
	}

	private void MergeAndClassify(Board board, List<ItemSequence> result)
	{
		UsedH.Clear();
		UsedV.Clear();
		EMatchShape[] matchShapePriority = MatchThreeGameplayDefine.MatchShapePriority;
		foreach (EMatchShape eMatchShape in matchShapePriority)
		{
			switch (eMatchShape)
			{
			case EMatchShape.L:
			case EMatchShape.T:
				ExtractCrosses(board, result, eMatchShape);
				break;
			case EMatchShape.Line3:
			case EMatchShape.Line4:
			case EMatchShape.Line5:
				ExtractLines(board, result, eMatchShape);
				break;
			}
		}
	}

	private void ExtractLines(Board board, List<ItemSequence> result, EMatchShape shape)
	{
		for (int i = 0; i < HRuns.Count; i++)
		{
			if (!UsedH.Contains(i))
			{
				(int, int, int) tuple = HRuns[i];
				if (ClassifyLineShape(tuple.Item3) == shape)
				{
					UsedH.Add(i);
					result.Add(BuildLineSequence(board, tuple.Item1, tuple.Item2, tuple.Item3, isHorizontal: true));
				}
			}
		}
		for (int j = 0; j < VRuns.Count; j++)
		{
			if (!UsedV.Contains(j))
			{
				(int, int, int) tuple2 = VRuns[j];
				if (ClassifyLineShape(tuple2.Item3) == shape)
				{
					UsedV.Add(j);
					result.Add(BuildLineSequence(board, tuple2.Item1, tuple2.Item2, tuple2.Item3, isHorizontal: false));
				}
			}
		}
	}

	private void ExtractCrosses(Board board, List<ItemSequence> result, EMatchShape shape)
	{
		for (int i = 0; i < HRuns.Count; i++)
		{
			if (UsedH.Contains(i))
			{
				continue;
			}
			(int, int, int) h = HRuns[i];
			for (int j = 0; j < VRuns.Count; j++)
			{
				if (!UsedV.Contains(j))
				{
					(int, int, int) v = VRuns[j];
					bool num = v.Item2 >= h.Item2 && v.Item2 < h.Item2 + h.Item3;
					bool flag = h.Item1 >= v.Item1 && h.Item1 < v.Item1 + v.Item3;
					if (num && flag && ClassifyLT(h, v) == shape)
					{
						UsedH.Add(i);
						UsedV.Add(j);
						result.Add(BuildLTSequence(board, h, v));
						break;
					}
				}
			}
		}
	}

	private ItemSequence BuildLineSequence(Board board, int row, int col, int len, bool isHorizontal)
	{
		ItemSequence result = new ItemSequence
		{
			Type = board.GetPiece(row, col).Type
		};
		if (isHorizontal)
		{
			result.HStartRow = row;
			result.HStartCol = col;
			result.HLen = len;
			result.CenterRow = row;
			result.CenterCol = col + (len - 1) / 2;
		}
		else
		{
			result.VStartRow = row;
			result.VStartCol = col;
			result.VLen = len;
			result.CenterRow = row + (len - 1) / 2;
			result.CenterCol = col;
		}
		result.Shape = ClassifyLineShape(len);
		return result;
	}

	private ItemSequence BuildLTSequence(Board board, (int Row, int Col, int Len) h, (int Row, int Col, int Len) v)
	{
		return new ItemSequence
		{
			Type = board.GetPiece(h.Row, h.Col).Type,
			HStartRow = h.Row,
			HStartCol = h.Col,
			HLen = h.Len,
			VStartRow = v.Row,
			VStartCol = v.Col,
			VLen = v.Len,
			CenterRow = h.Row,
			CenterCol = v.Col,
			Shape = ClassifyLT(h, v)
		};
	}

	private EMatchShape ClassifyLT((int Row, int Col, int Len) h, (int Row, int Col, int Len) v)
	{
		bool num = v.Col == h.Col || v.Col == h.Col + h.Len - 1;
		bool flag = h.Row == v.Row || h.Row == v.Row + v.Len - 1;
		if (!(num & flag))
		{
			return EMatchShape.T;
		}
		return EMatchShape.L;
	}

	private EMatchShape ClassifyLineShape(int len)
	{
		if (len >= 5)
		{
			return EMatchShape.Line5;
		}
		if (len == 4)
		{
			return EMatchShape.Line4;
		}
		return EMatchShape.Line3;
	}

	public bool HasAnyValidMove(Board board)
	{
		return ScanValidMoves(board, null);
	}

	public void CollectValidMoves(Board board, List<ValidMove> buffer)
	{
		buffer.Clear();
		ScanValidMoves(board, buffer);
	}

	private bool ScanValidMoves(Board board, List<ValidMove>? buffer)
	{
		bool result = false;
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = board.GetPiece(i, j);
				if (piece == null || !piece.Has(EPieceCaps.Swappable))
				{
					continue;
				}
				if (j + 1 < 8 && TrySwapMakesMatch(board, piece, i, j, i, j + 1))
				{
					if (buffer == null)
					{
						return true;
					}
					buffer.Add(new ValidMove(new GridPosition(i, j), new GridPosition(i, j + 1)));
					result = true;
				}
				if (i + 1 < 7 && TrySwapMakesMatch(board, piece, i, j, i + 1, j))
				{
					if (buffer == null)
					{
						return true;
					}
					buffer.Add(new ValidMove(new GridPosition(i, j), new GridPosition(i + 1, j)));
					result = true;
				}
			}
		}
		return result;
	}

	private bool TrySwapMakesMatch(Board board, Piece pa, int r1, int c1, int r2, int c2)
	{
		Piece piece = board.GetPiece(r2, c2);
		if (piece == null || !piece.Has(EPieceCaps.Swappable))
		{
			return false;
		}
		if (pa.Has(EPieceCaps.SwapEffect) || piece.Has(EPieceCaps.SwapEffect))
		{
			Piece obj = (pa.Has(EPieceCaps.SwapEffect) ? pa : piece);
			Piece other = (pa.Has(EPieceCaps.SwapEffect) ? piece : pa);
			foreach (IPieceComponent component in obj.Components)
			{
				if (component is ISwapEffectBehavior swapEffectBehavior && swapEffectBehavior.CanSwapWith(other))
				{
					return true;
				}
			}
		}
		if (pa.IsMatchable && piece.IsMatchable && pa.Type == piece.Type)
		{
			return false;
		}
		GridPosition a = new GridPosition(r1, c1);
		GridPosition b = new GridPosition(r2, c2);
		board.SwapPiece(a, b);
		bool result = HasMatchAt(board, r1, c1) || HasMatchAt(board, r2, c2);
		board.SwapPiece(a, b);
		return result;
	}

	public bool HasMatchAt(Board board, int r, int c, EPieceType type)
	{
		if (!WouldFormLineAt(board, r, c, type, horizontal: true))
		{
			return WouldFormLineAt(board, r, c, type, horizontal: false);
		}
		return true;
	}

	private bool HasMatchAt(Board board, int r, int c)
	{
		if (TryMatchType(board, r, c, out var type))
		{
			return HasMatchAt(board, r, c, type);
		}
		return false;
	}

	public bool WouldFormLineAt(Board board, int row, int col, EPieceType type, bool horizontal)
	{
		int num = 1;
		if (horizontal)
		{
			int num2 = col - 1;
			while (num2 >= 0 && SameMatch(board, row, num2, type))
			{
				num++;
				num2--;
			}
			for (int i = col + 1; i < 8 && SameMatch(board, row, i, type); i++)
			{
				num++;
			}
		}
		else
		{
			int num3 = row - 1;
			while (num3 >= 0 && SameMatch(board, num3, col, type))
			{
				num++;
				num3--;
			}
			for (int j = row + 1; j < 7 && SameMatch(board, j, col, type); j++)
			{
				num++;
			}
		}
		return num >= 3;
	}
}
