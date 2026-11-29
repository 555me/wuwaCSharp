using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.AIGearStrategy;

namespace CSharpScript.Game.LevelGamePlay.Chess.TicTacToe;

public class TicTacToeAiController : TicTacToeController
{
	private const int MAX_AI_ITERATION_COUNT = 20;

	private const int MAX_PLAYER_ITERATION_COUNT = 5;

	private ETicTacToeBoardContent PlayerCamp = ETicTacToeBoardContent.White;

	private readonly List<int> BoardInfo = new List<int>();

	private readonly List<int> NextPoints = new List<int>();

	private readonly List<int> PrePoints = new List<int>();

	private readonly List<int> CirclePoints = new List<int>();

	private readonly List<int> BoardInfoCopy = new List<int>();

	private readonly List<int[]> IterationInfos = new List<int[]>();

	private readonly List<int[]> PlayerIterationInfos = new List<int[]>();

	private readonly List<int> HistoryOperates = new List<int>();

	private readonly int SourceWinWeight = 100;

	private readonly int WinWeight = 5;

	private float SourceLostWeight = -5f;

	private float LostWeight = -5f;

	private float RoundDecay = 0.8f;

	private readonly int CenterBlockWeight = 5;

	private readonly int LineBlockWeight = 8;

	private readonly int StepCost = 3;

	private int IterationCount = 3;

	private int PlayerIterationCount = 2;

	private float IterationDecay = 0.8f;

	private readonly int HistoryQueueMemberCount = 5;

	private readonly int RepeatOperationWeight = -300;

	public void InitAi(TicTacToeBoard board, ETicTacToeBoardContent camp, ETicTacToeBoardContent playerCamp)
	{
		Init(board, camp);
		PlayerCamp = playerCamp;
		ChessBoard.GetBoardInfo(BoardInfo);
		ChessBoard.GetNextPoints(NextPoints);
		ChessBoard.GetPrePoints(PrePoints);
		ChessBoard.GetCirclePoints(CirclePoints);
		for (int i = 0; i < 20; i++)
		{
			IterationInfos.Add(new int[0]);
		}
		for (int j = 0; j < 5; j++)
		{
			PlayerIterationInfos.Add(new int[0]);
		}
	}

	public override bool MovePiece(int newIndex)
	{
		int selectIndex = SelectIndex;
		bool flag = base.MovePiece(newIndex);
		if (!flag)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("oldIndex", selectIndex);
			buffer[1] = ("newIndex", newIndex);
			instance.Info((ELogModule)109, (ELogAuthor)37, "[TicTacToe]AI Move Failed", (ReadOnlySpan<(string, object)>)buffer);
		}
		return flag;
	}

	public override void OnStartRound()
	{
		ChessBoard.GetBoardInfo(BoardInfo);
		int num = -1;
		int num2 = -99999;
		int num3 = -1;
		for (int i = 0; i < BoardInfo.Count; i++)
		{
			if (BoardInfo[i] == (int)SelfCamp)
			{
				(int, int) tuple = CalculateMoveWeight(i);
				if (tuple.Item1 > num2)
				{
					num = i;
					(num2, num3) = tuple;
				}
			}
		}
		if (num > -1)
		{
			int item = CalculateHistoryOperateValue(num, num3);
			HistoryOperates.Add(item);
			if (HistoryOperates.Count > HistoryQueueMemberCount)
			{
				HistoryOperates.RemoveAt(0);
			}
			SelectIndex = num;
			MovePiece(num3);
		}
		LostWeight *= RoundDecay;
	}

	public override void OnStartGame()
	{
		base.OnStartGame();
		HistoryOperates.Clear();
		LostWeight = SourceLostWeight;
	}

	private int CalculateHistoryOperateValue(int index, int moveTo)
	{
		return index * 100 + moveTo;
	}

	private (int, int) CalculateMoveWeight(int index)
	{
		int num = -99999;
		int item = -1;
		IReadOnlyList<int> noneNeighbors = ChessBoard.GetNoneNeighbors(index);
		if (noneNeighbors.Count < 1)
		{
			return (num, item);
		}
		foreach (int item3 in noneNeighbors)
		{
			BoardInfo[index] = 0;
			BoardInfo[item3] = (int)SelfCamp;
			BoardInfoCopy.Clear();
			foreach (int item4 in BoardInfo)
			{
				BoardInfoCopy.Add(item4);
			}
			if (CheckGameOver(BoardInfoCopy, item3))
			{
				return (SourceWinWeight * WinWeight, item3);
			}
			int num2 = Math.Min(20, IterationCount) - 1;
			int item2 = CalculateHistoryOperateValue(index, item3);
			int num3 = (HistoryOperates.Contains(item2) ? RepeatOperationWeight : 0);
			int num4 = CalculateWinWeight(BoardInfoCopy, SelfCamp) + IterationCalculateWeight(PlayerCamp, BoardInfoCopy, num2, num2, isPlayerInteraction: false, SelfCamp, PlayerCamp) + num3;
			if (num4 > num)
			{
				num = num4;
				item = item3;
			}
			BoardInfo[index] = (int)SelfCamp;
			BoardInfo[item3] = 0;
		}
		return (num, item);
	}

	protected bool CheckGameOver(List<int> infos, int startIndex)
	{
		int num = infos[startIndex];
		if (num == 0)
		{
			return false;
		}
		int count = CirclePoints.Count;
		int num2 = CirclePoints.Count / 2;
		if (startIndex != ChessBoard.CenterIndex)
		{
			int num3 = ChessBoard.WinLineCount - 1;
			int num4 = NextPoints[startIndex];
			int num5 = NextPoints[startIndex];
			while (num3-- > 0)
			{
				if (infos[num5] != num)
				{
					num3++;
					break;
				}
				num5 = NextPoints[num5];
				if (num5 == num4)
				{
					break;
				}
			}
			int num6 = NextPoints[startIndex];
			int num7 = PrePoints[startIndex];
			while (num3-- > 0)
			{
				if (infos[num7] != num)
				{
					num3++;
					break;
				}
				num7 = PrePoints[num7];
				if (num7 == num6)
				{
					break;
				}
			}
			if (num3 < 1)
			{
				return true;
			}
			if (num == infos[ChessBoard.CenterIndex])
			{
				int num8 = CirclePoints.IndexOf(startIndex);
				if (num8 > -1)
				{
					int index = (num8 + num2) % count;
					if (num == infos[CirclePoints[index]])
					{
						return true;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < num2; i++)
			{
				int index2 = (i + num2) % count;
				if (num == infos[CirclePoints[i]] && num == infos[CirclePoints[index2]])
				{
					return true;
				}
			}
		}
		return false;
	}

	private int IterationCalculateWeight(ETicTacToeBoardContent camp, List<int> infos, int iterationCount, int startInteractionCount, bool isPlayerInteraction, ETicTacToeBoardContent selfCamp, ETicTacToeBoardContent targetCamp)
	{
		if (iterationCount < 0)
		{
			return 0;
		}
		float num = 1f;
		for (int num2 = startInteractionCount; num2 > iterationCount; num2--)
		{
			num *= IterationDecay;
		}
		int iterationCount2 = iterationCount - 1;
		if (camp == selfCamp)
		{
			int num3 = -99999;
			for (int i = 0; i < infos.Count; i++)
			{
				if (infos[i] != (int)camp)
				{
					continue;
				}
				foreach (int noneNeighborsWithCustomInfo in ChessBoard.GetNoneNeighborsWithCustomInfos(infos, i))
				{
					if (infos[noneNeighborsWithCustomInfo] != 0)
					{
						return -1;
					}
					infos[i] = 0;
					infos[noneNeighborsWithCustomInfo] = (int)camp;
					if (CheckGameOver(infos, noneNeighborsWithCustomInfo))
					{
						return (int)((float)(SourceWinWeight * WinWeight) * num);
					}
					int[] array = (isPlayerInteraction ? PlayerIterationInfos[startInteractionCount - iterationCount] : IterationInfos[startInteractionCount - iterationCount]);
					Array.Resize(ref array, infos.Count);
					infos.CopyTo(array, 0);
					if (!isPlayerInteraction)
					{
						IterationInfos[startInteractionCount - iterationCount] = array;
					}
					else
					{
						PlayerIterationInfos[startInteractionCount - iterationCount] = array;
					}
					List<int> infos2 = new List<int>(array);
					int num4 = (int)((float)CalculateWinWeight(infos2, camp) * num) + IterationCalculateWeight(targetCamp, infos2, iterationCount2, startInteractionCount, isPlayerInteraction, selfCamp, targetCamp);
					if (num4 > num3)
					{
						num3 = num4;
					}
					infos[i] = (int)camp;
					infos[noneNeighborsWithCustomInfo] = 0;
				}
			}
			return num3;
		}
		int num5 = 9999;
		for (int j = 0; j < infos.Count; j++)
		{
			if (infos[j] != (int)camp)
			{
				continue;
			}
			foreach (int noneNeighborsWithCustomInfo2 in ChessBoard.GetNoneNeighborsWithCustomInfos(infos, j))
			{
				if (infos[noneNeighborsWithCustomInfo2] != 0)
				{
					return -1;
				}
				infos[j] = 0;
				infos[noneNeighborsWithCustomInfo2] = (int)camp;
				if (CheckGameOver(infos, noneNeighborsWithCustomInfo2))
				{
					return (int)((float)SourceWinWeight * LostWeight * num);
				}
				int[] array2 = (isPlayerInteraction ? PlayerIterationInfos[startInteractionCount - iterationCount] : IterationInfos[startInteractionCount - iterationCount]);
				Array.Resize(ref array2, infos.Count);
				infos.CopyTo(array2, 0);
				if (!isPlayerInteraction)
				{
					IterationInfos[startInteractionCount - iterationCount] = array2;
				}
				else
				{
					PlayerIterationInfos[startInteractionCount - iterationCount] = array2;
				}
				int num6 = 0;
				List<int> infos3 = new List<int>(array2);
				if (isPlayerInteraction)
				{
					num6 = (int)((float)CalculateWinWeight(infos, camp) * (0f - num)) + IterationCalculateWeight(selfCamp, infos3, iterationCount2, startInteractionCount, isPlayerInteraction, selfCamp, targetCamp);
				}
				else
				{
					int num7 = Math.Min(5, PlayerIterationCount) - 1;
					num6 = (int)((float)CalculateWinWeight(infos, camp) * (0f - num)) + (int)((float)IterationCalculateWeight(selfCamp, infos3, num7, num7, isPlayerInteraction: true, targetCamp, selfCamp) * IterationDecay * (0f - num));
				}
				if (num6 < num5)
				{
					num5 = num6;
				}
				infos[j] = (int)camp;
				infos[noneNeighborsWithCustomInfo2] = 0;
			}
		}
		return num5;
	}

	public void RefreshAiInfo(BP_AIGearStrategy_C aiInfo)
	{
		SourceLostWeight = aiInfo.LostWeight;
		RoundDecay = aiInfo.RoundDecay;
		IterationCount = aiInfo.IterationCount;
		PlayerIterationCount = aiInfo.PlayerIterationCount;
		IterationDecay = aiInfo.IterationDecay;
	}

	private int CalculateLineWinWeight(List<int> infos, ETicTacToeBoardContent camp, int sourceWinLineCount, bool isCenterEmpty, bool ignoreCenter)
	{
		int num = SourceWinWeight;
		int num2 = 0;
		int num3 = 0;
		int num4 = sourceWinLineCount;
		int num5 = NextPoints[0];
		while (num4 > 0)
		{
			if (infos[num5] == (int)camp)
			{
				num4--;
				if (num2 > 0)
				{
					if (!ignoreCenter)
					{
						num2 = Math.Min(num2 - num3, isCenterEmpty ? StepCost : (StepCost * CenterBlockWeight));
					}
					num -= num2 + num3;
					num2 = 0;
					num3 = 0;
				}
			}
			else if (num4 < sourceWinLineCount)
			{
				num3 = ((infos[num5] == 0) ? StepCost : (StepCost * LineBlockWeight));
				num2 += num3;
			}
			num5 = NextPoints[num5];
			if (num5 == NextPoints[0])
			{
				break;
			}
		}
		num4 = ChessBoard.WinLineCount;
		int num6 = SourceWinWeight;
		num2 = 0;
		num3 = 0;
		num4 = sourceWinLineCount;
		int num7 = PrePoints[0];
		while (num4 > 0)
		{
			if (infos[num7] == (int)camp)
			{
				num4--;
				if (num2 > 0)
				{
					if (!ignoreCenter)
					{
						num2 = Math.Min(num2 - num3, isCenterEmpty ? StepCost : (StepCost * CenterBlockWeight));
					}
					num6 -= num2 + num3;
					num2 = 0;
					num3 = 0;
				}
			}
			else if (num4 < sourceWinLineCount)
			{
				num3 = ((infos[num7] == 0) ? StepCost : (StepCost * LineBlockWeight));
				num2 += num3;
			}
			num7 = PrePoints[num7];
			if (num7 == PrePoints[0])
			{
				break;
			}
		}
		return Math.Max(num6, num);
	}

	private int CalcualteDiagonalLineWeight(List<int> infos, int centerIndex)
	{
		int num = infos[centerIndex];
		int num2 = -99999;
		int count = CirclePoints.Count;
		int num3 = count / 2;
		for (int i = 0; i < num3; i++)
		{
			int num4 = 0;
			int num5 = -1;
			int num6 = -1;
			for (int j = i; j < i + num3; j++)
			{
				int num7 = infos[CirclePoints[j]];
				if (num7 == num)
				{
					num5 = num4;
					break;
				}
				num4 += ((num7 == 0) ? StepCost : (StepCost * LineBlockWeight));
			}
			num4 = 0;
			for (int num8 = i; num8 > i - num3; num8--)
			{
				int index = ((num8 < 0) ? (num8 + count) : num8);
				int num9 = infos[CirclePoints[index]];
				if (num9 == num)
				{
					num5 = Math.Min(num5, num4);
					break;
				}
				num4 += ((num9 == 0) ? StepCost : (StepCost * LineBlockWeight));
			}
			num4 = 0;
			for (int num10 = i + num3; num10 > i; num10--)
			{
				int num11 = infos[CirclePoints[num10]];
				if (num11 == num)
				{
					num6 = num4;
					break;
				}
				num4 += ((num11 == 0) ? StepCost : (StepCost * LineBlockWeight));
			}
			for (int k = i + num3; k < i + num3 + num3; k++)
			{
				int index2 = ((k >= count) ? (k - count) : k);
				int num12 = infos[CirclePoints[index2]];
				if (num12 == num)
				{
					num6 = Math.Min(num6, num4);
					break;
				}
				num4 += ((num12 == 0) ? StepCost : (StepCost * LineBlockWeight));
			}
			num2 = Math.Max(num2, SourceWinWeight - num6 - num5);
		}
		return num2;
	}

	private int CalculateWinWeight(List<int> infos, ETicTacToeBoardContent camp)
	{
		int centerIndex = ChessBoard.CenterIndex;
		int winLineCount = ChessBoard.WinLineCount;
		bool flag = infos[centerIndex] == 0;
		if (infos[centerIndex] != (int)camp)
		{
			int val = CalculateLineWinWeight(infos, camp, winLineCount, flag, ignoreCenter: false);
			int num = CalcualteDiagonalLineWeight(infos, centerIndex) - StepCost * CenterBlockWeight;
			if (!flag)
			{
				num -= StepCost * CenterBlockWeight;
			}
			return Math.Max(val, num);
		}
		int sourceWinLineCount = winLineCount - 1;
		int val2 = CalculateLineWinWeight(infos, camp, sourceWinLineCount, isCenterEmpty: false, ignoreCenter: true);
		int val3 = CalcualteDiagonalLineWeight(infos, centerIndex) - StepCost * CenterBlockWeight;
		return Math.Max(val2, val3);
	}
}
