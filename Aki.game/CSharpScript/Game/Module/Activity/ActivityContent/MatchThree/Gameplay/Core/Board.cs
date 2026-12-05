using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

public class Board
{
	private readonly Cell[] Cells;

	private readonly Stack<Piece> PiecePool = new Stack<Piece>();

	private List<Piece> RecycleCurrent = new List<Piece>();

	private List<Piece> RecyclePrevious = new List<Piece>();

	private readonly Dictionary<EPieceType, PiecePrototype> ProtoByType = new Dictionary<EPieceType, PiecePrototype>();

	public Board()
	{
		Cells = new Cell[56];
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Cells[CellIndex(i, j)] = new Cell();
			}
		}
	}

	private static int CellIndex(int row, int col)
	{
		return row * 8 + col;
	}

	public bool InBounds(int row, int col)
	{
		if (row >= 0 && row < 7)
		{
			if (col >= 0)
			{
				return col < 8;
			}
			return false;
		}
		return false;
	}

	public Piece? GetPiece(int row, int col)
	{
		return Cells[CellIndex(row, col)].Piece;
	}

	public void SetPiece(int row, int col, Piece? piece)
	{
		Cells[CellIndex(row, col)].Piece = piece;
	}

	public void SwapPiece(GridPosition a, GridPosition b)
	{
		Cell cell = Cells[CellIndex(a.Row, a.Col)];
		Cell obj = Cells[CellIndex(b.Row, b.Col)];
		Piece piece = Cells[CellIndex(b.Row, b.Col)].Piece;
		Piece piece2 = Cells[CellIndex(a.Row, a.Col)].Piece;
		cell.Piece = piece;
		obj.Piece = piece2;
	}

	public bool HasPieceWithComponentType(EPieceComponentType componentType)
	{
		return FindFirstPieceWithComponentTypes(new EPieceComponentType[1] { componentType }).HasValue;
	}

	public GridPosition? FindFirstPieceWithComponentTypes(EPieceComponentType[] componentTypes)
	{
		if (componentTypes == null || componentTypes.Length == 0)
		{
			return null;
		}
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = Cells[CellIndex(i, j)].Piece;
				if (piece == null)
				{
					continue;
				}
				foreach (IPieceComponent component in piece.Components)
				{
					if (Array.IndexOf(componentTypes, PieceComponentFactory.GetComponentType(component)) >= 0)
					{
						return new GridPosition(i, j);
					}
				}
			}
		}
		return null;
	}

	public Piece RentPiece()
	{
		Piece piece = ((PiecePool.Count > 0) ? PiecePool.Pop() : new Piece());
		piece.Reset();
		return piece;
	}

	public Piece RentPiece(EPieceType type, int[]? extraComponentIds = null)
	{
		Piece piece = RentPiece();
		AssignProto(piece, type, extraComponentIds);
		return piece;
	}

	public Piece? ReplacePiece(int row, int col, EPieceType type, int[]? extraComponentIds = null)
	{
		if (Cells[CellIndex(row, col)].Piece == null)
		{
			return null;
		}
		Piece piece = RentPiece(type, extraComponentIds);
		SwapInPiece(row, col, piece);
		return piece;
	}

	public Piece? RecolorPiece(int row, int col, EPieceType targetType)
	{
		Piece piece = Cells[CellIndex(row, col)].Piece;
		if (piece == null)
		{
			return null;
		}
		if (!MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type) || !MatchThreeGameplayDefine.NormalPieceTypes.Contains(targetType))
		{
			return null;
		}
		if (piece.Type == targetType)
		{
			return piece;
		}
		Piece piece2 = CloneForEdit(row, col);
		if (piece2 == null)
		{
			return null;
		}
		piece2.Type = targetType;
		SwapInPiece(row, col, piece2);
		return piece2;
	}

	public Piece? AppendComponents(int row, int col, int[] extraComponentIds)
	{
		Piece piece = CloneForEdit(row, col);
		if (piece == null)
		{
			return null;
		}
		for (int i = 0; i < extraComponentIds.Length; i++)
		{
			IPieceComponent pieceComponent = PieceComponentFactory.Create(extraComponentIds[i]);
			if (pieceComponent != null)
			{
				piece.Append(pieceComponent);
			}
		}
		SwapInPiece(row, col, piece);
		return piece;
	}

	private Piece? CloneForEdit(int row, int col)
	{
		Piece piece = Cells[CellIndex(row, col)].Piece;
		if (piece == null)
		{
			return null;
		}
		Piece piece2 = RentPiece();
		piece2.CopyFrom(piece);
		return piece2;
	}

	private void SwapInPiece(int row, int col, Piece piece)
	{
		Piece piece2 = Cells[CellIndex(row, col)].Piece;
		Cells[CellIndex(row, col)].Piece = piece;
		if (piece2 != null)
		{
			ReturnPiece(piece2);
		}
	}

	private void AssignProto(Piece piece, EPieceType type, int[]? extraComponentIds)
	{
		PiecePrototype proto = GetProto(type);
		piece.Type = type;
		if (extraComponentIds == null || extraComponentIds.Length == 0)
		{
			piece.Assign(proto.Components, proto.Caps);
			return;
		}
		List<IPieceComponent> list = new List<IPieceComponent>(proto.Components.Count + extraComponentIds.Length);
		foreach (IPieceComponent component in proto.Components)
		{
			list.Add(component);
		}
		EPieceCaps ePieceCaps = proto.Caps;
		for (int i = 0; i < extraComponentIds.Length; i++)
		{
			IPieceComponent pieceComponent = PieceComponentFactory.Create(extraComponentIds[i]);
			if (pieceComponent != null)
			{
				list.Add(pieceComponent);
				ePieceCaps |= pieceComponent.Caps;
			}
		}
		piece.Assign(list, ePieceCaps);
	}

	public void ReturnPiece(Piece piece)
	{
		RecycleCurrent.Add(piece);
	}

	public void RotateRecycleBuffer()
	{
		for (int i = 0; i < RecyclePrevious.Count; i++)
		{
			PiecePool.Push(RecyclePrevious[i]);
		}
		RecyclePrevious.Clear();
		List<Piece> recyclePrevious = RecyclePrevious;
		List<Piece> recycleCurrent = RecycleCurrent;
		RecycleCurrent = recyclePrevious;
		RecyclePrevious = recycleCurrent;
	}

	public void ClearPiece(int row, int col)
	{
		Piece piece = Cells[CellIndex(row, col)].Piece;
		if (piece != null)
		{
			Cells[CellIndex(row, col)].Piece = null;
			ReturnPiece(piece);
		}
	}

	public (int Energy, int Score) GetPieceGain(EPieceType type)
	{
		PiecePrototype proto = GetProto(type);
		return (Energy: proto.Energy, Score: proto.Score);
	}

	private PiecePrototype GetProto(EPieceType type)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (ProtoByType.TryGetValue(type, out var value))
		{
			return value;
		}
		Nullable pieceConfig = MatchThreeConfig.Instance.GetPieceConfig((int)type);
		List<IPieceComponent> list = new List<IPieceComponent>();
		EPieceCaps ePieceCaps = EPieceCaps.None;
		MatchThreePiece val;
		if (pieceConfig.HasValue)
		{
			val = pieceConfig.Value;
			int[] bornComponentsArray = val.GetBornComponentsArray();
			if (bornComponentsArray != null)
			{
				int[] array = bornComponentsArray;
				for (int i = 0; i < array.Length; i++)
				{
					IPieceComponent pieceComponent = PieceComponentFactory.Create(array[i]);
					if (pieceComponent != null)
					{
						list.Add(pieceComponent);
						ePieceCaps |= pieceComponent.Caps;
					}
				}
			}
		}
		EPieceCaps caps = ePieceCaps;
		int energy;
		if (!pieceConfig.HasValue)
		{
			energy = 0;
		}
		else
		{
			val = pieceConfig.GetValueOrDefault();
			energy = val.Energy;
		}
		int score;
		if (!pieceConfig.HasValue)
		{
			score = 0;
		}
		else
		{
			val = pieceConfig.GetValueOrDefault();
			score = val.Score;
		}
		value = new PiecePrototype(list, caps, energy, score);
		ProtoByType[type] = value;
		return value;
	}

	public bool Apply(int boardId)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MatchThreeBoard> boardConfigList = MatchThreeConfig.Instance.GetBoardConfigList(boardId);
		if (boardConfigList == null || boardConfigList.Count != 7)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BoardId", boardId);
			buffer[1] = ("行数", boardConfigList?.Count ?? 0);
			buffer[2] = ("棋盘", 7);
			instance.Error((ELogModule)346, (ELogAuthor)88, "初始棋盘配置缺失或行数不符", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		for (int i = 0; i < 7; i++)
		{
			MatchThreeBoard row = boardConfigList[i];
			for (int j = 0; j < 8; j++)
			{
				ClearPiece(i, j);
				int[] columnArray = GetColumnArray(row, j);
				if (columnArray != null && columnArray.Length != 0 && columnArray[0] != 0)
				{
					SetPiece(i, j, RentPiece((EPieceType)columnArray[0], (columnArray.Length > 1) ? columnArray[1..] : null));
				}
			}
		}
		return true;
	}

	private static int[]? GetColumnArray(MatchThreeBoard row, int col)
	{
		return col switch
		{
			0 => row.GetColumn1Array(), 
			1 => row.GetColumn2Array(), 
			2 => row.GetColumn3Array(), 
			3 => row.GetColumn4Array(), 
			4 => row.GetColumn5Array(), 
			5 => row.GetColumn6Array(), 
			6 => row.GetColumn7Array(), 
			7 => row.GetColumn8Array(), 
			_ => null, 
		};
	}
}
