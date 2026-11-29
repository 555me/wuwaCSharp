using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class GuessJokerDefine : IStaticVariableResetter
{
	public const int GUESS_JOKER_LUHESI_SKILL_ID = 151001;

	public const int GUESS_JOKER_JIABEI_SKILL_ID = 120801;

	public const int GUESS_JOKER_JINXI_SKILL_ID = 130401;

	public const int GUESS_JOKER_PLAYER_SKILL_ID = 100001;

	public const int GUESS_JOKER_JINXI_LEVEL_ID = 1010;

	public const int GUESS_JOKER_AI_CHECK_CARD_MAX_LENGTH = 3;

	public const int GUESS_JOKER_AI_CHECK_CARD_MIN_LENGTH = 1;

	public const int GUESS_JOKER_CARD_CHECK_ITEM_UP_OFFSET = 200;

	public const float GUESS_JOKER_CARD_DISABLE_ALPHA = 0.3f;

	public const int GUESS_JOKER_AI_BECHOOSE_CARD_EMOTION_COUNT = 2;

	public const float GUESS_JOKER_SKILL_PROGRESS_THRESHOLD = 0.3f;

	public const int GUESS_JOKER_START_CARD_SIZE = 1;

	public const int GUESS_JOKER_START_CARD_SCALE_RANGE = 0;

	public const int GUESS_JOKER_START_CARD_ROTATION = 0;

	public const int GUESS_JOKER_START_CARD_ROTATION_RANGE = 0;

	public const int GUESS_JOKER_CARD_AI_CARDS_COUNT_LIMIT = 3;

	public const int GUESS_JOKER_CARD_PLAYER_CARDS_COUNT_LIMIT_ADVANTAGE = 4;

	public const int GUESS_JOKER_CARD_AI_CARDS_COUNT_LIMIT_ADVANTAGE = 4;

	public const int GUESS_JOKER_CARD_SHOW_TIME = 1000;

	public const int GUESS_JOKER_CARD_SKILL_EXECUTE_TIME = 1500;

	public const int GUESS_JOKER_CARD_WIDTH = 240;

	private static Dictionary<EGuessJokerCardStateType, EGuessJokerCardStateType[]> GuessJokerCardStageTransitionMap;

	private static Dictionary<ECardPositionType, ICardPositionConfig> GuessJokerCardPositionConfig;

	static GuessJokerDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		Dictionary<EGuessJokerCardStateType, EGuessJokerCardStateType[]> dictionary = new Dictionary<EGuessJokerCardStateType, EGuessJokerCardStateType[]>();
		dictionary.Add(EGuessJokerCardStateType.None, new EGuessJokerCardStateType[1] { EGuessJokerCardStateType.GameStart });
		dictionary.Add(EGuessJokerCardStateType.GameStart, new EGuessJokerCardStateType[2]
		{
			EGuessJokerCardStateType.DealCards,
			EGuessJokerCardStateType.GameExit
		});
		dictionary.Add(EGuessJokerCardStateType.DealCards, new EGuessJokerCardStateType[2]
		{
			EGuessJokerCardStateType.FlipCoin,
			EGuessJokerCardStateType.GameExit
		});
		dictionary.Add(EGuessJokerCardStateType.FlipCoin, new EGuessJokerCardStateType[2]
		{
			EGuessJokerCardStateType.RoundPlay,
			EGuessJokerCardStateType.GameExit
		});
		dictionary.Add(EGuessJokerCardStateType.RoundPlay, new EGuessJokerCardStateType[2]
		{
			EGuessJokerCardStateType.SettleStage,
			EGuessJokerCardStateType.GameExit
		});
		dictionary.Add(EGuessJokerCardStateType.SettleStage, new EGuessJokerCardStateType[2]
		{
			EGuessJokerCardStateType.GameStart,
			EGuessJokerCardStateType.GameExit
		});
		dictionary.Add(EGuessJokerCardStateType.GameExit, Array.Empty<EGuessJokerCardStateType>());
		GuessJokerCardStageTransitionMap = dictionary;
		GuessJokerCardPositionConfig = new Dictionary<ECardPositionType, ICardPositionConfig>
		{
			{
				ECardPositionType.Middle,
				new CardPositionConfig
				{
					PositionRate = -18f,
					Spacing = 4f,
					Size = 0.8f
				}
			},
			{
				ECardPositionType.PlayerBeDrawCard,
				new CardPositionConfig
				{
					PositionRate = -37f,
					Spacing = -50f,
					Size = 0.75f
				}
			},
			{
				ECardPositionType.PlayerHand,
				new CardPositionConfig
				{
					PositionRate = -50f,
					Spacing = -50f,
					Size = 0.75f
				}
			},
			{
				ECardPositionType.PlayerPlay,
				new CardPositionConfig
				{
					PositionRate = -50f,
					Spacing = -50f,
					Size = 0.75f
				}
			},
			{
				ECardPositionType.PlayerInitial,
				new CardPositionConfig
				{
					PositionRate = -42f,
					Spacing = -50f,
					Size = 0.75f
				}
			},
			{
				ECardPositionType.AiHand,
				new CardPositionConfig
				{
					PositionRate = -12.5f,
					Spacing = 4f,
					Size = 0.42f,
					Alpha = 0.45f
				}
			},
			{
				ECardPositionType.AiBeDrawCard,
				new CardPositionConfig
				{
					PositionRate = -16f,
					Spacing = 8f,
					Size = 0.71f,
					Alpha = 1f
				}
			},
			{
				ECardPositionType.AiInitial,
				new CardPositionConfig
				{
					PositionRate = -12.5f,
					Spacing = 4f,
					Size = 0.42f,
					Alpha = 0.45f
				}
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		GuessJokerCardStageTransitionMap = null;
		GuessJokerCardPositionConfig = null;
	}

	public static IReadOnlyDictionary<EGuessJokerCardStateType, EGuessJokerCardStateType[]> GetGuessJokerCardStageTransitionMap()
	{
		return GuessJokerCardStageTransitionMap;
	}

	public static ICardPositionConfig GetCardPositionConfig(ECardPositionType cardPositionType)
	{
		ICardPositionConfig cardPositionConfig = GuessJokerCardPositionConfig[cardPositionType];
		return new CardPositionConfig
		{
			PositionRate = cardPositionConfig.PositionRate,
			Spacing = cardPositionConfig.Spacing,
			UpOffset = (cardPositionConfig.UpOffset ?? 70f),
			Size = (cardPositionConfig.Size ?? 1f),
			Alpha = (cardPositionConfig.Alpha ?? 1f)
		};
	}

	public static float CalculateCardScaleByIndex(int index, int totalCount)
	{
		if (totalCount <= 1)
		{
			return 1f;
		}
		bool flag = totalCount % 2 == 0;
		float num = (float)(totalCount - 1) / 2f;
		if (flag)
		{
			int num2 = (int)Math.Floor(num);
			int num3 = (int)Math.Ceiling(num);
			return 1f;
		}
		int num4 = (int)Math.Floor(num);
		Math.Abs(index - num4);
		return 1f;
	}

	public static float CalculateCardRotation(int index, int totalCount)
	{
		if (totalCount <= 1)
		{
			return 0f;
		}
		bool flag = totalCount % 2 == 0;
		float num = (float)(totalCount - 1) / 2f;
		if (flag)
		{
			int num2 = (int)Math.Floor(num);
			int num3 = (int)Math.Ceiling(num);
			return 0f;
		}
		int num4 = (int)Math.Floor(num);
		_ = index - num4;
		return 0f;
	}

	public static string GetPokerStateName(EPokerStateType state)
	{
		Dictionary<EPokerStateType, string> dictionary = new Dictionary<EPokerStateType, string>
		{
			{
				EPokerStateType.Idel,
				"Idle"
			},
			{
				EPokerStateType.BeChosenCardStrong,
				"BeChosenCardStrong"
			},
			{
				EPokerStateType.BeChosenCardWeak,
				"BeChosenCardWeak"
			},
			{
				EPokerStateType.BeDrawnCardHappy,
				"BeDrawnCardHappy"
			},
			{
				EPokerStateType.BeDrawnCardSad,
				"BeDrawnCardSad"
			},
			{
				EPokerStateType.DrawCardNormal,
				"DrawCardNormal"
			},
			{
				EPokerStateType.DrawCardThinking,
				"DrawCardThinking"
			},
			{
				EPokerStateType.GetCardHappy,
				"GetCardHappy"
			},
			{
				EPokerStateType.GetCardSad,
				"GetCardSad"
			},
			{
				EPokerStateType.Win,
				"Win"
			},
			{
				EPokerStateType.Lose,
				"Lose"
			},
			{
				EPokerStateType.IdelPerformance,
				"IdelPerformance"
			},
			{
				EPokerStateType.EPokerStateType_MAX,
				"Unknown"
			}
		};
		if (!dictionary.TryGetValue(state, out var value))
		{
			return dictionary[EPokerStateType.EPokerStateType_MAX];
		}
		return value;
	}

	public static string GetPokerIdleStateName(EPokerIdleState state)
	{
		Dictionary<EPokerIdleState, string> dictionary = new Dictionary<EPokerIdleState, string>
		{
			{
				EPokerIdleState.Normal,
				"Idle_Normal"
			},
			{
				EPokerIdleState.Disadvantage,
				"Idle_Disadvantage"
			},
			{
				EPokerIdleState.Advantage,
				"Idle_Advantage"
			},
			{
				EPokerIdleState.EPokerIdleState_MAX,
				"Idle_Unknown"
			}
		};
		if (!dictionary.TryGetValue(state, out var value))
		{
			return dictionary[EPokerIdleState.EPokerIdleState_MAX];
		}
		return value;
	}
}
