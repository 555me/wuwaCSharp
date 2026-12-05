namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisBoardData
{
	public TetrisCellData[,] Cells { get; } = new TetrisCellData[8, 8];

	public void Reset()
	{
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Cells[i, j].Reset();
			}
		}
	}

	public bool[,] GetBoardOccupancy()
	{
		bool[,] array = new bool[8, 8];
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				array[i, j] = Cells[i, j].IsOccupied;
			}
		}
		return array;
	}

	public TetrisCellData[,] CloneCells()
	{
		TetrisCellData[,] array = new TetrisCellData[8, 8];
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				array[i, j] = Cells[i, j].Clone();
			}
		}
		return array;
	}

	public void RestoreFromSnapshot(TetrisCellData[,] snapshot)
	{
		for (int i = 0; i < 8; i++)
		{
			for (int j = 0; j < 8; j++)
			{
				Cells[i, j].Assign(snapshot[i, j]);
			}
		}
	}
}
