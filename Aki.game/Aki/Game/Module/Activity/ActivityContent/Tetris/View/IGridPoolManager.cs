using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public interface IGridPoolManager
{
	(TetrisGridPanel Grid, bool IsNew) GetGrid(UUIItem poolContainer);

	void ReturnGrid(TetrisGridPanel grid);
}
