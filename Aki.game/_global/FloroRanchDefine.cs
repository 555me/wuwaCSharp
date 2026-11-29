using System;
using System.Collections.Generic;

public class FloroRanchDefine : IStaticVariableResetter
{
	public const float FLORO_RANCH_REWARD_POPUP_TIME = 500f;

	public const float FLORO_RANCH_REWARD_POPUP_STAY_TIME = 500f;

	public const float FLORO_RANCH_REWARD_POPUP_STAY_TIME_2 = 1000f;

	public const float FLORO_RANCH_REWARD_POPUP_STAY_TIME_3 = 2000f;

	public const float FLORO_RANCH_REWARD_POPUP_STAY_TIME_4 = 2000f;

	public const float FLORO_RANCH_REWARD_COIN_BEZIER_TIME = 500f;

	public const float FLORO_RANCH_REWARD_COIN_BEZIER_TIME_2 = 800f;

	public const float FLORO_RANCH_REWARD_COIN_BEZIER_TIME_3 = 1200f;

	public const float FLORO_RANCH_REWARD_COIN_BEZIER_TIME_4 = 12000f;

	public const float FLORO_RANCH_REWARD_COIN_BEZIER_WAIT_TIME = 20f;

	public const float FLORO_RANCH_CHAT_PANEL_HIDE_DELAY = 3000f;

	public const float FLORO_RANCH_GAME_PLAY_SPINE_SCALE = 0.53f;

	public const float FLORO_RANCH_OTHER_VIEW_SPINE_SCALE = 0.96f;

	public const float FLORO_RANCH_WEEKLY_SPINE_SCALE_FACTOR = 0.255f;

	public const float FLORO_RANCH_REWARD_POPUP_WAIT_TIME = 200f;

	public const float FLORO_RANCH_REWARD_POPUP_WAIT_TIME_2 = 500f;

	public const float FLORO_RANCH_REWARD_POPUP_WAIT_TIME_3 = 1000f;

	public const float FLORO_RANCH_REWARD_POPUP_WAIT_TIME_4 = 1000f;

	public static Vector FloroRanchPopupRewardOffset;

	public static Vector FloroRanchRewardPopUpSpeed;

	public const float FLORO_RANCH_BEZIER_FACTOR = 0.5f;

	public const float FLORO_RANCH_BEZIER_CENTER_FACTOR = 0.5f;

	public static Vector FloroRanchRewardRightDirection;

	public static Vector FloroRanchRewardLeftDirection;

	public const float FLORO_RANCH_CARD_SHOW_ANIM_WAIT_TIME = 200f;

	public const float FLORO_RANCH_CARD_HIDE_ANIM_WAIT_TIME = 200f;

	public const float FLORO_RANCH_CARD_NORAML_WAIT_ANIM_TIME = 200f;

	public const float FLORO_RANCH_CARD_MOVE_TIME = 500f;

	public const float FLORO_RANCH_CARD_EAT_TIME = 1000f;

	public const float FLORO_RANCH_CARD_BE_EAT_TIME = 1000f;

	public const float FLORO_RANCH_CARD_SACRIFICE_TIME = 1250f;

	public const float FLORO_RANCH_CARD_FUSION_HIDE_TIME = 1000f;

	public const float FLORO_RANCH_CARD_FUSION_SHOW_TIME = 1000f;

	public const float FLORO_RANCH_CARD_EVOLVE_UP_TIME = 1000f;

	public const int FLORO_RANCH_CARD_ITEM_MAX_HIERACHY = 99;

	public const float FLORO_RANCH_DAY_START_TASK_WAIT_TIME = 1000f;

	public const float FLORO_RANCH_DAY_ACTION_WAIT_TIME = 1000f;

	public const float FLORO_RANCH_DAY_WAGE_TASK_WAIT_TIME = 2500f;

	public const float FLORO_RANCH_DAY_WAGE_TASK_WAIT_TIME_2 = 3500f;

	public const float FLORO_RANCH_DAY_WAGE_TASK_WAIT_TIME_3 = 5000f;

	public const float FLORO_RANCH_DAY_WAGE_TASK_WAIT_TIME_4 = 15000f;

	public const int FLORO_RANCH_TERRAIN_ITEM_COUNT = 20;

	public const int FLORO_RANCH_TERRAIN_TIP_HEIGHT_HIGHER = 380;

	public const int FLORO_RANCH_TERRAIN_TIP_HEIGHT_SHORT = 240;

	public const float FLORO_RANCH_CARD_ITEM_ANIM_GAP_TIME = 50f;

	public const float FLORO_RANCH_TOY_SKILL_ANIM_WAIT_TIME = 200f;

	public const float FLORO_RANCH_TOY_LEVELUP_PLAY_RATE_DEFAULT = 1f;

	public const float FLORO_RANCH_TOY_LEVELUP_PLAY_RATE_MID = 1f;

	public const float FLORO_RANCH_TOY_LEVELUP_PLAY_RATE_HIGH = 1f;

	public const float FLORO_RANCH_TOY_LEVELUP_PLAY_RATE_MAX = 1f;

	public const int FLORO_RANCH_POPUP_REWARD_YELLOW_COIN_COUNT = 100;

	public const int FLORO_RANCH_POPUP_REWARD_RED_COIN_COUNT = 1000;

	public const int FLORO_RANCH_GAME_PLAY_HELP_ID = 354;

	public const int FLORO_RANCH_WEEKLY_GAME_PLAY_HELP_ID = 629;

	public const int FLORO_RANCH_HELP_ID = 347;

	public const float FLORO_RANCH_CARD_OFFSET_Z = 40f;

	public const int FLORO_RANCH_DEFAULT_SPEED = 1;

	public const int FLORO_RANCH_MID_SPEED = 3;

	public const int FLORO_RANCH_HIGH_SPEED = 5;

	public const int FLORO_RANCH_MAX_SPEED = 50;

	public const int FLORO_RANCH_SKIP_SPEED = 99;

	public static List<int> FloroRanchSpeedList;

	public static List<int> FloroRanchEndlessSpeedList;

	public static Dictionary<int, ISpeedTime> FloroRanchSpeedTimeMap;

	public const string FLORO_RANCH_DEBUG_INFO_ITEM_PATH = "/Game/Aki/UI/UIResources/UiActivity/Prefabs/Activity25/Pasture/UiItem_FloroRanchEntityInfo.UiItem_FloroRanchEntityInfo";

	public static Dictionary<EFloroRanchStageStateType, List<EFloroRanchStageStateType>> FloroRanchStageTransitionMap;

	public static Dictionary<EFloroRanchDifficulty, string> FloroRanchDifficultyTextId;

	public static Dictionary<int, int> EntityTypePriority;

	static FloroRanchDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		FloroRanchPopupRewardOffset = Vector.Create(0.0, 0.0, 100.0);
		FloroRanchRewardPopUpSpeed = Vector.Create(100.0, 100.0, 0.0);
		FloroRanchRewardRightDirection = Vector.Create(0.0, 1.0, 0.0);
		FloroRanchRewardLeftDirection = Vector.Create(0.0, -1.0, 0.0);
		FloroRanchSpeedList = new List<int> { 1, 3, 5 };
		FloroRanchEndlessSpeedList = new List<int> { 1, 3, 5, 50 };
		FloroRanchSpeedTimeMap = new Dictionary<int, ISpeedTime>
		{
			{
				1,
				new SpeedTime
				{
					PopupRewardStayTime = 500f,
					PopupRewardWaitTime = 200f,
					BezierCurveTime = 500f,
					WageSettleWaitTime = 2500f,
					ToyLevelUpPlayRate = 1f
				}
			},
			{
				3,
				new SpeedTime
				{
					PopupRewardStayTime = 1000f,
					PopupRewardWaitTime = 500f,
					BezierCurveTime = 800f,
					WageSettleWaitTime = 3500f,
					ToyLevelUpPlayRate = 1f
				}
			},
			{
				5,
				new SpeedTime
				{
					PopupRewardStayTime = 2000f,
					PopupRewardWaitTime = 1000f,
					BezierCurveTime = 1200f,
					WageSettleWaitTime = 5000f,
					ToyLevelUpPlayRate = 1f
				}
			},
			{
				50,
				new SpeedTime
				{
					PopupRewardStayTime = 2000f,
					PopupRewardWaitTime = 1000f,
					BezierCurveTime = 12000f,
					WageSettleWaitTime = 15000f,
					ToyLevelUpPlayRate = 1f
				}
			}
		};
		FloroRanchStageTransitionMap = new Dictionary<EFloroRanchStageStateType, List<EFloroRanchStageStateType>>
		{
			{
				EFloroRanchStageStateType.None,
				new List<EFloroRanchStageStateType> { EFloroRanchStageStateType.GameStart }
			},
			{
				EFloroRanchStageStateType.GameStart,
				new List<EFloroRanchStageStateType>
				{
					EFloroRanchStageStateType.DailyInStage,
					EFloroRanchStageStateType.StageSuccess,
					EFloroRanchStageStateType.GameExit
				}
			},
			{
				EFloroRanchStageStateType.DailyInStage,
				new List<EFloroRanchStageStateType>
				{
					EFloroRanchStageStateType.StageFail,
					EFloroRanchStageStateType.StageSuccess,
					EFloroRanchStageStateType.GameExit
				}
			},
			{
				EFloroRanchStageStateType.StageFail,
				new List<EFloroRanchStageStateType> { EFloroRanchStageStateType.GameExit }
			},
			{
				EFloroRanchStageStateType.StageSuccess,
				new List<EFloroRanchStageStateType>
				{
					EFloroRanchStageStateType.DailyInStage,
					EFloroRanchStageStateType.GameExit
				}
			},
			{
				EFloroRanchStageStateType.GameExit,
				new List<EFloroRanchStageStateType>()
			}
		};
		FloroRanchDifficultyTextId = new Dictionary<EFloroRanchDifficulty, string>
		{
			{
				EFloroRanchDifficulty.Easy,
				"Farm_Difficulty1"
			},
			{
				EFloroRanchDifficulty.Middle,
				"Farm_Difficulty2"
			},
			{
				EFloroRanchDifficulty.Difficult,
				"Farm_Difficulty3"
			}
		};
		EntityTypePriority = new Dictionary<int, int>
		{
			{ 1, 1 },
			{ 2, 2 },
			{ 0, 3 }
		};
	}

	public static void ResetStaticDefaultValue()
	{
		FloroRanchPopupRewardOffset = null;
		FloroRanchRewardPopUpSpeed = null;
		FloroRanchRewardRightDirection = null;
		FloroRanchRewardLeftDirection = null;
		FloroRanchSpeedList = null;
		FloroRanchEndlessSpeedList = null;
		FloroRanchSpeedTimeMap = null;
		FloroRanchStageTransitionMap = null;
		FloroRanchDifficultyTextId = null;
		EntityTypePriority = null;
	}
}
