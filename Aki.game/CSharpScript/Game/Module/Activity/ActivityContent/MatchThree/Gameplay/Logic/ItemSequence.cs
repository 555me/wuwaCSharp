using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public struct ItemSequence
{
	public int HStartRow;

	public int HStartCol;

	public int HLen;

	public int VStartRow;

	public int VStartCol;

	public int VLen;

	public EMatchShape Shape;

	public EPieceType Type;

	public int CenterRow;

	public int CenterCol;

	public int Score;

	public int Charge;

	public int CellCount
	{
		get
		{
			int num = HLen + VLen;
			if (HLen > 0 && VLen > 0)
			{
				num--;
			}
			return num;
		}
	}

	public void ForEachCell(Action<int, int> action)
	{
		for (int i = 0; i < HLen; i++)
		{
			action(HStartRow, HStartCol + i);
		}
		for (int j = 0; j < VLen; j++)
		{
			int num = VStartRow + j;
			if (HLen <= 0 || num != HStartRow || VStartCol < HStartCol || VStartCol >= HStartCol + HLen)
			{
				action(num, VStartCol);
			}
		}
	}

	public bool Covers(int row, int col)
	{
		if (HLen > 0 && row == HStartRow && col >= HStartCol && col < HStartCol + HLen)
		{
			return true;
		}
		if (VLen > 0 && col == VStartCol && row >= VStartRow && row < VStartRow + VLen)
		{
			return true;
		}
		return false;
	}
}
