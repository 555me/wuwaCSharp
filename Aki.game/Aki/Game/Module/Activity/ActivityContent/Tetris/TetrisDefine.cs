using System.Collections.Generic;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris;

public class TetrisDefine
{
	public const int BOARD_ROWS = 8;

	public const int BOARD_COLS = 8;

	public const int GRID_SIZE = 5;

	public const int GRID_CENTER = 2;

	public const int MAX_BLOCK_NUM = 4;

	public const string DONE_TEXT = "Tetristext_03";

	public const string OPEN_TEXT = "Tetristext_04";

	public const string LOCK_TEXT = "Tetristext_05";

	public const string PREVLOCK_TEXT = "Tetristext_12";

	public const int TETRIS_REDPOINT_KEY = 10001;

	public const int TETRIS_CELL_START_TIME = 50;

	public const int TETRIS_CELL_REMOVE_DELAY = 25;

	public const int BOMB_SCORE_PER_CELL = 25;

	public const string COMPLETE_COLOR_0 = "5c89a0";

	public const string OPEN_COLOR_0 = "9277fc";

	public const string LOCK_COLOR_0 = "4c4c4c";

	public const string COMPLETE_COLOR_1 = "7bffad";

	public const string OPEN_COLOR_1 = "ebd4ff";

	public const string LOCK_COLOR_1 = "8f8f8e";

	public const string LOSE_EFX = "play_ui_cube_efx_stone";

	public const string GREAT_EFX = "play_ui_cube_efx_match_level2";

	public const string NORMAL_EFX = "play_ui_cube_efx_match_level1";

	public const string TETRIS_CELL_START_EFX = "play_ui_cube_efx_up";

	public const string ROTATE_EFX = "play_ui_cube_spin_click";

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<string, (EGemType Gem, int Color)> configMap = new Dictionary<string, (EGemType, int)>
	{
		{
			"O",
			(EGemType.Orange, 1)
		},
		{
			"B",
			(EGemType.Blue, 2)
		},
		{
			"G",
			(EGemType.Green, 3)
		},
		{
			"P",
			(EGemType.Purple, 4)
		},
		{
			"Y",
			(EGemType.Yellow, 5)
		},
		{
			"R",
			(EGemType.Red, 6)
		}
	};
}
