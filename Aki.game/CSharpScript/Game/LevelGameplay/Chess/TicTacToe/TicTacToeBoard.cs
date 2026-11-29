using System;
using System.Collections.Generic;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Chess.TicTacToe;

public class TicTacToeBoard
{
	protected int[] OriginBoardInfo = new int[9] { 0, 0, 2, 2, 1, 1, 0, 1, 2 };

	protected int[] BoardInfo = new int[9] { 0, 0, 2, 2, 1, 1, 0, 1, 2 };

	protected int[] NextPoints = new int[9] { 1, 2, 5, 0, -1, 8, 3, 6, 7 };

	protected int[] PrePoints = new int[9] { 3, 0, 1, 6, -1, 2, 7, 8, 5 };

	protected int[] CirclePoints = new int[8] { 1, 2, 5, 8, 7, 6, 3, 0 };

	private readonly int BoardLengthInternal = 3;

	private readonly int CenterIndexInternal = 4;

	private int WinLineCountInternal = 3;

	private Action<ETicTacToeBoardContent>? OnGameOver;

	private Action? OnEndRound;

	protected List<int> SelectNeighbors = new List<int>();

	public int BoardLength => BoardLengthInternal;

	public int CenterIndex => CenterIndexInternal;

	public int WinLineCount => WinLineCountInternal;

	public void GetBoardInfo(List<int> infos)
	{
		infos.Clear();
		int[] boardInfo = BoardInfo;
		foreach (int item in boardInfo)
		{
			infos.Add(item);
		}
	}

	public void GetNextPoints(List<int> points)
	{
		points.Clear();
		int[] nextPoints = NextPoints;
		foreach (int item in nextPoints)
		{
			points.Add(item);
		}
	}

	public void GetPrePoints(List<int> points)
	{
		points.Clear();
		int[] prePoints = PrePoints;
		foreach (int item in prePoints)
		{
			points.Add(item);
		}
	}

	public void GetCirclePoints(List<int> points)
	{
		points.Clear();
		int[] circlePoints = CirclePoints;
		foreach (int item in circlePoints)
		{
			points.Add(item);
		}
	}

	public void Init(int winLineCount, Action<ETicTacToeBoardContent> onGameOver, Action onEndRound)
	{
		WinLineCountInternal = winLineCount;
		OnGameOver = onGameOver;
		OnEndRound = onEndRound;
	}

	public void InitOriginBoardInfo(ETicTacToeBoardContent[] originInfo)
	{
		Array.Resize(ref OriginBoardInfo, originInfo.Length);
		Array.Resize(ref BoardInfo, originInfo.Length);
		for (int i = 0; i < originInfo.Length; i++)
		{
			OriginBoardInfo[i] = (int)originInfo[i];
			BoardInfo[i] = (int)originInfo[i];
		}
	}

	public void InitBoardInfo(ETicTacToeBoardContent[] originInfo)
	{
		Array.Resize(ref BoardInfo, originInfo.Length);
		for (int i = 0; i < originInfo.Length; i++)
		{
			BoardInfo[i] = (int)originInfo[i];
		}
	}

	public void StartGame()
	{
	}

	public void ResetGame()
	{
		BoardInfo = new int[OriginBoardInfo.Length];
		for (int i = 0; i < OriginBoardInfo.Length; i++)
		{
			BoardInfo[i] = OriginBoardInfo[i];
		}
	}

	public bool CheckPieceSelect(int index, ETicTacToeBoardContent camp)
	{
		if (BoardInfo.Length > index && BoardInfo[index] == (int)camp)
		{
			return true;
		}
		return false;
	}

	public bool CheckPieceMove(int index, int oldIndex, ETicTacToeBoardContent camp)
	{
		if (BoardInfo[index] != (int)camp)
		{
			return false;
		}
		if (BoardInfo[oldIndex] != 0)
		{
			return false;
		}
		if (index != CenterIndexInternal && oldIndex != CenterIndexInternal && PrePoints[oldIndex] != index && NextPoints[oldIndex] != index)
		{
			return false;
		}
		return true;
	}

	public bool OnPieceMove(int index, int newIndex)
	{
		if (BoardInfo[newIndex] != 0)
		{
			return false;
		}
		int num = BoardInfo[index];
		BoardInfo[index] = 0;
		BoardInfo[newIndex] = num;
		if (!CheckGameOver(newIndex) && OnEndRound != null)
		{
			OnEndRound();
		}
		return true;
	}

	public bool CheckBoardValue(int index, ETicTacToeBoardContent value)
	{
		return BoardInfo[index] == (int)value;
	}

	public IReadOnlyList<int> GetNoneNeighbors(int selectIndex)
	{
		SelectNeighbors.Clear();
		if (selectIndex == CenterIndex)
		{
			int num = selectIndex % BoardLengthInternal;
			int num2 = selectIndex / BoardLengthInternal;
			for (int i = num2 - 1; i < num2 + 2; i++)
			{
				if (i < 0 || i >= BoardLengthInternal)
				{
					continue;
				}
				for (int j = num - 1; j < num + 2; j++)
				{
					if (j >= 0 && j < BoardLengthInternal)
					{
						int num3 = i * BoardLengthInternal + j;
						if (BoardInfo[num3] == 0)
						{
							SelectNeighbors.Add(num3);
						}
					}
				}
			}
		}
		else if (selectIndex > -1)
		{
			int num4 = selectIndex % BoardLengthInternal;
			int num5 = selectIndex / BoardLengthInternal;
			for (int k = num5 - 1; k < num5 + 2; k++)
			{
				if (k >= 0 && k < BoardLengthInternal)
				{
					int num6 = k * BoardLengthInternal + num4;
					if (BoardInfo[num6] == 0)
					{
						SelectNeighbors.Add(num6);
					}
				}
			}
			for (int l = num4 - 1; l < num4 + 2; l++)
			{
				if (l >= 0 && l < BoardLengthInternal)
				{
					int num7 = num5 * BoardLengthInternal + l;
					if (BoardInfo[num7] == 0)
					{
						SelectNeighbors.Add(num7);
					}
				}
			}
			if (BoardInfo[CenterIndexInternal] == 0 && !SelectNeighbors.Contains(CenterIndexInternal))
			{
				SelectNeighbors.Add(CenterIndexInternal);
			}
		}
		return SelectNeighbors;
	}

	public IReadOnlyList<int> GetNoneNeighborsWithCustomInfos(List<int> infos, int selectIndex)
	{
		List<int> list = new List<int>();
		if (selectIndex == CenterIndex)
		{
			int num = selectIndex % BoardLengthInternal;
			int num2 = selectIndex / BoardLengthInternal;
			for (int i = num2 - 1; i < num2 + 2; i++)
			{
				if (i < 0 || i >= BoardLengthInternal)
				{
					continue;
				}
				for (int j = num - 1; j < num + 2; j++)
				{
					if (j >= 0 && j < BoardLengthInternal)
					{
						int num3 = i * BoardLengthInternal + j;
						if (infos[num3] == 0)
						{
							list.Add(num3);
						}
					}
				}
			}
		}
		else if (selectIndex > -1)
		{
			int num4 = selectIndex % BoardLengthInternal;
			int num5 = selectIndex / BoardLengthInternal;
			for (int k = num5 - 1; k < num5 + 2; k++)
			{
				if (k >= 0 && k < BoardLengthInternal)
				{
					int num6 = k * BoardLengthInternal + num4;
					if (infos[num6] == 0)
					{
						list.Add(num6);
					}
				}
			}
			for (int l = num4 - 1; l < num4 + 2; l++)
			{
				if (l >= 0 && l < BoardLengthInternal)
				{
					int num7 = num5 * BoardLengthInternal + l;
					if (infos[num7] == 0)
					{
						list.Add(num7);
					}
				}
			}
			if (infos[CenterIndexInternal] == 0 && !list.Contains(CenterIndexInternal))
			{
				list.Add(CenterIndexInternal);
			}
		}
		return list;
	}

	public bool CheckGameOver(int startIndex)
	{
		int num = BoardInfo[startIndex];
		if (num == 0)
		{
			return false;
		}
		int num2 = CirclePoints.Length;
		int num3 = CirclePoints.Length / 2;
		if (startIndex != CenterIndexInternal)
		{
			int num4 = WinLineCountInternal - 1;
			int num5 = NextPoints[startIndex];
			while (num4-- > 0)
			{
				if (BoardInfo[num5] != num)
				{
					num4++;
					break;
				}
				num5 = NextPoints[num5];
			}
			int num6 = PrePoints[startIndex];
			while (num4-- > 0)
			{
				if (BoardInfo[num6] != num)
				{
					num4++;
					break;
				}
				num6 = PrePoints[num6];
			}
			if (num4 < 1)
			{
				if (OnGameOver != null)
				{
					OnGameOver((ETicTacToeBoardContent)num);
				}
				return true;
			}
			if (num == BoardInfo[CenterIndexInternal])
			{
				int num7 = Array.IndexOf(CirclePoints, startIndex);
				if (num7 > -1)
				{
					int num8 = (num7 + num3) % num2;
					if (num == BoardInfo[CirclePoints[num8]])
					{
						if (OnGameOver != null)
						{
							OnGameOver((ETicTacToeBoardContent)num);
						}
						return true;
					}
				}
			}
		}
		else
		{
			for (int i = 0; i < num3; i++)
			{
				int num9 = (i + num3) % num2;
				if (num == BoardInfo[CirclePoints[i]] && num == BoardInfo[CirclePoints[num9]])
				{
					if (OnGameOver != null)
					{
						OnGameOver((ETicTacToeBoardContent)num);
					}
					return true;
				}
			}
		}
		return false;
	}

	public void GetDebugBoardInfo(TArray<int> infos)
	{
		infos.Empty(true);
		int[] boardInfo = BoardInfo;
		foreach (int num in boardInfo)
		{
			infos.Add(num);
		}
	}
}
