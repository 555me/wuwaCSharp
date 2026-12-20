using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core.Components;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public class CascadeResolver
{
	private readonly struct ChainDirectHitData(GridPosition pos, int delayMs, EPieceClearReason reason, GridPosition? trailOrigin, GridPosition? landAnchor, EDirectedTrailType directedTrail, GridPosition? detonationSource)
	{
		public readonly GridPosition Pos = pos;

		public readonly int DelayMs = delayMs;

		public readonly EPieceClearReason Reason = reason;

		public readonly GridPosition? TrailOrigin = trailOrigin;

		public readonly GridPosition? LandAnchor = landAnchor;

		public readonly EDirectedTrailType DirectedTrail = directedTrail;

		public readonly GridPosition? DetonationSource = detonationSource;
	}

	private readonly struct ClearRequest(GridPosition pos, int delayMs, EPieceClearReason reason, EPieceType? source = null, GridPosition? trailOrigin = null, GridPosition? landAnchor = null, EDirectedTrailType directedTrail = EDirectedTrailType.None, bool opensDirectedTrails = false, bool isChainFollowUp = false, GridPosition? detonationSource = null, bool isRejudgeOnly = false)
	{
		public readonly GridPosition Pos = pos;

		public readonly int DelayMs = delayMs;

		public readonly EPieceClearReason Reason = reason;

		public readonly EPieceType? Source = source;

		public readonly GridPosition? TrailOrigin = trailOrigin;

		public readonly GridPosition? LandAnchor = landAnchor;

		public readonly EDirectedTrailType DirectedTrail = directedTrail;

		public readonly bool OpensDirectedTrails = opensDirectedTrails;

		public readonly bool IsChainFollowUp = isChainFollowUp;

		public readonly GridPosition? DetonationSource = detonationSource;

		public readonly bool IsRejudgeOnly = isRejudgeOnly;
	}

	private sealed class CascadeResolverContext(CascadeResolver owner) : IDispatchContext
	{
		private readonly CascadeResolver Owner = owner;

		public Board Board => Owner.Board;

		public EliminateRule? CurrentClearRule => Owner.CurrentClearRule;

		public void RequestClear(GridPosition pos, int delayMs = 0, EPieceClearReason reason = EPieceClearReason.Matched, GridPosition? detonationSource = null)
		{
			if (Board.InBounds(pos.Row, pos.Col))
			{
				GridPosition? gridPosition = detonationSource;
				if (detonationSource.HasValue && detonationSource.Value.Row == pos.Row && detonationSource.Value.Col == pos.Col)
				{
					gridPosition = null;
				}
				CascadeResolver owner = Owner;
				GridPosition pos2 = pos;
				int delayMs2 = Owner.CurrentClearDelayMs + delayMs;
				EPieceType? currentDetonator = Owner.CurrentDetonator;
				GridPosition? currentLandAnchor = Owner.CurrentLandAnchor;
				bool currentRequestIsChainFollowUp = Owner.CurrentRequestIsChainFollowUp;
				GridPosition? detonationSource2 = gridPosition;
				owner.EnqueueClearRequest(new ClearRequest(pos2, delayMs2, reason, currentDetonator, null, currentLandAnchor, EDirectedTrailType.None, opensDirectedTrails: false, currentRequestIsChainFollowUp, detonationSource2));
			}
		}

		public void MarkCrossClearPresentation(GridPosition pos)
		{
			int num = pos.Row * 8 + pos.Col;
			int num2 = Owner.ClearEventIdx[num];
			if (num2 >= 0)
			{
				PieceClearEvent value = Owner.PieceClears[num2];
				value.PlayCrossClearAudio = true;
				Owner.PieceClears[num2] = value;
				return;
			}
			for (int num3 = Owner.PieceHits.Count - 1; num3 >= 0; num3--)
			{
				PieceHitEvent value2 = Owner.PieceHits[num3];
				if (value2.Pos.Row == pos.Row && value2.Pos.Col == pos.Col)
				{
					value2.PlayCrossClearAudio = true;
					Owner.PieceHits[num3] = value2;
					return;
				}
			}
			Log instance = Log.Instance;
			(string, object) reference = ("Pos", $"({pos.Row},{pos.Col})");
			instance.Error((ELogModule)349, (ELogAuthor)118, "[MarkCrossClearPresentation] 十字引爆找不到对应表现事件", new ReadOnlySpan<(string, object)>(in reference));
		}

		public void MarkDetonationPresentation(GridPosition pos)
		{
			int num = pos.Row * 8 + pos.Col;
			int num2 = Owner.ClearEventIdx[num];
			if (num2 >= 0)
			{
				PieceClearEvent value = Owner.PieceClears[num2];
				value.OpensDetonation = true;
				Owner.PieceClears[num2] = value;
				return;
			}
			for (int num3 = Owner.PieceHits.Count - 1; num3 >= 0; num3--)
			{
				PieceHitEvent value2 = Owner.PieceHits[num3];
				if (value2.Pos.Row == pos.Row && value2.Pos.Col == pos.Col)
				{
					value2.OpensDetonation = true;
					Owner.PieceHits[num3] = value2;
					return;
				}
			}
			Log instance = Log.Instance;
			(string, object) reference = ("Pos", $"({pos.Row},{pos.Col})");
			instance.Error((ELogModule)349, (ELogAuthor)118, "[MarkDetonationPresentation] 引爆找不到对应表现事件", new ReadOnlySpan<(string, object)>(in reference));
		}

		public void RequestUltimateStrike(GridPosition origin, GridPosition target, EPieceClearReason reason)
		{
			if (Board.InBounds(target.Row, target.Col))
			{
				CascadeResolver owner = Owner;
				GridPosition pos = target;
				EPieceType? currentDetonator = Owner.CurrentDetonator;
				GridPosition? trailOrigin = origin;
				bool currentRequestIsChainFollowUp = Owner.CurrentRequestIsChainFollowUp;
				owner.EnqueueClearRequest(new ClearRequest(pos, 0, reason, currentDetonator, trailOrigin, null, EDirectedTrailType.Ultimate, opensDirectedTrails: false, currentRequestIsChainFollowUp));
			}
		}

		public void RemovePiece(GridPosition pos)
		{
			if (Board.InBounds(pos.Row, pos.Col))
			{
				Owner.ClearCell(Owner.CurrentSolved, pos, suppressClearEffect: true, 0, EPieceClearReason.ClearSelf);
			}
		}

		public void AddScore(int amount)
		{
			Owner.LastSegmentScore += amount;
		}

		public void AddCharge(int amount)
		{
			Owner.LastSegmentCharge += amount;
		}

		public void AddTurns(int amount)
		{
			if (amount > 0)
			{
				SolvedData? currentSolved = Owner.CurrentSolved;
				currentSolved.MovesDelta -= amount;
				currentSolved.SegmentTurnGain += amount;
			}
		}

		public void EmitEnergyTrail(int energy)
		{
			Owner.EnergyTrailCharged += energy;
			Owner.LastSegmentTrailCharge += energy;
		}

		public int NextRandom(int maxExclusive)
		{
			return Owner.Rng.Next(maxExclusive);
		}
	}

	private sealed class MechanicContext(CascadeResolver owner) : IMechanicContext, ISkillContext
	{
		private readonly struct AllureWindowCandidate(int row, int col, int length, bool horizontal)
		{
			public readonly int Row = row;

			public readonly int Col = col;

			public readonly int Length = length;

			public readonly bool Horizontal = horizontal;
		}

		private readonly CascadeResolver Owner = owner;

		private readonly List<GridPosition> Candidates = new List<GridPosition>();

		private readonly List<GridPosition> PickResult = new List<GridPosition>();

		private readonly List<GridPosition> BombCandidates = new List<GridPosition>();

		private readonly List<GridPosition> CrossCandidates = new List<GridPosition>();

		private readonly List<GridPosition> ExistingBlocks = new List<GridPosition>();

		private bool PickedEffectCarrier;

		private int PickedBombCount;

		private int PickedCrossCount;

		private readonly List<AllureWindowCandidate> AllureWindowCandidates = new List<AllureWindowCandidate>();

		private readonly List<GridPosition> AllureRandomCells = new List<GridPosition>();

		private readonly List<EPieceType> AllureColors = new List<EPieceType>();

		private const int AllureCenterRowStart = 1;

		private const int AllureCenterRowEnd = 5;

		private const int AllureCenterColStart = 1;

		private const int AllureCenterColEnd = 6;

		private const int AllureFallbackCount = 3;

		private readonly int[] BombExtra = new int[1] { 3 };

		public IReadOnlyList<GridPosition> PickGenerateCells(int count, IReadOnlyList<CellZone> zones)
		{
			PickResult.Clear();
			if (count <= 0)
			{
				return PickResult;
			}
			PickGenerateCellsByBuff(count, zones, buffed: false);
			_ = PickResult.Count;
			PickGenerateCellsByBuff(count, zones, buffed: true);
			return PickResult;
		}

		private void PickGenerateCellsByBuff(int count, IReadOnlyList<CellZone> zones, bool buffed)
		{
			for (int i = 0; i < zones.Count; i++)
			{
				if (PickResult.Count >= count)
				{
					break;
				}
				CellZone cellZone = zones[i];
				Candidates.Clear();
				int num = Math.Min(cellZone.RowEnd, 6);
				int num2 = Math.Min(cellZone.ColEnd, 7);
				for (int j = Math.Max(cellZone.RowStart, 0); j <= num; j++)
				{
					for (int k = Math.Max(cellZone.ColStart, 0); k <= num2; k++)
					{
						if (!CoveredByEarlierZone(zones, i, j, k))
						{
							Piece piece = Owner.Board.GetPiece(j, k);
							if (piece != null && MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type) && HasBuff(piece) == buffed)
							{
								Candidates.Add(new GridPosition(j, k));
							}
						}
					}
				}
				TakeRandom(Candidates, count);
			}
		}

		private static bool CoveredByEarlierZone(IReadOnlyList<CellZone> zones, int zoneIndex, int row, int col)
		{
			for (int i = 0; i < zoneIndex; i++)
			{
				if (zones[i].Contains(row, col))
				{
					return true;
				}
			}
			return false;
		}

		private void TakeRandom(List<GridPosition> candidates, int count)
		{
			while (PickResult.Count < count && candidates.Count > 0)
			{
				int index = Owner.Rng.Next(candidates.Count);
				PickResult.Add(candidates[index]);
				candidates[index] = candidates[candidates.Count - 1];
				candidates.RemoveAt(candidates.Count - 1);
			}
		}

		public int GetRecycleClearCount(EPieceType type)
		{
			if (Owner.CurrentSolved == null)
			{
				return 0;
			}
			return type switch
			{
				EPieceType.Charger => Owner.CurrentSolved.RecycleChargerClearCount, 
				EPieceType.Hourglass => Owner.CurrentSolved.RecycleHourglassClearCount, 
				_ => 0, 
			};
		}

		public void TransformPiece(int envId, GridPosition pos, EPieceType type, int[]? extra = null)
		{
			Piece piece = Owner.Board.ReplacePiece(pos.Row, pos.Col, type, extra);
			if (piece != null)
			{
				Owner.MechanicTrails.Add(new MechanicTrailEvent(envId, pos, type));
				Owner.PieceTransforms.Add(new PieceTransformEvent(pos, type, piece));
			}
		}

		public void ShowTip(string? textId, int remainingRounds, int generateCount)
		{
			if (!string.IsNullOrEmpty(textId))
			{
				Owner.MechanicTips.Add(new MechanicTipEvent(textId, remainingRounds, generateCount));
			}
		}

		public int NextRandom(int maxExclusive)
		{
			return Owner.Rng.Next(maxExclusive);
		}

		public void ApplyAllureSmallRecolor(int skillId)
		{
			for (int num = 5; num >= 3; num--)
			{
				if (TryApplyAllureWindowByLength(skillId, num))
				{
					return;
				}
			}
			ApplyAllureRandomFallback(skillId);
		}

		private bool TryApplyAllureWindowByLength(int skillId, int length)
		{
			if (TryApplyAllureWindowInArea(skillId, length, centerArea: true))
			{
				return true;
			}
			return TryApplyAllureWindowInArea(skillId, length, centerArea: false);
		}

		private bool TryApplyAllureWindowInArea(int skillId, int length, bool centerArea)
		{
			int rowStart = (centerArea ? 1 : 0);
			int rowEnd = (centerArea ? 5 : 6);
			int colStart = (centerArea ? 1 : 0);
			int colEnd = (centerArea ? 6 : 7);
			bool flag = Owner.Rng.Next(2) == 0;
			if (TryApplyAllureWindowInDirection(skillId, length, rowStart, rowEnd, colStart, colEnd, flag, centerArea))
			{
				return true;
			}
			return TryApplyAllureWindowInDirection(skillId, length, rowStart, rowEnd, colStart, colEnd, !flag, centerArea);
		}

		private bool TryApplyAllureWindowInDirection(int skillId, int length, int rowStart, int rowEnd, int colStart, int colEnd, bool horizontal, bool centerArea)
		{
			AllureWindowCandidates.Clear();
			CollectAllureWindowCandidates(length, rowStart, rowEnd, colStart, colEnd, horizontal);
			if (AllureWindowCandidates.Count == 0)
			{
				return false;
			}
			AllureWindowCandidate candidate = AllureWindowCandidates[Owner.Rng.Next(AllureWindowCandidates.Count)];
			ApplyAllureWindow(candidate, ESkillRecolorPresentation.AllureSmall);
			return true;
		}

		private void CollectAllureWindowCandidates(int length, int rowStart, int rowEnd, int colStart, int colEnd, bool horizontal)
		{
			if (horizontal)
			{
				for (int i = rowStart; i <= rowEnd; i++)
				{
					for (int j = colStart; j + length - 1 <= colEnd; j++)
					{
						if (IsAllureWindowValid(i, j, length, horizontal: true))
						{
							AllureWindowCandidates.Add(new AllureWindowCandidate(i, j, length, horizontal: true));
						}
					}
				}
				return;
			}
			for (int k = rowStart; k + length - 1 <= rowEnd; k++)
			{
				for (int l = colStart; l <= colEnd; l++)
				{
					if (IsAllureWindowValid(k, l, length, horizontal: false))
					{
						AllureWindowCandidates.Add(new AllureWindowCandidate(k, l, length, horizontal: false));
					}
				}
			}
		}

		private bool IsAllureWindowValid(int row, int col, int length, bool horizontal)
		{
			for (int i = 0; i < length; i++)
			{
				int row2 = (horizontal ? row : (row + i));
				int col2 = (horizontal ? (col + i) : col);
				Piece piece = Owner.Board.GetPiece(row2, col2);
				if (piece == null || !MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type))
				{
					return false;
				}
			}
			return true;
		}

		private int ApplyAllureWindow(AllureWindowCandidate candidate, ESkillRecolorPresentation presentation)
		{
			PickResult.Clear();
			for (int i = 0; i < candidate.Length; i++)
			{
				int row = (candidate.Horizontal ? candidate.Row : (candidate.Row + i));
				int col = (candidate.Horizontal ? (candidate.Col + i) : candidate.Col);
				PickResult.Add(new GridPosition(row, col));
			}
			return ApplyAllurePositions(PickResult, presentation);
		}

		private void ApplyAllureRandomFallback(int skillId)
		{
			AllureRandomCells.Clear();
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					Piece piece = Owner.Board.GetPiece(i, j);
					if (piece != null && MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type))
					{
						AllureRandomCells.Add(new GridPosition(i, j));
					}
				}
			}
			PickResult.Clear();
			TakeRandom(AllureRandomCells, 3);
			if (PickResult.Count >= 3)
			{
				ApplyAllurePositions(PickResult, ESkillRecolorPresentation.AllureSmall);
			}
		}

		private int ApplyAllurePositions(IReadOnlyList<GridPosition> positions, ESkillRecolorPresentation presentation)
		{
			AllureColors.Clear();
			for (int i = 0; i < positions.Count; i++)
			{
				GridPosition gridPosition = positions[i];
				Piece piece = Owner.Board.GetPiece(gridPosition.Row, gridPosition.Col);
				if (piece != null)
				{
					AddAllureColor(piece.Type);
				}
			}
			if (AllureColors.Count == 0)
			{
				return 0;
			}
			EPieceType ePieceType = AllureColors[Owner.Rng.Next(AllureColors.Count)];
			int num = 0;
			for (int j = 0; j < positions.Count; j++)
			{
				GridPosition pos = positions[j];
				Piece piece2 = Owner.Board.GetPiece(pos.Row, pos.Col);
				if (piece2 != null && piece2.Type != ePieceType && AddRecolorEvent(pos, ePieceType, presentation))
				{
					num++;
				}
			}
			return num;
		}

		private void AddAllureColor(EPieceType type)
		{
			for (int i = 0; i < AllureColors.Count; i++)
			{
				if (AllureColors[i] == type)
				{
					return;
				}
			}
			AllureColors.Add(type);
		}

		public void ApplyAllureUltimateRecolor(int skillId, IReadOnlyList<int> sourceRanks, int targetRank)
		{
			EPieceType[] array = new EPieceType[5]
			{
				EPieceType.Red,
				EPieceType.Yellow,
				EPieceType.Blue,
				EPieceType.Green,
				EPieceType.Purple
			};
			int[] counts = new int[array.Length];
			ShuffleAllureColors(array);
			CountAllureColors(array, counts);
			SortAllureColorsByCount(array, counts);
			int num = CountNonZeroColors(counts);
			if (num <= 1 || !ValidateAllureUltimateRanks(skillId, sourceRanks, targetRank, array.Length))
			{
				return;
			}
			bool flag = targetRank > num;
			for (int i = 0; i < sourceRanks.Count; i++)
			{
				if (flag)
				{
					break;
				}
				flag = sourceRanks[i] > num;
			}
			IReadOnlyList<int> sourceRanks2 = sourceRanks;
			int num2 = targetRank;
			if (flag)
			{
				sourceRanks2 = new int[1] { 1 };
				num2 = 2;
			}
			EPieceType targetType = array[num2 - 1];
			RecolorAllureSourceColors(sourceRanks2, array, targetType);
		}

		private bool ValidateAllureUltimateRanks(int skillId, IReadOnlyList<int> sourceRanks, int targetRank, int colorCount)
		{
			if (sourceRanks.Count == 0)
			{
				Log.Instance.Error((ELogModule)349, (ELogAuthor)118, "[MechanicContext.ValidateAllureUltimateRanks] 心月狐大招来源颜色排名配置为空", new ReadOnlySpan<(string, object)>(("SkillId", (object)skillId)));
				return false;
			}
			if (targetRank <= 0 || targetRank > colorCount)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("SkillId", skillId);
				buffer[1] = ("TargetRank", targetRank);
				buffer[2] = ("ColorCount", colorCount);
				instance.Error((ELogModule)349, (ELogAuthor)118, "[MechanicContext.ValidateAllureUltimateRanks] 心月狐大招目标颜色排名配置无效", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			for (int i = 0; i < sourceRanks.Count; i++)
			{
				int num = sourceRanks[i];
				if (num <= 0 || num > colorCount || num == targetRank)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
					buffer2[0] = ("SkillId", skillId);
					buffer2[1] = ("SourceRank", num);
					buffer2[2] = ("TargetRank", targetRank);
					buffer2[3] = ("ColorCount", colorCount);
					instance2.Error((ELogModule)349, (ELogAuthor)118, "[MechanicContext.ValidateAllureUltimateRanks] 心月狐大招来源颜色排名配置无效", (ReadOnlySpan<(string, object)>)buffer2);
					return false;
				}
			}
			return true;
		}

		private void ShuffleAllureColors(EPieceType[] colors)
		{
			for (int i = 0; i < colors.Length - 1; i++)
			{
				int num = i + Owner.Rng.Next(colors.Length - i);
				EPieceType ePieceType = colors[i];
				colors[i] = colors[num];
				colors[num] = ePieceType;
			}
		}

		private void CountAllureColors(EPieceType[] colors, int[] counts)
		{
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					Piece piece = Owner.Board.GetPiece(i, j);
					if (piece != null)
					{
						int num = IndexOfAllureColor(colors, piece.Type);
						if (num >= 0)
						{
							counts[num]++;
						}
					}
				}
			}
		}

		private static int IndexOfAllureColor(EPieceType[] colors, EPieceType type)
		{
			for (int i = 0; i < colors.Length; i++)
			{
				if (colors[i] == type)
				{
					return i;
				}
			}
			return -1;
		}

		private static void SortAllureColorsByCount(EPieceType[] colors, int[] counts)
		{
			for (int i = 0; i < colors.Length - 1; i++)
			{
				int num = i;
				for (int j = i + 1; j < colors.Length; j++)
				{
					if (counts[j] > counts[num])
					{
						num = j;
					}
				}
				if (num != i)
				{
					int num2 = counts[i];
					counts[i] = counts[num];
					counts[num] = num2;
					EPieceType ePieceType = colors[i];
					colors[i] = colors[num];
					colors[num] = ePieceType;
				}
			}
		}

		private static int CountNonZeroColors(int[] counts)
		{
			int num = 0;
			for (int i = 0; i < counts.Length; i++)
			{
				if (counts[i] > 0)
				{
					num++;
				}
			}
			return num;
		}

		private int RecolorAllureSourceColors(IReadOnlyList<int> sourceRanks, EPieceType[] colors, EPieceType targetType)
		{
			int num = 0;
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					Piece piece = Owner.Board.GetPiece(i, j);
					if (piece != null && IsAllureSourceType(piece.Type, sourceRanks, colors) && AddRecolorEvent(new GridPosition(i, j), targetType, ESkillRecolorPresentation.AllureUltimate))
					{
						num++;
					}
				}
			}
			return num;
		}

		private bool IsAllureSourceType(EPieceType pieceType, IReadOnlyList<int> sourceRanks, EPieceType[] colors)
		{
			for (int i = 0; i < sourceRanks.Count; i++)
			{
				if (pieceType == colors[sourceRanks[i] - 1])
				{
					return true;
				}
			}
			return false;
		}

		private bool AddRecolorEvent(GridPosition pos, EPieceType targetType, ESkillRecolorPresentation presentation)
		{
			Piece piece = Owner.Board.GetPiece(pos.Row, pos.Col);
			if (piece == null || piece.Type == targetType)
			{
				return false;
			}
			EPieceType type = piece.Type;
			Piece piece2 = Owner.Board.RecolorPiece(pos.Row, pos.Col, targetType);
			if (piece2 == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("Pos", $"({pos.Row},{pos.Col})");
				buffer[1] = ("From", type);
				buffer[2] = ("Target", targetType);
				buffer[3] = ("Presentation", presentation);
				instance.Error((ELogModule)349, (ELogAuthor)118, "[MechanicContext.AddRecolorEvent] 心月狐改色失败", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			Owner.PieceRecolors.Add(new PieceRecolorEvent(pos, type, targetType, piece2, presentation));
			return true;
		}

		public void AttachChain(GridPosition pos, int[] chainExtra, bool withBomb, bool withTrail)
		{
			if (withBomb)
			{
				Owner.Board.AppendComponents(pos.Row, pos.Col, BombExtra);
			}
			Piece piece = Owner.Board.AppendComponents(pos.Row, pos.Col, chainExtra);
			if (piece != null)
			{
				if (withTrail)
				{
					Owner.SkillTrails.Add(new SkillTrailEvent(pos, ESkillTrailType.Chain, piece));
				}
				else
				{
					Owner.PieceAttaches.Add(new PieceAttachEvent(pos, piece));
				}
			}
		}

		public IReadOnlyList<GridPosition> PickChainCells(int count, out bool anyEffectCarrier)
		{
			PickResult.Clear();
			ExistingBlocks.Clear();
			PickedEffectCarrier = false;
			PickedBombCount = 0;
			PickedCrossCount = 0;
			BombCandidates.Clear();
			CrossCandidates.Clear();
			Candidates.Clear();
			for (int i = 0; i < 7; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					Piece piece = Owner.Board.GetPiece(i, j);
					if (piece != null)
					{
						if (piece.Has(EPieceCaps.Block))
						{
							ExistingBlocks.Add(new GridPosition(i, j));
						}
						if (MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type) && !piece.Has(EPieceCaps.Chain))
						{
							List<GridPosition> list;
							if (HasComponent<BombComponent>(piece))
							{
								list = BombCandidates;
							}
							else
							{
								list = (HasComponent<CrossClearComponent>(piece) ? CrossCandidates : Candidates);
							}
							list.Add(new GridPosition(i, j));
						}
					}
				}
			}
			Shuffle(BombCandidates);
			Shuffle(CrossCandidates);
			Shuffle(Candidates);
			int num = 3;
			if (TryTakeEffectTypePair(count, out var pairDistance))
			{
				num = pairDistance;
			}
			while (true)
			{
				TakeEffectSpread(count, num);
				if (PickResult.Count >= count || (BombCandidates.Count == 0 && CrossCandidates.Count == 0) || num <= 1)
				{
					break;
				}
				num--;
			}
			num = 3;
			while (true)
			{
				TakeNormalSpread(count, num);
				if (PickResult.Count >= count || num <= 1)
				{
					break;
				}
				num--;
			}
			anyEffectCarrier = PickedEffectCarrier;
			return PickResult;
		}

		private bool TryTakeEffectTypePair(int count, out int pairDistance)
		{
			pairDistance = 3;
			if (count < 2 || BombCandidates.Count == 0 || CrossCandidates.Count == 0)
			{
				return false;
			}
			for (int num = 3; num >= 1; num--)
			{
				for (int i = 0; i < BombCandidates.Count; i++)
				{
					GridPosition gridPosition = BombCandidates[i];
					if (!FarFromAll(ExistingBlocks, gridPosition, num))
					{
						continue;
					}
					for (int j = 0; j < CrossCandidates.Count; j++)
					{
						GridPosition gridPosition2 = CrossCandidates[j];
						if (FarFromAll(ExistingBlocks, gridPosition2, num) && Math.Abs(gridPosition.Row - gridPosition2.Row) + Math.Abs(gridPosition.Col - gridPosition2.Col) >= num)
						{
							BombCandidates.RemoveAt(i);
							CrossCandidates.RemoveAt(j);
							if (Owner.Rng.Next(2) == 0)
							{
								PickResult.Add(gridPosition);
								PickResult.Add(gridPosition2);
							}
							else
							{
								PickResult.Add(gridPosition2);
								PickResult.Add(gridPosition);
							}
							PickedEffectCarrier = true;
							PickedBombCount++;
							PickedCrossCount++;
							pairDistance = num;
							return true;
						}
					}
				}
			}
			return false;
		}

		private void TakeEffectSpread(int count, int distance)
		{
			bool flag = TakeOneEffectSpread(count, distance);
			while (flag)
			{
				flag = TakeOneEffectSpread(count, distance);
			}
		}

		private void TakeNormalSpread(int count, int distance)
		{
			bool flag = TakeOneSpread(Candidates, count, distance);
			while (flag)
			{
				flag = TakeOneSpread(Candidates, count, distance);
			}
		}

		private bool TakeOneEffectSpread(int count, int distance)
		{
			if (PickResult.Count >= count)
			{
				return false;
			}
			if (BombCandidates.Count != 0 && (CrossCandidates.Count == 0 || Owner.Rng.Next(2) == 0))
			{
				if (TakeOneEffectCandidate(BombCandidates, isBomb: true, count, distance))
				{
					return true;
				}
				return TakeOneEffectCandidate(CrossCandidates, isBomb: false, count, distance);
			}
			if (TakeOneEffectCandidate(CrossCandidates, isBomb: false, count, distance))
			{
				return true;
			}
			return TakeOneEffectCandidate(BombCandidates, isBomb: true, count, distance);
		}

		private bool TakeOneEffectCandidate(List<GridPosition> candidates, bool isBomb, int count, int distance)
		{
			if (!TakeOneSpread(candidates, count, distance))
			{
				return false;
			}
			PickedEffectCarrier = true;
			if (isBomb)
			{
				PickedBombCount++;
			}
			else
			{
				PickedCrossCount++;
			}
			return true;
		}

		private bool TakeOneSpread(List<GridPosition> candidates, int count, int distance)
		{
			if (PickResult.Count >= count)
			{
				return false;
			}
			for (int i = 0; i < candidates.Count; i++)
			{
				if (FarEnough(candidates[i], distance))
				{
					PickResult.Add(candidates[i]);
					candidates.RemoveAt(i);
					return true;
				}
			}
			return false;
		}

		private bool FarEnough(GridPosition pos, int distance)
		{
			if (FarFromAll(PickResult, pos, distance))
			{
				return FarFromAll(ExistingBlocks, pos, distance);
			}
			return false;
		}

		private static bool FarFromAll(List<GridPosition> cells, GridPosition pos, int distance)
		{
			for (int i = 0; i < cells.Count; i++)
			{
				if (Math.Abs(cells[i].Row - pos.Row) + Math.Abs(cells[i].Col - pos.Col) < distance)
				{
					return false;
				}
			}
			return true;
		}

		private void Shuffle(List<GridPosition> candidates)
		{
			for (int num = candidates.Count - 1; num > 0; num--)
			{
				int num2 = Owner.Rng.Next(num + 1);
				int index = num;
				int index2 = num2;
				GridPosition value = candidates[num2];
				GridPosition value2 = candidates[num];
				candidates[index] = value;
				candidates[index2] = value2;
			}
		}
	}

	private readonly Board Board;

	private readonly SequenceDetector Detector;

	private readonly BoardFillStrategy FillStrategy;

	private readonly EnergyPool Energy;

	private readonly GameRandom Rng;

	private readonly HashSet<int> DirtyCols = new HashSet<int>();

	private readonly List<PieceClearEvent> PieceClears = new List<PieceClearEvent>();

	private readonly List<PieceHitEvent> PieceHits = new List<PieceHitEvent>();

	private readonly List<PieceTransformEvent> PieceTransforms = new List<PieceTransformEvent>();

	private readonly List<PieceAttachEvent> PieceAttaches = new List<PieceAttachEvent>();

	private readonly List<PieceRecolorEvent> PieceRecolors = new List<PieceRecolorEvent>();

	private readonly List<PieceMoveEvent> PieceMoves = new List<PieceMoveEvent>();

	private readonly List<MechanicTipEvent> MechanicTips = new List<MechanicTipEvent>();

	private readonly List<SkillTipEvent> SkillTips = new List<SkillTipEvent>();

	private readonly List<ScorePopEvent> ScorePops = new List<ScorePopEvent>();

	private int EnergyTrailCharged;

	private readonly List<SkillTrailEvent> SkillTrails = new List<SkillTrailEvent>();

	private readonly List<MechanicTrailEvent> MechanicTrails = new List<MechanicTrailEvent>();

	private readonly List<RecycleTrailSettleEvent> RecycleTrailSettles = new List<RecycleTrailSettleEvent>();

	public readonly List<int> LandedCols = new List<int>();

	private readonly SegmentJobs[] SegmentBuffers = new SegmentJobs[2]
	{
		new SegmentJobs(),
		new SegmentJobs()
	};

	private int SegmentBufferIndex;

	private readonly Queue<ClearRequest> ClearQueue = new Queue<ClearRequest>(56);

	private readonly bool[] RequestedClearCells;

	private readonly bool[] RequestedRejudgeCells;

	private readonly bool[] RequestedDirectChainHitCells;

	private readonly int[] PendingHealthClearCounts;

	private readonly bool[] ClearedCells;

	private readonly bool[] ClaimedCenters;

	private readonly bool[] HitCells;

	private readonly bool[] DirectChainHitCells;

	private readonly List<ChainDirectHitData> DirectChainHits = new List<ChainDirectHitData>();

	private readonly bool[] DetonationDependencyVisited;

	private readonly int[] ClearEventIdx;

	private readonly EliminateRule?[] SeqCellRule;

	private EliminateRule? CurrentRule;

	private readonly CascadeResolverContext Context;

	private readonly MechanicContext MechanicCtx;

	private SolvedData? CurrentSolved;

	private readonly Action<int, int> EnqueueCell;

	private readonly int[] Dr = new int[4] { -1, 1, 0, 0 };

	private readonly int[] Dc = new int[4] { 0, 0, -1, 1 };

	private readonly Dictionary<EPieceType, IReadOnlyList<EliminateRule>> RulesByType = new Dictionary<EPieceType, IReadOnlyList<EliminateRule>>();

	private EPieceType? CurrentDetonator;

	private bool CurrentRequestIsChainFollowUp;

	private EliminateRule? CurrentClearRule;

	private int CurrentClearDelayMs;

	private GridPosition? CurrentLandAnchor;

	private BombComponent? SharedChainBomb;

	private CrossClearComponent? SharedChainCross;

	private bool ChainTicked;

	private GridPosition? PreferredChainSource;

	private GridPosition? AlternateChainSource;

	private bool SuppressChainDetonationTrails;

	private readonly List<ItemSequence> SpawnSlotSeqs = new List<ItemSequence>();

	private readonly MatchThreeStatsKeeper Stats;

	private int LastSegmentScore { get; set; }

	private int LastSegmentCharge { get; set; }

	private int LastSegmentTrailCharge { get; set; }

	public CascadeResolver(Board board, SequenceDetector detector, BoardFillStrategy fillStrategy, EnergyPool energy, GameRandom rng, MatchThreeStatsKeeper stats)
	{
		Board = board;
		Detector = detector;
		FillStrategy = fillStrategy;
		Energy = energy;
		Rng = rng;
		Stats = stats;
		RequestedClearCells = new bool[56];
		RequestedRejudgeCells = new bool[56];
		RequestedDirectChainHitCells = new bool[56];
		PendingHealthClearCounts = new int[56];
		ClearedCells = new bool[56];
		ClaimedCenters = new bool[56];
		HitCells = new bool[56];
		DirectChainHitCells = new bool[56];
		DetonationDependencyVisited = new bool[56];
		ClearEventIdx = new int[56];
		SeqCellRule = new EliminateRule[56];
		Context = new CascadeResolverContext(this);
		MechanicCtx = new MechanicContext(this);
		EnqueueCell = (int r, int c) =>
		{
			EnqueueClearRequest(new ClearRequest(new GridPosition(r, c), 0, EPieceClearReason.Matched));
			ref EliminateRule reference = ref SeqCellRule[r * 8 + c];
			if (reference == null)
			{
				reference = CurrentRule;
			}
		};
	}

	private void BeginSegment(SolvedData solved, GridPosition? preferredChainSource = null, GridPosition? alternateChainSource = null, bool suppressChainDetonationTrails = false)
	{
		ClearQueue.Clear();
		Array.Clear(RequestedClearCells, 0, RequestedClearCells.Length);
		Array.Clear(RequestedRejudgeCells, 0, RequestedRejudgeCells.Length);
		Array.Clear(RequestedDirectChainHitCells, 0, RequestedDirectChainHitCells.Length);
		Array.Clear(PendingHealthClearCounts, 0, PendingHealthClearCounts.Length);
		Array.Clear(ClearedCells, 0, ClearedCells.Length);
		Array.Clear(ClaimedCenters, 0, ClaimedCenters.Length);
		Array.Clear(HitCells, 0, HitCells.Length);
		Array.Clear(DirectChainHitCells, 0, DirectChainHitCells.Length);
		Array.Fill(ClearEventIdx, -1);
		Array.Clear(SeqCellRule, 0, SeqCellRule.Length);
		PieceClears.Clear();
		PieceHits.Clear();
		PieceTransforms.Clear();
		PieceAttaches.Clear();
		PieceRecolors.Clear();
		PieceMoves.Clear();
		MechanicTips.Clear();
		SkillTips.Clear();
		ScorePops.Clear();
		SkillTrails.Clear();
		MechanicTrails.Clear();
		RecycleTrailSettles.Clear();
		DirtyCols.Clear();
		LandedCols.Clear();
		SharedChainBomb = null;
		SharedChainCross = null;
		ChainTicked = false;
		DirectChainHits.Clear();
		PreferredChainSource = preferredChainSource;
		AlternateChainSource = alternateChainSource;
		SuppressChainDetonationTrails = suppressChainDetonationTrails;
		CurrentRequestIsChainFollowUp = false;
		solved.SpecialItemSlots.Clear();
		SpawnSlotSeqs.Clear();
		solved.BeginSegment();
		CurrentSolved = solved;
		LastSegmentScore = 0;
		LastSegmentCharge = 0;
		LastSegmentTrailCharge = 0;
	}

	public List<IJob>? ResolveOneSegment(SolvedData solved, GridPosition? preferredChainSource = null, GridPosition? alternateChainSource = null)
	{
		if (solved.Sequences.Count == 0)
		{
			return null;
		}
		BeginSegment(solved, preferredChainSource, alternateChainSource);
		EnqueueSequences(solved);
		List<IJob>? list = DrainAndPack(solved);
		if (list == null)
		{
			solved.Sequences.Clear();
		}
		return list;
	}

	private void EnqueueSequences(SolvedData solved)
	{
		foreach (ItemSequence sequence in solved.Sequences)
		{
			ItemSequence seq = sequence;
			EliminateRule eliminateRule = ResolveRule(in seq);
			if (eliminateRule == null)
			{
				continue;
			}
			if (eliminateRule.SpawnType != -1)
			{
				GridPosition pos = new GridPosition(seq.CenterRow, seq.CenterCol);
				int num = pos.Row * 8 + pos.Col;
				if (!ClaimedCenters[num])
				{
					ClaimedCenters[num] = true;
					solved.SpecialItemSlots.Add((eliminateRule.SpawnType == 0) ? new SpawnSlot(pos, seq.Type, eliminateRule.SpawnExtraComponents) : new SpawnSlot(pos, (EPieceType)eliminateRule.SpawnType, null));
					SpawnSlotSeqs.Add(seq);
				}
			}
			CurrentRule = eliminateRule;
			seq.ForEachCell(EnqueueCell);
		}
	}

	private void CountGeneratedSpecial(EPieceType type, int[]? extra)
	{
		if (type == EPieceType.Ultimate)
		{
			Stats.AddGeneratedUltimate();
		}
		if (extra == null)
		{
			return;
		}
		for (int i = 0; i < extra.Length; i++)
		{
			switch ((EPieceComponentId)extra[i])
			{
			case EPieceComponentId.Bomb:
				Stats.AddGeneratedBomb();
				break;
			case EPieceComponentId.CrossClear:
				Stats.AddGeneratedCross();
				break;
			}
		}
	}

	private EliminateRule? ResolveRule(in ItemSequence seq)
	{
		Piece piece = Board.GetPiece(seq.CenterRow, seq.CenterCol);
		if (piece == null)
		{
			return null;
		}
		IReadOnlyList<EliminateRule> matchRules = GetMatchRules(piece);
		if (matchRules == null || matchRules.Count == 0)
		{
			return null;
		}
		ItemSequence itemSequence = seq;
		int num = ((itemSequence.HLen <= 0 || itemSequence.VLen <= 0) ? ((seq.HLen > 0) ? 1 : 2) : 0);
		for (int i = 0; i < matchRules.Count; i++)
		{
			EliminateRule eliminateRule = matchRules[i];
			if (eliminateRule.Shape == seq.Shape && (eliminateRule.MatchDir == 0 || eliminateRule.MatchDir == num))
			{
				return eliminateRule;
			}
		}
		return null;
	}

	private IReadOnlyList<EliminateRule>? GetMatchRules(Piece piece)
	{
		if (!piece.Has(EPieceCaps.Matchable))
		{
			return null;
		}
		if (RulesByType.TryGetValue(piece.Type, out IReadOnlyList<EliminateRule> value))
		{
			return value;
		}
		List<EliminateRule> list = BuildRules(piece.Type);
		if (list == null)
		{
			return null;
		}
		RulesByType[piece.Type] = list;
		return list;
	}

	private static List<EliminateRule>? BuildRules(EPieceType type)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		Nullable pieceConfig = MatchThreeConfig.Instance.GetPieceConfig((int)type);
		object obj;
		if (!pieceConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			MatchThreePiece valueOrDefault = pieceConfig.GetValueOrDefault();
			obj = valueOrDefault.GetEliminatesArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return null;
		}
		List<EliminateRule> list = new List<EliminateRule>(array.Length);
		int[] array2 = array;
		foreach (int id in array2)
		{
			Nullable eliminateConfig = MatchThreeConfig.Instance.GetEliminateConfig(id);
			if (eliminateConfig.HasValue)
			{
				MatchThreeEliminate value = eliminateConfig.Value;
				int shape = value.Shape;
				value = eliminateConfig.Value;
				int matchDir = value.MatchDir;
				value = eliminateConfig.Value;
				int spawnType = value.SpawnType;
				value = eliminateConfig.Value;
				int[] spawnExtraComponentsArray = value.GetSpawnExtraComponentsArray();
				value = eliminateConfig.Value;
				int pieceEnergy = value.PieceEnergy;
				value = eliminateConfig.Value;
				list.Add(new EliminateRule((EMatchShape)shape, matchDir, spawnType, spawnExtraComponentsArray, pieceEnergy, value.PieceScore));
			}
		}
		return list;
	}

	public List<IJob>? ResolveTurnSettle(SolvedData solved)
	{
		return null;
	}

	public List<IJob>? ResolveMechanics(SolvedData solved, int round, IReadOnlyList<LevelMechanic> mechanics)
	{
		if (mechanics.Count == 0)
		{
			return null;
		}
		BeginSegment(solved);
		foreach (LevelMechanic mechanic in mechanics)
		{
			mechanic.OnRound(round, MechanicCtx);
		}
		if (PieceTransforms.Count == 0 && MechanicTips.Count == 0)
		{
			return null;
		}
		List<IJob> result = PackSegment();
		solved.Sequences.Clear();
		Detector.DetectAll(Board, solved.Sequences);
		return result;
	}

	public List<IJob> ResolveSkill(SolvedData solved, ISkill skill, bool isUltimate)
	{
		BeginSegment(solved);
		SkillTips.Add(new SkillTipEvent(skill.Icon, skill.Name, isUltimate, skill.CastEffect));
		skill.Release(MechanicCtx);
		List<IJob>? result = DrainAndPack(solved) ?? PackSegment();
		if (PieceTransforms.Count > 0 || PieceRecolors.Count > 0)
		{
			solved.Sequences.Clear();
			Detector.DetectAll(Board, solved.Sequences);
		}
		return result;
	}

	public List<IJob>? ResolveLandedBottom(SolvedData solved, IReadOnlyList<int> landedCols)
	{
		if (landedCols.Count == 0)
		{
			return null;
		}
		BeginSegment(solved);
		int row = 6;
		foreach (int landedCol in landedCols)
		{
			Piece piece = Board.GetPiece(row, landedCol);
			if (piece == null || !piece.Has(EPieceCaps.Land))
			{
				continue;
			}
			GridPosition pos = new GridPosition(row, landedCol);
			List<IPieceComponent> components = piece.Components;
			for (int i = 0; i < components.Count; i++)
			{
				if (components[i] is ILandBehavior landBehavior)
				{
					landBehavior.OnLandedBottom(Context, piece, pos);
				}
			}
		}
		return DrainAndPack(solved);
	}

	public (Piece Self, Piece Other)? FindSwapEffectPair(GridPosition a, GridPosition b)
	{
		Piece piece = Board.GetPiece(a.Row, a.Col);
		Piece piece2 = Board.GetPiece(b.Row, b.Col);
		if (piece == null || piece2 == null)
		{
			return null;
		}
		if (!piece.Has(EPieceCaps.SwapEffect) && !piece2.Has(EPieceCaps.SwapEffect))
		{
			return null;
		}
		Piece piece3 = (piece.Has(EPieceCaps.SwapEffect) ? piece : piece2);
		Piece piece4 = ((piece3 == piece) ? piece2 : piece);
		IReadOnlyList<IPieceComponent> components = piece3.Components;
		for (int i = 0; i < components.Count; i++)
		{
			if (components[i] is ISwapEffectBehavior swapEffectBehavior && swapEffectBehavior.CanSwapWith(piece4))
			{
				return (piece3, piece4);
			}
		}
		return null;
	}

	public List<IJob>? ResolveSwap(SolvedData solved, GridPosition a, GridPosition b, GridPosition preferredChainSource, GridPosition alternateChainSource)
	{
		Piece piece = Board.GetPiece(a.Row, a.Col);
		Piece piece2 = Board.GetPiece(b.Row, b.Col);
		if (piece == null || piece2 == null)
		{
			return null;
		}
		(Piece, Piece)? tuple = FindSwapEffectPair(a, b);
		if (!tuple.HasValue)
		{
			if (piece.Has(EPieceCaps.SwapEffect) || piece2.Has(EPieceCaps.SwapEffect))
			{
				if (piece.Has(EPieceCaps.SwapEffect))
				{
					_ = piece;
				}
				else
					_ = piece2;
			}
			return null;
		}
		Piece item = tuple.Value.Item1;
		Piece item2 = tuple.Value.Item2;
		GridPosition swapEffectPosition = ((item == piece) ? a : b);
		GridPosition otherPosition = ((item2 == piece) ? a : b);
		return ResolveSwapEffect(solved, item, swapEffectPosition, item2, otherPosition, preferredChainSource, alternateChainSource);
	}

	public List<IJob>? ResolveMatchedSwapEffect(SolvedData solved, Piece swapEffectPiece, GridPosition swapEffectPosition, Piece otherPiece, GridPosition otherPosition, GridPosition preferredChainSource, GridPosition alternateChainSource)
	{
		bool suppressChainDetonationTrails = swapEffectPiece.Type == EPieceType.Ultimate && otherPiece.Type == EPieceType.Ultimate;
		BeginSegment(solved, preferredChainSource, alternateChainSource, suppressChainDetonationTrails);
		EnqueueSequences(solved);
		DispatchSwapEffect(swapEffectPiece, swapEffectPosition, otherPiece, otherPosition);
		return DrainAndPack(solved);
	}

	private List<IJob>? ResolveSwapEffect(SolvedData solved, Piece swapEffectPiece, GridPosition swapEffectPosition, Piece otherPiece, GridPosition otherPosition, GridPosition preferredChainSource, GridPosition alternateChainSource)
	{
		bool suppressChainDetonationTrails = swapEffectPiece.Type == EPieceType.Ultimate && otherPiece.Type == EPieceType.Ultimate;
		BeginSegment(solved, preferredChainSource, alternateChainSource, suppressChainDetonationTrails);
		DispatchSwapEffect(swapEffectPiece, swapEffectPosition, otherPiece, otherPosition);
		return DrainAndPack(solved);
	}

	private void DispatchSwapEffect(Piece swapEffectPiece, GridPosition swapEffectPosition, Piece otherPiece, GridPosition otherPosition)
	{
		IReadOnlyList<IPieceComponent> components = swapEffectPiece.Components;
		for (int i = 0; i < components.Count; i++)
		{
			if (components[i] is ISwapEffectBehavior swapEffectBehavior && swapEffectBehavior.CanSwapWith(otherPiece))
			{
				swapEffectBehavior.OnSwapped(Context, swapEffectPiece, swapEffectPosition, otherPiece, otherPosition);
			}
		}
	}

	private List<IJob>? DrainAndPack(SolvedData solved)
	{
		int num = 0;
		int num2 = 224;
		while (true)
		{
			if (ClearQueue.Count > 0)
			{
				if (++num <= num2)
				{
					ClearRequest clearRequest = ClearQueue.Dequeue();
					int num3 = clearRequest.Pos.Row * 8 + clearRequest.Pos.Col;
					if (clearRequest.IsRejudgeOnly)
					{
						RejudgeSplashed(num3, clearRequest.Reason, clearRequest.DelayMs, clearRequest.DetonationSource);
						continue;
					}
					if (PendingHealthClearCounts[num3] > 0)
					{
						PendingHealthClearCounts[num3]--;
					}
					bool currentRequestIsChainFollowUp = CurrentRequestIsChainFollowUp;
					CurrentRequestIsChainFollowUp = clearRequest.IsChainFollowUp;
					ClearCell(solved, clearRequest.Pos, suppressClearEffect: false, clearRequest.DelayMs, clearRequest.Reason, clearRequest.Source, clearRequest.TrailOrigin, clearRequest.LandAnchor, clearRequest.DirectedTrail, clearRequest.OpensDirectedTrails, clearRequest.DetonationSource);
					CurrentRequestIsChainFollowUp = currentRequestIsChainFollowUp;
					continue;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("已出队", num);
				buffer[1] = ("上限", num2);
				buffer[2] = ("残留队列", ClearQueue.Count);
				buffer[3] = ("已消除", PieceClears.Count);
				instance.Warn((ELogModule)349, (ELogAuthor)88, "[DrainAndPack] 消除队列排空超上限，疑似死循环，强制中断", (ReadOnlySpan<(string, object)>)buffer);
				ClearQueue.Clear();
			}
			if (ChainTicked || DirectChainHits.Count == 0)
			{
				break;
			}
			ChainTicked = true;
			TickChainGroup(solved);
		}
		if (PieceClears.Count == 0 && PieceHits.Count == 0)
		{
			return null;
		}
		if (PieceClears.Count == 0)
		{
			solved.SegmentScore = LastSegmentScore;
			solved.SegmentCharge = LastSegmentCharge;
			solved.SegmentTrailCharge = LastSegmentTrailCharge;
			List<IJob> result = PackSegment();
			solved.Sequences.Clear();
			return result;
		}
		solved.SegmentScore = LastSegmentScore;
		solved.SegmentCharge = LastSegmentCharge;
		solved.SegmentTrailCharge = LastSegmentTrailCharge;
		if (LastSegmentScore > 0)
		{
			ScorePops.Add(new ScorePopEvent(LastSegmentScore));
		}
		SpawnSpecials(solved);
		int rowEnd = FillStrategy.RefillDirtyColumns(Board, DirtyCols, PieceMoves, LandedCols);
		if (solved.SegmentRecycleChargerClearCount > 0 || solved.SegmentRecycleHourglassClearCount > 0)
		{
			RecycleTrailSettles.Add(new RecycleTrailSettleEvent(solved.SegmentRecycleChargerClearCount, solved.SegmentRecycleHourglassClearCount, solved.SegmentTurnGain));
		}
		List<IJob> result2 = PackSegment();
		solved.Sequences.Clear();
		Detector.DetectInto(Board, 0, rowEnd, DirtyCols, solved.Sequences);
		return result2;
	}

	private List<IJob> PackSegment()
	{
		SegmentJobs segmentJobs = SegmentBuffers[SegmentBufferIndex];
		SegmentBufferIndex ^= 1;
		segmentJobs.Jobs.Clear();
		SegmentJobs.Pack(MechanicTips, segmentJobs.MechanicTips, segmentJobs.Jobs);
		SegmentJobs.Pack(SkillTips, segmentJobs.SkillTips, segmentJobs.Jobs);
		SegmentJobs.Pack(SkillTrails, segmentJobs.SkillTrails, segmentJobs.Jobs);
		SegmentJobs.Pack(MechanicTrails, segmentJobs.MechanicTrails, segmentJobs.Jobs);
		SegmentJobs.Pack(RecycleTrailSettles, segmentJobs.RecycleTrailSettles, segmentJobs.Jobs);
		SegmentJobs.Pack(ScorePops, segmentJobs.ScorePops, segmentJobs.Jobs);
		SegmentJobs.Pack(PieceTransforms, segmentJobs.Transforms, segmentJobs.Jobs);
		SegmentJobs.Pack(PieceAttaches, segmentJobs.Attaches, segmentJobs.Jobs);
		SegmentJobs.Pack(PieceRecolors, segmentJobs.Recolors, segmentJobs.Jobs);
		segmentJobs.PackBoard(PieceClears, PieceHits, PieceMoves);
		return segmentJobs.Jobs;
	}

	private void ClearCell(SolvedData solved, GridPosition pos, bool suppressClearEffect, int delayMs = 0, EPieceClearReason reason = EPieceClearReason.Matched, EPieceType? source = null, GridPosition? trailOrigin = null, GridPosition? landAnchor = null, EDirectedTrailType directedTrail = EDirectedTrailType.None, bool opensDirectedTrails = false, GridPosition? detonationSource = null)
	{
		int num = pos.Row * 8 + pos.Col;
		if (ClearedCells[num])
		{
			RejudgeSplashed(num, reason, delayMs, detonationSource);
			return;
		}
		Piece piece = Board.GetPiece(pos.Row, pos.Col);
		if (piece == null)
		{
			return;
		}
		if (!suppressClearEffect && !piece.Has(EPieceCaps.Clearable))
		{
			if (MatchThreeGameplayDefine.IsSplashed(reason) && !HitCells[num])
			{
				HitCells[num] = true;
				PieceHits.Add(new PieceHitEvent(pos, delayMs)
				{
					WaitLandAt = landAnchor,
					WaitDetonationAt = detonationSource
				});
			}
			return;
		}
		if (piece.Has(EPieceCaps.Chain) && ChainDurability(piece) > 0)
		{
			if (!CurrentRequestIsChainFollowUp)
			{
				GridPosition? landAnchor2 = (trailOrigin.HasValue ? new GridPosition?(pos) : landAnchor);
				CollectDirectChainHit(pos, delayMs, reason, trailOrigin, landAnchor2, directedTrail, detonationSource);
			}
			return;
		}
		if (!suppressClearEffect && piece.Has(EPieceCaps.Health) && !TakeDamage(piece, out var lives))
		{
			PieceHits.Add(new PieceHitEvent(pos, delayMs)
			{
				WaitLandAt = landAnchor,
				WaitDetonationAt = detonationSource,
				Lives = lives
			});
			return;
		}
		ClearedCells[num] = true;
		if (HasComponent<BombComponent>(piece))
		{
			Stats.AddClearedBomb();
		}
		if (HasComponent<CrossClearComponent>(piece))
		{
			Stats.AddClearedCross();
		}
		if (!suppressClearEffect && (HasComponent<BombComponent>(piece) || (piece.Has(EPieceCaps.Chain) && SharedChainBomb != null)))
		{
			reason = EPieceClearReason.BombSelf;
		}
		int count = PieceClears.Count;
		ClearEventIdx[num] = count;
		PieceClears.Add(new PieceClearEvent(pos, piece.Type, reason, delayMs)
		{
			TrailFrom = trailOrigin,
			DirectedTrail = directedTrail,
			OpensDirectedTrails = opensDirectedTrails,
			WaitLandAt = (trailOrigin.HasValue ? ((GridPosition?)null) : landAnchor),
			WaitDetonationAt = detonationSource,
			RecycleTrail = GetRecycleTrailType(piece.Type)
		});
		solved.ClearedThisSegment.Add(piece.Type);
		if (piece.Type == EPieceType.Charger)
		{
			solved.SegmentRecycleChargerClearCount++;
			if (solved.TrackRecycleCharger)
			{
				solved.RecycleChargerClearCount++;
			}
		}
		else if (piece.Type == EPieceType.Hourglass)
		{
			solved.SegmentRecycleHourglassClearCount++;
			if (solved.TrackRecycleHourglass)
			{
				solved.RecycleHourglassClearCount++;
			}
		}
		DirtyCols.Add(pos.Col);
		EliminateRule currentClearRule = CurrentClearRule;
		CurrentClearRule = SeqCellRule[num];
		EPieceType? currentDetonator = CurrentDetonator;
		CurrentDetonator = ((!suppressClearEffect && MatchThreeGameplayDefine.NormalPieceTypes.Contains(piece.Type)) ? new EPieceType?(piece.Type) : ((EPieceType?)null));
		int energyTrailCharged = EnergyTrailCharged;
		EnergyTrailCharged = 0;
		int currentClearDelayMs = CurrentClearDelayMs;
		CurrentClearDelayMs = delayMs;
		GridPosition? currentLandAnchor = CurrentLandAnchor;
		CurrentLandAnchor = (trailOrigin.HasValue ? new GridPosition?(pos) : landAnchor);
		List<IPieceComponent> components = piece.Components;
		for (int i = 0; i < components.Count; i++)
		{
			if (components[i] is IClearBehavior clearBehavior)
			{
				clearBehavior.OnCleared(Context, piece, pos, source);
			}
		}
		if (!suppressClearEffect && piece.Has(EPieceCaps.Chain))
		{
			if (SharedChainBomb != null && !HasComponent<BombComponent>(piece))
			{
				SharedChainBomb.OnCleared(Context, piece, pos, source);
			}
			if (SharedChainCross != null && !HasComponent<CrossClearComponent>(piece))
			{
				SharedChainCross.OnCleared(Context, piece, pos, source);
			}
		}
		CurrentDetonator = currentDetonator;
		CurrentClearRule = currentClearRule;
		CurrentClearDelayMs = currentClearDelayMs;
		CurrentLandAnchor = currentLandAnchor;
		if (EnergyTrailCharged > 0)
		{
			PieceClearEvent value = PieceClears[count];
			value.EnergyTrail = EnergyTrailCharged;
			PieceClears[count] = value;
		}
		EnergyTrailCharged = energyTrailCharged;
		if (SeqCellRule[num] != null)
		{
			DispatchAdjacent(pos, delayMs, landAnchor);
		}
		Board.ClearPiece(pos.Row, pos.Col);
	}

	private ERecycleTrailType GetRecycleTrailType(EPieceType pieceType)
	{
		return pieceType switch
		{
			EPieceType.Charger => ERecycleTrailType.Charger, 
			EPieceType.Hourglass => ERecycleTrailType.Hourglass, 
			_ => ERecycleTrailType.None, 
		};
	}

	private void RejudgeSplashed(int cellIdx, EPieceClearReason reason, int delayMs, GridPosition? detonationSource)
	{
		if (!MatchThreeGameplayDefine.IsSplashed(reason))
		{
			return;
		}
		int num = ClearEventIdx[cellIdx];
		if (num < 0)
		{
			return;
		}
		PieceClearEvent value = PieceClears[num];
		if (value.Reason != EPieceClearReason.Matched)
		{
			return;
		}
		value.Reason = reason;
		if (!detonationSource.HasValue || IsSamePosition(detonationSource.Value, value.Pos))
		{
			PieceClears[num] = value;
			return;
		}
		if (!WouldCreateDetonationCycle(value.Pos, detonationSource.Value))
		{
			value.DelayMs = delayMs;
			value.WaitDetonationAt = detonationSource;
		}
		PieceClears[num] = value;
	}

	private bool WouldCreateDetonationCycle(GridPosition target, GridPosition source)
	{
		Array.Clear(DetonationDependencyVisited, 0, DetonationDependencyVisited.Length);
		return DependsOnPosition(source, target);
	}

	private bool DependsOnPosition(GridPosition current, GridPosition target)
	{
		if (IsSamePosition(current, target))
		{
			return true;
		}
		int num = current.Row * 8 + current.Col;
		if (DetonationDependencyVisited[num])
		{
			return false;
		}
		DetonationDependencyVisited[num] = true;
		int num2 = ClearEventIdx[num];
		if (num2 >= 0)
		{
			PieceClearEvent pieceClearEvent = PieceClears[num2];
			if (DependencyReachesTarget(pieceClearEvent.TrailFrom, target) || DependencyReachesTarget(pieceClearEvent.WaitLandAt, target) || DependencyReachesTarget(pieceClearEvent.WaitDetonationAt, target))
			{
				return true;
			}
		}
		for (int i = 0; i < PieceHits.Count; i++)
		{
			PieceHitEvent pieceHitEvent = PieceHits[i];
			if (IsSamePosition(pieceHitEvent.Pos, current) && (DependencyReachesTarget(pieceHitEvent.TrailFrom, target) || DependencyReachesTarget(pieceHitEvent.WaitLandAt, target) || DependencyReachesTarget(pieceHitEvent.WaitDetonationAt, target)))
			{
				return true;
			}
		}
		return false;
	}

	private bool DependencyReachesTarget(GridPosition? dependency, GridPosition target)
	{
		if (dependency.HasValue)
		{
			return DependsOnPosition(dependency.Value, target);
		}
		return false;
	}

	private static bool IsSamePosition(GridPosition? position, GridPosition target)
	{
		if (position.HasValue && position.Value.Row == target.Row)
		{
			return position.Value.Col == target.Col;
		}
		return false;
	}

	private static bool TakeDamage(Piece piece, out int lives)
	{
		lives = 0;
		HealthComponent healthComponent = FindComponent<HealthComponent>(piece);
		if (healthComponent == null)
		{
			return true;
		}
		ref PieceComponentState reference = ref piece.StateOf(healthComponent);
		reference.Val1--;
		lives = reference.Val1;
		return lives <= 0;
	}

	private void DispatchAdjacent(GridPosition pos, int delayMs, GridPosition? landAnchor)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = pos.Row + Dr[i];
			int num2 = pos.Col + Dc[i];
			if (!Board.InBounds(num, num2) || ClearedCells[num * 8 + num2])
			{
				continue;
			}
			Piece piece = Board.GetPiece(num, num2);
			if (piece != null && piece.Has(EPieceCaps.AdjacentClear))
			{
				GridPosition pos2 = new GridPosition(num, num2);
				if (TakeDamage(piece, out var lives))
				{
					Context.RemovePiece(pos2);
					continue;
				}
				PieceHits.Add(new PieceHitEvent(pos2, delayMs)
				{
					WaitLandAt = landAnchor,
					Lives = lives,
					PlayAnim = false
				});
			}
		}
	}

	private void CollectDirectChainHit(GridPosition pos, int delayMs, EPieceClearReason reason, GridPosition? trailOrigin, GridPosition? landAnchor, EDirectedTrailType directedTrail, GridPosition? detonationSource)
	{
		int num = pos.Row * 8 + pos.Col;
		if (!DirectChainHitCells[num])
		{
			DirectChainHitCells[num] = true;
			DirectChainHits.Add(new ChainDirectHitData(pos, delayMs, reason, trailOrigin, landAnchor, directedTrail, detonationSource));
		}
	}

	private void TickChainGroup(SolvedData solved)
	{
		SharedChainBomb = null;
		SharedChainCross = null;
		int num = PrepareChainGroupEffects();
		GridPosition source = SelectChainDetonationSource();
		bool hasTrailTargets = !SuppressChainDetonationTrails && num > DirectChainHits.Count;
		TickChainPieces(solved, source, hasTrailTargets);
	}

	private int PrepareChainGroupEffects()
	{
		int num = 0;
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Piece piece = Board.GetPiece(i, j);
				if (piece != null && piece.Has(EPieceCaps.Chain) && FindComponent<ChainComponent>(piece) != null)
				{
					num++;
					if (SharedChainBomb == null)
					{
						SharedChainBomb = FindComponent<BombComponent>(piece);
					}
					if (SharedChainCross == null)
					{
						SharedChainCross = FindComponent<CrossClearComponent>(piece);
					}
				}
			}
		}
		return num;
	}

	private int TickChainPieces(SolvedData solved, GridPosition source, bool hasTrailTargets)
	{
		int num = ReduceChainDurabilityAt(source);
		for (int i = 0; i < DirectChainHits.Count; i++)
		{
			GridPosition pos = DirectChainHits[i].Pos;
			if (pos.Row != source.Row || pos.Col != source.Col)
			{
				num += ReduceChainDurabilityAt(pos);
			}
		}
		for (int j = 0; j < 7; j++)
		{
			for (int k = 0; k < 8; k++)
			{
				int num2 = j * 8 + k;
				if (!DirectChainHitCells[num2])
				{
					num += ReduceChainDurabilityAt(new GridPosition(j, k));
				}
			}
		}
		DispatchChainPieceAt(solved, source, source, hasTrailTargets);
		for (int l = 0; l < DirectChainHits.Count; l++)
		{
			GridPosition pos2 = DirectChainHits[l].Pos;
			if (pos2.Row != source.Row || pos2.Col != source.Col)
			{
				DispatchChainPieceAt(solved, pos2, source, hasTrailTargets);
			}
		}
		for (int m = 0; m < 7; m++)
		{
			for (int n = 0; n < 8; n++)
			{
				int num3 = m * 8 + n;
				if (!DirectChainHitCells[num3])
				{
					DispatchChainPieceAt(solved, new GridPosition(m, n), source, hasTrailTargets);
				}
			}
		}
		return num;
	}

	private int ReduceChainDurabilityAt(GridPosition pos)
	{
		Piece piece = Board.GetPiece(pos.Row, pos.Col);
		if (piece == null || !piece.Has(EPieceCaps.Chain))
		{
			return 0;
		}
		ChainComponent chainComponent = FindComponent<ChainComponent>(piece);
		if (chainComponent == null)
		{
			return 0;
		}
		ref PieceComponentState reference = ref piece.StateOf(chainComponent);
		reference.Val1--;
		return (reference.Val1 <= 0) ? 1 : 0;
	}

	private void DispatchChainPieceAt(SolvedData solved, GridPosition pos, GridPosition source, bool hasTrailTargets)
	{
		Piece piece = Board.GetPiece(pos.Row, pos.Col);
		if (piece != null && piece.Has(EPieceCaps.Chain))
		{
			ChainComponent chainComponent = FindComponent<ChainComponent>(piece);
			if (chainComponent != null)
			{
				DispatchChainPiece(solved, pos, piece, chainComponent, source, hasTrailTargets);
			}
		}
	}

	private void DispatchChainPiece(SolvedData solved, GridPosition pos, Piece piece, ChainComponent chain, GridPosition source, bool hasTrailTargets)
	{
		ChainDirectHitData? chainDirectHitData = FindDirectChainHit(pos);
		GridPosition? gridPosition = null;
		GridPosition? gridPosition2 = null;
		EDirectedTrailType directedTrail = EDirectedTrailType.None;
		GridPosition? gridPosition3 = null;
		int delayMs = 0;
		if (chainDirectHitData.HasValue)
		{
			delayMs = chainDirectHitData.Value.DelayMs;
			gridPosition = chainDirectHitData.Value.TrailOrigin;
			gridPosition2 = chainDirectHitData.Value.LandAnchor;
			directedTrail = chainDirectHitData.Value.DirectedTrail;
			gridPosition3 = chainDirectHitData.Value.DetonationSource;
		}
		else if (!SuppressChainDetonationTrails)
		{
			gridPosition = source;
			directedTrail = EDirectedTrailType.ChainDetonation;
		}
		ref PieceComponentState reference = ref piece.StateOf(chain);
		bool opensDirectedTrails = hasTrailTargets && pos.Row == source.Row && pos.Col == source.Col;
		if (reference.Val1 <= 0)
		{
			EPieceClearReason reason = (chainDirectHitData.HasValue ? chainDirectHitData.Value.Reason : EPieceClearReason.ClearSelf);
			bool currentRequestIsChainFollowUp = CurrentRequestIsChainFollowUp;
			CurrentRequestIsChainFollowUp = true;
			ClearCell(solved, pos, suppressClearEffect: false, delayMs, reason, null, gridPosition, gridPosition.HasValue ? ((GridPosition?)null) : gridPosition2, directedTrail, opensDirectedTrails, gridPosition3);
			CurrentRequestIsChainFollowUp = currentRequestIsChainFollowUp;
			return;
		}
		PieceHits.Add(new PieceHitEvent(pos, delayMs)
		{
			TrailFrom = gridPosition,
			DirectedTrail = directedTrail,
			OpensDirectedTrails = opensDirectedTrails,
			WaitLandAt = (gridPosition.HasValue ? ((GridPosition?)null) : gridPosition2),
			WaitDetonationAt = gridPosition3,
			StatePiece = piece
		});
		GridPosition? landAnchor = (gridPosition.HasValue ? new GridPosition?(pos) : gridPosition2);
		bool currentRequestIsChainFollowUp2 = CurrentRequestIsChainFollowUp;
		CurrentRequestIsChainFollowUp = true;
		DispatchChainEffects(pos, piece, delayMs, landAnchor);
		CurrentRequestIsChainFollowUp = currentRequestIsChainFollowUp2;
	}

	private GridPosition SelectChainDetonationSource()
	{
		if (PreferredChainSource.HasValue && IsDirectChainHit(PreferredChainSource.Value))
		{
			return PreferredChainSource.Value;
		}
		if (AlternateChainSource.HasValue && IsDirectChainHit(AlternateChainSource.Value))
		{
			return AlternateChainSource.Value;
		}
		return DirectChainHits[Rng.Next(DirectChainHits.Count)].Pos;
	}

	private bool IsDirectChainHit(GridPosition pos)
	{
		return DirectChainHitCells[pos.Row * 8 + pos.Col];
	}

	private ChainDirectHitData? FindDirectChainHit(GridPosition pos)
	{
		for (int i = 0; i < DirectChainHits.Count; i++)
		{
			ChainDirectHitData value = DirectChainHits[i];
			if (value.Pos.Row == pos.Row && value.Pos.Col == pos.Col)
			{
				return value;
			}
		}
		return null;
	}

	private void DispatchChainEffects(GridPosition pos, Piece piece, int delayMs, GridPosition? landAnchor)
	{
		int currentClearDelayMs = CurrentClearDelayMs;
		GridPosition? currentLandAnchor = CurrentLandAnchor;
		CurrentClearDelayMs = delayMs;
		CurrentLandAnchor = landAnchor;
		(FindComponent<BombComponent>(piece) ?? SharedChainBomb)?.OnCleared(Context, piece, pos, null);
		(FindComponent<CrossClearComponent>(piece) ?? SharedChainCross)?.OnCleared(Context, piece, pos, null);
		CurrentClearDelayMs = currentClearDelayMs;
		CurrentLandAnchor = currentLandAnchor;
	}

	private static T? FindComponent<T>(Piece piece) where T : class, IPieceComponent
	{
		foreach (IPieceComponent component in piece.Components)
		{
			if (component is T result)
			{
				return result;
			}
		}
		return null;
	}

	private static int ChainDurability(Piece piece)
	{
		ChainComponent chainComponent = FindComponent<ChainComponent>(piece);
		if (chainComponent != null)
		{
			return piece.StateOf(chainComponent).Val1;
		}
		return 0;
	}

	private static bool HasComponent<T>(Piece piece) where T : IPieceComponent
	{
		foreach (IPieceComponent component in piece.Components)
		{
			if (component is T)
			{
				return true;
			}
		}
		return false;
	}

	private static bool HasBuff(Piece piece)
	{
		if (!HasComponent<BombComponent>(piece) && !HasComponent<CrossClearComponent>(piece))
		{
			return piece.Has(EPieceCaps.Chain);
		}
		return true;
	}

	private void EnqueueClearRequest(ClearRequest request)
	{
		int num = request.Pos.Row * 8 + request.Pos.Col;
		Piece piece = Board.GetPiece(request.Pos.Row, request.Pos.Col);
		if (!ClearedCells[num] && piece != null && piece.Has(EPieceCaps.Health))
		{
			HealthComponent healthComponent = FindComponent<HealthComponent>(piece);
			int num2 = ((healthComponent == null) ? 1 : piece.StateOf(healthComponent).Val1);
			if (PendingHealthClearCounts[num] < num2)
			{
				PendingHealthClearCounts[num]++;
				RequestedClearCells[num] = true;
				if (piece.Has(EPieceCaps.Chain) && ChainDurability(piece) > 0 && !request.IsChainFollowUp)
				{
					RequestedDirectChainHitCells[num] = true;
				}
				ClearQueue.Enqueue(request);
			}
			else if (piece.Has(EPieceCaps.Chain) && ChainDurability(piece) > 0 && !request.IsChainFollowUp && !RequestedDirectChainHitCells[num])
			{
				RequestedDirectChainHitCells[num] = true;
				ClearQueue.Enqueue(request);
			}
			else
			{
				EnqueueRejudgeRequest(request, num);
			}
		}
		else if (!ClearedCells[num] && !RequestedClearCells[num])
		{
			RequestedClearCells[num] = true;
			if (piece != null && piece.Has(EPieceCaps.Chain) && ChainDurability(piece) > 0 && !request.IsChainFollowUp)
			{
				RequestedDirectChainHitCells[num] = true;
			}
			ClearQueue.Enqueue(request);
		}
		else if (!ClearedCells[num] && piece != null && piece.Has(EPieceCaps.Chain) && ChainDurability(piece) > 0 && !request.IsChainFollowUp && !RequestedDirectChainHitCells[num])
		{
			RequestedDirectChainHitCells[num] = true;
			ClearQueue.Enqueue(request);
		}
		else
		{
			EnqueueRejudgeRequest(request, num);
		}
	}

	private void EnqueueRejudgeRequest(ClearRequest request, int cellIndex)
	{
		if (MatchThreeGameplayDefine.IsSplashed(request.Reason) && !RequestedRejudgeCells[cellIndex])
		{
			RequestedRejudgeCells[cellIndex] = true;
			Queue<ClearRequest> clearQueue = ClearQueue;
			GridPosition pos = request.Pos;
			int delayMs = request.DelayMs;
			EPieceClearReason reason = request.Reason;
			GridPosition? detonationSource = request.DetonationSource;
			clearQueue.Enqueue(new ClearRequest(pos, delayMs, reason, null, null, null, EDirectedTrailType.None, opensDirectedTrails: false, isChainFollowUp: false, detonationSource, isRejudgeOnly: true));
		}
	}

	private void SpawnSpecials(SolvedData solved)
	{
		for (int i = 0; i < solved.SpecialItemSlots.Count; i++)
		{
			SpawnSlot spawnSlot = solved.SpecialItemSlots[i];
			Piece piece = Board.GetPiece(spawnSlot.Pos.Row, spawnSlot.Pos.Col);
			if (piece == null)
			{
				piece = Board.RentPiece(spawnSlot.Type, spawnSlot.Extra);
				Board.SetPiece(spawnSlot.Pos.Row, spawnSlot.Pos.Col, piece);
			}
			else if (!piece.Has(EPieceCaps.Chain))
			{
				piece = Board.ReplacePiece(spawnSlot.Pos.Row, spawnSlot.Pos.Col, spawnSlot.Type, spawnSlot.Extra);
			}
			else
			{
				if (i >= SpawnSlotSeqs.Count || !TryFindEmptyCellInSeq(SpawnSlotSeqs[i], spawnSlot.Pos, out var found))
				{
					continue;
				}
				piece = Board.RentPiece(spawnSlot.Type, spawnSlot.Extra);
				Board.SetPiece(found.Row, found.Col, piece);
				spawnSlot.Pos = found;
			}
			int num = spawnSlot.Pos.Row * 8 + spawnSlot.Pos.Col;
			int num2 = ClearEventIdx[num];
			if (num2 < 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("Pos", $"({spawnSlot.Pos.Row},{spawnSlot.Pos.Col})");
				buffer[1] = ("Type", spawnSlot.Type);
				instance.Error((ELogModule)349, (ELogAuthor)88, "[SpawnSpecials] 产物位本段没有消除事件，产物无处挂载", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PieceClearEvent value = PieceClears[num2];
				value.SpawnType = spawnSlot.Type;
				value.SpawnPiece = piece;
				PieceClears[num2] = value;
				DirtyCols.Add(spawnSlot.Pos.Col);
				CountGeneratedSpecial(spawnSlot.Type, spawnSlot.Extra);
			}
		}
		solved.SpecialItemSlots.Clear();
		SpawnSlotSeqs.Clear();
	}

	private bool TryFindEmptyCellInSeq(in ItemSequence seq, GridPosition exclude, out GridPosition found)
	{
		for (int i = 0; i < seq.HLen; i++)
		{
			int hStartRow = seq.HStartRow;
			int num = seq.HStartCol + i;
			if ((hStartRow != exclude.Row || num != exclude.Col) && Board.GetPiece(hStartRow, num) == null)
			{
				found = new GridPosition(hStartRow, num);
				return true;
			}
		}
		for (int j = 0; j < seq.VLen; j++)
		{
			int num2 = seq.VStartRow + j;
			int vStartCol = seq.VStartCol;
			if ((num2 != exclude.Row || vStartCol != exclude.Col) && Board.GetPiece(num2, vStartCol) == null)
			{
				found = new GridPosition(num2, vStartCol);
				return true;
			}
		}
		found = default;
		return false;
	}
}
