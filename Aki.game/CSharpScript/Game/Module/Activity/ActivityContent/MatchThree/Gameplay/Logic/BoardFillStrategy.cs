using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class BoardFillStrategy
{
	private readonly struct FillRule(int count, float eliminateProb, float randomProb, EPieceType[] pool)
	{
		public readonly int Count = count;

		public readonly float EliminateProb = eliminateProb;

		public readonly float RandomProb = randomProb;

		public readonly EPieceType[] Pool = pool;
	}

	private const int Rows = 7;

	private const int Cols = 8;

	private const byte OccEmpty = 0;

	private const byte OccBlock = 1;

	private const byte OccFixed = 2;

	private const byte OccMove = 3;

	private const int MaxWay = 6;

	private const int ScanSealed = -1;

	private const int ScanOpenTop = -2;

	private readonly SequenceDetector Detector;

	private readonly GameRandom Rng;

	private readonly bool[] IsFillSlot = new bool[56];

	private readonly bool[] Decided = new bool[56];

	private readonly EPieceType[] SlotColor = new EPieceType[56];

	private readonly byte[] Occ = new byte[56];

	private readonly Piece?[] Occupant = new Piece[56];

	private readonly int[] WayCount = new int[56];

	private readonly int[] WayRow = new int[336];

	private readonly int[] WayCol = new int[336];

	private readonly int[] SpawnCount = new int[8];

	private readonly EPieceType[] DefaultPool = new EPieceType[5]
	{
		EPieceType.Red,
		EPieceType.Yellow,
		EPieceType.Blue,
		EPieceType.Green,
		EPieceType.Purple
	};

	private readonly int[]? RuleIds;

	private bool ConfigLoaded;

	private FillRule[] Rules = Array.Empty<FillRule>();

	private EPieceType[] ActivePool;

	private int NoCascadeStreak;

	public BoardFillStrategy(SequenceDetector detector, int[]? fillRuleIds, GameRandom rng)
	{
		Detector = detector;
		RuleIds = fillRuleIds;
		Rng = rng;
		ActivePool = DefaultPool;
	}

	private void EnsureConfigLoaded()
	{
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigLoaded)
		{
			return;
		}
		ConfigLoaded = true;
		if (RuleIds == null || RuleIds.Length == 0)
		{
			return;
		}
		List<FillRule> list = new List<FillRule>(RuleIds.Length);
		int[] ruleIds = RuleIds;
		foreach (int num in ruleIds)
		{
			Nullable fillRulesConfig = MatchThreeConfig.Instance.GetFillRulesConfig(num);
			if (!fillRulesConfig.HasValue)
			{
				Log.Instance.Error((ELogModule)349, (ELogAuthor)88, "填充规则配置缺失: MatchThreeFillRules", new ReadOnlySpan<(string, object)>(("Id", (object)num)));
				continue;
			}
			MatchThreeFillRules value = fillRulesConfig.Value;
			if (value.Count <= 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Id", num);
				ref(string, object) reference = ref buffer[1];
				value = fillRulesConfig.Value;
				reference = ("Count", value.Count);
				instance.Error((ELogModule)349, (ELogAuthor)88, "填充规则 Count 非法（须 >0），跳过该档", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			EPieceType[] array = DefaultPool;
			value = fillRulesConfig.Value;
			int[] poolArray = value.GetPoolArray();
			if (poolArray != null && poolArray.Length > 0)
			{
				array = new EPieceType[poolArray.Length];
				for (int j = 0; j < poolArray.Length; j++)
				{
					array[j] = (EPieceType)poolArray[j];
				}
			}
			value = fillRulesConfig.Value;
			int count = value.Count;
			value = fillRulesConfig.Value;
			float eliminateProbability = value.EliminateProbability;
			value = fillRulesConfig.Value;
			list.Add(new FillRule(count, eliminateProbability, value.RandomProbability, array));
		}
		list.Sort((FillRule x, FillRule y) => x.Count.CompareTo(y.Count));
		Rules = list.ToArray();
	}

	private int SelectRuleIndex()
	{
		for (int num = Rules.Length - 1; num >= 0; num--)
		{
			if (NoCascadeStreak >= Rules[num].Count)
			{
				return num;
			}
		}
		return -1;
	}

	public void NotifyTurnResolved(bool hadCascade)
	{
		if (hadCascade)
		{
			NoCascadeStreak = 0;
		}
		else
		{
			NoCascadeStreak++;
		}
		EnsureConfigLoaded();
		SelectRuleIndex();
	}

	public void Reset()
	{
		NoCascadeStreak = 0;
		ActivePool = DefaultPool;
	}

	private bool RollEliminate(in FillRule rule)
	{
		float num = rule.EliminateProb + rule.RandomProb;
		if (num <= 0f)
		{
			return false;
		}
		return Rng.NextDouble() * (double)num < (double)rule.EliminateProb;
	}

	public int RefillDirtyColumns(Board board, HashSet<int> dirtyCols, List<PieceMoveEvent> moves, List<int> landedCols)
	{
		EnsureConfigLoaded();
		Array.Clear(Decided, 0, Decided.Length);
		Array.Clear(SpawnCount, 0, SpawnCount.Length);
		LoadShadow(board);
		SettleShadow();
		MarkFillSlots();
		WriteBackExisting(board);
		int num = SelectRuleIndex();
		ActivePool = ((num >= 0) ? Rules[num].Pool : DefaultPool);
		if (num >= 0 && RollEliminate(in Rules[num]))
		{
			TryPitySeed(board);
		}
		return CommitShadow(board, dirtyCols, moves, landedCols);
	}

	private void LoadShadow(Board board)
	{
		Array.Clear(Occ, 0, Occ.Length);
		Array.Clear(Occupant, 0, Occupant.Length);
		Array.Clear(WayCount, 0, WayCount.Length);
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = board.GetPiece(i, j);
				if (piece != null)
				{
					int num = i * 8 + j;
					Occ[num] = (byte)(piece.Has(EPieceCaps.Block) ? 1 : (piece.Has(EPieceCaps.Fallable) ? 3 : 2));
					Occupant[num] = piece;
					PushWay(num, i, j);
				}
			}
		}
	}

	private void SettleShadow()
	{
		bool flag;
		do
		{
			flag = false;
			for (int num = 6; num >= 0; num--)
			{
				for (int i = 0; i < 8; i++)
				{
					if (Occ[num * 8 + i] == 0 && PullInto(num, i))
					{
						flag = true;
					}
				}
			}
		}
		while (flag);
	}

	private bool PullInto(int r, int c)
	{
		int num = ScanUp(r, c, out var blockRow);
		if (num >= 0)
		{
			MoveInShadow(num, c, r, c);
			return true;
		}
		if (num == -2)
		{
			SpawnInto(r, c);
			return true;
		}
		return TryDiagonalInto(blockRow + 1, r, c);
	}

	private int ScanUp(int r, int c, out int blockRow)
	{
		blockRow = -1;
		for (int num = r - 1; num >= 0; num--)
		{
			switch (Occ[num * 8 + c])
			{
			case 3:
				return num;
			case 1:
				blockRow = num;
				return -1;
			}
		}
		return -2;
	}

	private bool TryDiagonalInto(int startRow, int endRow, int c)
	{
		if (startRow <= 0 || endRow >= 7 || startRow > endRow)
		{
			return false;
		}
		for (int i = startRow; i <= endRow; i++)
		{
			if (Occ[i * 8 + c] != 0)
			{
				return false;
			}
			if (TryDiagonalFrom(i, c, c - 1) || TryDiagonalFrom(i, c, c + 1))
			{
				return true;
			}
		}
		return false;
	}

	private bool TryDiagonalFrom(int r, int c, int srcCol)
	{
		if (srcCol < 0 || srcCol >= 8)
		{
			return false;
		}
		int num = (r - 1) * 8 + srcCol;
		if (Occ[num] != 3)
		{
			return false;
		}
		if (Occ[r * 8 + srcCol] == 0)
		{
			return false;
		}
		MoveInShadow(r - 1, srcCol, r, c);
		return true;
	}

	private void MoveInShadow(int fromRow, int fromCol, int toRow, int toCol)
	{
		int num = fromRow * 8 + fromCol;
		int num2 = toRow * 8 + toCol;
		Occ[num2] = Occ[num];
		Occupant[num2] = Occupant[num];
		Occ[num] = 0;
		Occupant[num] = null;
		CopyWay(num, num2);
		PushWay(num2, toRow, toCol);
	}

	private void SpawnInto(int r, int c)
	{
		int num = r * 8 + c;
		Occ[num] = 3;
		Occupant[num] = null;
		WayCount[num] = 0;
		PushWay(num, -1 - SpawnCount[c], c);
		SpawnCount[c]++;
		PushWay(num, r, c);
	}

	private void MarkFillSlots()
	{
		for (int i = 0; i < IsFillSlot.Length; i++)
		{
			IsFillSlot[i] = Occ[i] != 0 && Occupant[i] == null;
		}
	}

	private void PushWay(int idx, int row, int col)
	{
		int num = idx * 6;
		int num2 = WayCount[idx];
		if (num2 >= 2 && WayCol[num + num2 - 1] == col && WayCol[num + num2 - 2] == col)
		{
			num2--;
		}
		else if (num2 >= 6)
		{
			num2 = 5;
		}
		WayRow[num + num2] = row;
		WayCol[num + num2] = col;
		WayCount[idx] = num2 + 1;
	}

	private void CopyWay(int from, int to)
	{
		int num = WayCount[from];
		Array.Copy(WayRow, from * 6, WayRow, to * 6, num);
		Array.Copy(WayCol, from * 6, WayCol, to * 6, num);
		WayCount[to] = num;
		WayCount[from] = 0;
	}

	private void WriteBackExisting(Board board)
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				board.SetPiece(i, j, Occupant[i * 8 + j]);
			}
		}
	}

	private int CommitShadow(Board board, HashSet<int> dirtyCols, List<PieceMoveEvent> moves, List<int> landedCols)
	{
		int num = 0;
		int num2 = 6;
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				int num3 = i * 8 + j;
				if (Occ[num3] == 0)
				{
					continue;
				}
				Piece piece = Occupant[num3];
				if (piece == null)
				{
					EPieceType type = (Decided[num3] ? SlotColor[num3] : NextSpawnType());
					piece = board.RentPiece(type);
					board.SetPiece(i, j, piece);
				}
				if (WayCount[num3] > 1)
				{
					EmitWay(num3, piece, moves);
					dirtyCols.Add(j);
					if (i > num)
					{
						num = i;
					}
					if (i == num2 && !landedCols.Contains(j))
					{
						landedCols.Add(j);
					}
				}
			}
		}
		return num;
	}

	private void EmitWay(int idx, Piece piece, List<PieceMoveEvent> moves)
	{
		int num = idx * 6;
		for (int i = 1; i < WayCount[idx]; i++)
		{
			moves.Add(new PieceMoveEvent(WayCol[num + i - 1], WayCol[num + i], WayRow[num + i - 1], WayRow[num + i], piece));
		}
	}

	private void TryPitySeed(Board board)
	{
		bool flag = Rng.Next(2) == 0;
		bool outerReverse = Rng.Next(2) == 0;
		bool innerReverse = Rng.Next(2) == 0;
		if (!SeedScan(board, flag, outerReverse, innerReverse))
		{
			SeedScan(board, !flag, outerReverse, innerReverse);
		}
	}

	private bool SeedScan(Board board, bool horizontalMatch, bool outerReverse, bool innerReverse)
	{
		if (horizontalMatch)
		{
			for (int i = 0; i < 7; i++)
			{
				int r = (outerReverse ? (6 - i) : i);
				for (int j = 0; j < 8; j++)
				{
					int c = (innerReverse ? (7 - j) : j);
					if (TrySeedCell(board, r, c, horizontal: true))
					{
						return true;
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < 8; k++)
			{
				int c2 = (outerReverse ? (7 - k) : k);
				for (int l = 0; l < 7; l++)
				{
					int r2 = (innerReverse ? (6 - l) : l);
					if (TrySeedCell(board, r2, c2, horizontal: false))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool TrySeedCell(Board board, int r, int c, bool horizontal)
	{
		int num = r * 8 + c;
		if (!IsFillSlot[num] || Decided[num])
		{
			return false;
		}
		EPieceType[] activePool = ActivePool;
		foreach (EPieceType ePieceType in activePool)
		{
			if (Detector.WouldFormLineAt(board, r, c, ePieceType, horizontal))
			{
				SlotColor[num] = ePieceType;
				Decided[num] = true;
				return true;
			}
		}
		return false;
	}

	private EPieceType NextSpawnType()
	{
		return ActivePool[Rng.Next(ActivePool.Length)];
	}
}
