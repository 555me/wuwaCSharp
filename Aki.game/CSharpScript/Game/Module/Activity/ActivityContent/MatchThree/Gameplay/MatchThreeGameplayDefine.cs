using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public static class MatchThreeGameplayDefine
{
	public const int ROWS = 7;

	public const int COLS = 8;

	public const float CELL_GAP_X = 5f;

	public const float CELL_GAP_Y = 3f;

	public const int CROSS_CLEAR_STEP_DELAY_MS = 55;

	public const int RESTART_CLEAN_WAVE_DELAY_MS = 20;

	public const string RESHUFFLE_TIPS_TEXT_ID = "MatchThree_ReshuffleTips";

	public const string AUDIO_MOVE_SUCCESS = "play_ui_match3game_game_move_success";

	public const string AUDIO_MOVE_FAIL = "play_ui_match3game_game_move_fail";

	public const string AUDIO_PLAY_GRADE_1 = "play_ui_match3game_game_playgrade_1";

	public const string AUDIO_PLAY_GRADE_2 = "play_ui_match3game_game_playgrade_2";

	public const string AUDIO_PLAY_GRADE_3 = "play_ui_match3game_game_playgrade_3";

	public const string AUDIO_PLAY_GRADE_4 = "play_ui_match3game_game_playgrade_4";

	public const string AUDIO_REFRESH = "play_ui_match3game_game_refresh";

	public const string AUDIO_BOOM_CROSS = "play_ui_match3game_game_boom_cross";

	public const string AUDIO_TILE_ADD = "play_ui_match3game_game_tile_add";

	public const float TRAIL_SPEED_PX_PER_SEC = 2500f;

	public const int TRAIL_LAUNCH_STEP_DELAY_MS = 40;

	public const int TRAIL_ARRIVE_STEP_DELAY_MS = 40;

	public const int ALLURE_ULTIMATE_RECOLOR_STEP_MS = 20;

	public const int COMPONENT_PARAM_BOMB_ROWS = 0;

	public const int COMPONENT_PARAM_BOMB_COLS = 1;

	public const int COMPONENT_PARAM_HEALTH_COUNT = 0;

	public const int COMPONENT_PARAM_CHAIN_LIVES = 0;

	public const int COMPONENT_PARAM_CHARGER_GAIN_ENERGY = 0;

	public const int COMPONENT_PARAM_HOURGLASS_GAIN_TURNS = 0;

	public const int CHAIN_SPREAD_DISTANCE = 3;

	public static readonly HashSet<EPieceType> NormalPieceTypes;

	public static readonly EMatchShape[] MatchShapePriority;

	static MatchThreeGameplayDefine()
	{
		NormalPieceTypes = new HashSet<EPieceType>
		{
			EPieceType.Red,
			EPieceType.Yellow,
			EPieceType.Blue,
			EPieceType.Green,
			EPieceType.Purple
		};
		MatchShapePriority = new EMatchShape[5]
		{
			EMatchShape.Line5,
			EMatchShape.L,
			EMatchShape.T,
			EMatchShape.Line4,
			EMatchShape.Line3
		};
	}

	public static (string PrefabId, string? Icon) GetPieceRes(EPieceType type)
	{
		return type switch
		{
			EPieceType.Ultimate => (PrefabId: EMatchThreeResourceId.TileUltimate.ToEnumString(), Icon: EMatchThreeResourceId.IconTileUltimate.ToEnumString()), 
			EPieceType.Hourglass => (PrefabId: EMatchThreeResourceId.TileHourglass.ToEnumString(), Icon: EMatchThreeResourceId.IconTileHourglass.ToEnumString()), 
			EPieceType.Charger => (PrefabId: EMatchThreeResourceId.TileCharger.ToEnumString(), Icon: EMatchThreeResourceId.IconTileCharger.ToEnumString()), 
			EPieceType.Ice => (PrefabId: EMatchThreeResourceId.TileIce.ToEnumString(), Icon: EMatchThreeResourceId.IconTileIce.ToEnumString()), 
			EPieceType.Red => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: EMatchThreeResourceId.IconTileRed.ToEnumString()), 
			EPieceType.Yellow => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: EMatchThreeResourceId.IconTileYellow.ToEnumString()), 
			EPieceType.Blue => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: EMatchThreeResourceId.IconTileBlue.ToEnumString()), 
			EPieceType.Green => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: EMatchThreeResourceId.IconTileGreen.ToEnumString()), 
			EPieceType.Purple => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: EMatchThreeResourceId.IconTilePurple.ToEnumString()), 
			_ => (PrefabId: EMatchThreeResourceId.TileNormal.ToEnumString(), Icon: null), 
		};
	}

	public static (EMatchThreeResourceId? PrefabId, EPieceViewComponent UiParent) GetComponentRes(EPieceComponentType type)
	{
		return type switch
		{
			EPieceComponentType.Bomb => (PrefabId: (EMatchThreeResourceId?)EMatchThreeResourceId.AdditionBomb, UiParent: EPieceViewComponent.PnlAdditionForward), 
			EPieceComponentType.CrossClear => (PrefabId: EMatchThreeResourceId.AdditionCrossClear, UiParent: EPieceViewComponent.PnlAdditionForward), 
			EPieceComponentType.Chain => (PrefabId: EMatchThreeResourceId.AdditionChain, UiParent: EPieceViewComponent.PnlAdditionBack), 
			_ => (PrefabId: null, UiParent: EPieceViewComponent.PnlAdditionForward), 
		};
	}

	public static bool IsSplashed(EPieceClearReason reason)
	{
		if (reason == EPieceClearReason.SplashedByBomb || reason == EPieceClearReason.SplashedByCross)
		{
			return true;
		}
		return false;
	}
}
