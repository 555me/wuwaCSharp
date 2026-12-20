using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

public class ActivityGeographDefine : IStaticVariableResetter
{
	public class GeographMainViewOpenParam
	{
		public int SelectLevelId;
	}

	public class GeographResultViewOpenParam
	{
		public required int LevelId;

		public UTexture2D? PhotoTexture;

		public int PhotoSessionId;
	}

	public class GeographMapEntrancePanelParam
	{
		public required int LevelId;
	}

	public readonly struct GeographLevelSnapshot(int levelId, int chapter, EGeographDifficulty difficulty, EGeographLevelState state, EGeographRewardState rewardState, bool hasExplored, bool canTakeReward, bool hasUnlockRedDot, int bestScore, int guessCount)
	{
		public readonly int LevelId = levelId;

		public readonly int Chapter = chapter;

		public readonly EGeographDifficulty Difficulty = difficulty;

		public readonly EGeographLevelState State = state;

		public readonly EGeographRewardState RewardState = rewardState;

		public readonly bool HasExplored = hasExplored;

		public readonly bool CanTakeReward = canTakeReward;

		public readonly bool HasUnlockRedDot = hasUnlockRedDot;

		public readonly int BestScore = bestScore;

		public readonly int GuessCount = guessCount;
	}

	public const int FullScore = 100;

	public const int FirstUnlockReadCacheKey = 1;

	public const int CacheSlotStride = 10;

	private static Dictionary<int, string>? _centerNumSpriteResourceIds;

	private static Dictionary<int, string>? _gotNumSpriteResourceIds;

	private static Dictionary<int, string>? _togANumSpriteResourceIds;

	public const int MaxRecentGuessCount = 10;

	public const int MaxHintStage = 31;

	public const float AnswerRevealDuration = 1.2f;

	public const float OldestGuessAlpha = 0.25f;

	public const int DefaultBubbleFramePercent = 20;

	public const int BubbleFramePercentBase = 100;

	public const int GuessPointSubLayerOffset = -100;

	public const int HintMarkerSubLayerOffset = -2;

	public const int AnswerPointSubLayerOffset = -1;

	public const float CrosshairSnapTolerance = 2f;

	public const float HintFocusRange = 50f;

	public const int PhotoRectRatioBase = 10000;

	public const string RoleNameTextId = "RoleInfo_1109_Name";

	public const string MapDragTipTextId = "Geograph_Level_point";

	public const string HintLockedTipTextId = "Geograph_Level_Hint2";

	public const string SidebarRewardTitleTextId = "FirstPassReward";

	public const string MultiplayerBlockedTextId = "Geograph_Prohibit_Multi";

	public const string BgmEvent = "play_bgm_ui_4_0_diliqiandao_main";

	public const string AreaToMaskCodeTablePath = "/Game/Aki/Data/PathLine/FogLine/DT_AreaToMaskCode.DT_AreaToMaskCode";

	public const string SequenceSwitch = "Switch";

	public const string SequenceSwitch02 = "Switch02";

	public const string SequenceDiffSwitch = "DiffSwitch";

	public const string SequenceSimpSwitch = "SimpSwitch";

	public const string SequenceEventDiff = "Diff";

	public const string SequenceEventSimp = "Simp";

	public const string SequenceStart = "Start";

	public const string SequenceClose = "Close";

	public const string SequenceLoop = "Loop";

	public const string SequencePopupIn = "PopupIn";

	public const string SequencePopupOut = "PopupOut";

	public const string SequenceAimChecked = "Checked";

	public const string SequenceAimUnchecked = "Unchecked";

	public const string SequenceRedDotBlink = "AutoLoop";

	public const string SliderParameterName = "SliderX";

	public const string HorizonScaleXMaterialKeyword = "MI_HorizonScaleX";

	public const string HorizonScaleYMaterialKeyword = "MI_HorizonScaleY";

	public const string Ruler01DisplayName = "FX_Ruler01";

	public const string Ruler02DisplayName = "FX_Ruler02";

	public const float RulerCyclesAcrossMoveBox = 10f;

	public const string RecordingRedDotDisplayName = "UiItem_Commonhongdian_Prefab2";

	[StaticVariableRuleIgnore]
	public static readonly FColor NormalTitleColor;

	[StaticVariableRuleIgnore]
	public static readonly FColor HardTitleColor;

	public const EMarkType AnswerMarkType = EMarkType.GeographAnswer;

	public const float MapDefaultScale = 100f;

	[StaticVariableRuleIgnore]
	public static readonly EMarkType[] AnswerOnlyMarkTypes;

	public static int GetCacheKey(int levelId, EGeographCacheSlot slot)
	{
		return (int)(levelId * 10 + slot);
	}

	static ActivityGeographDefine()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		NormalTitleColor = FColor.FromHex("FFFFFFFF");
		HardTitleColor = FColor.FromHex("FCCE7BFF");
		AnswerOnlyMarkTypes = new EMarkType[1] { EMarkType.GeographAnswer };
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_centerNumSpriteResourceIds = new Dictionary<int, string>
		{
			[1] = "SP_PhotoActivityLevelCNum01",
			[2] = "SP_PhotoActivityLevelCNum02",
			[3] = "SP_PhotoActivityLevelCNum03",
			[4] = "SP_PhotoActivityLevelCNum04",
			[5] = "SP_PhotoActivityLevelCNum05",
			[6] = "SP_PhotoActivityLevelCNum06",
			[7] = "SP_PhotoActivityLevelCNum07"
		};
		_gotNumSpriteResourceIds = new Dictionary<int, string>
		{
			[1] = "SP_PhotoActivityLevelGotNum01",
			[2] = "SP_PhotoActivityLevelGotNum02",
			[3] = "SP_PhotoActivityLevelGotNum03",
			[4] = "SP_PhotoActivityLevelGotNum04",
			[5] = "SP_PhotoActivityLevelGotNum05",
			[6] = "SP_PhotoActivityLevelGotNum06",
			[7] = "SP_PhotoActivityLevelGotNum07"
		};
		_togANumSpriteResourceIds = new Dictionary<int, string>
		{
			[1] = "SP_PhotoActivityLevelTogANum01",
			[2] = "SP_PhotoActivityLevelTogANum02",
			[3] = "SP_PhotoActivityLevelTogANum03",
			[4] = "SP_PhotoActivityLevelTogANum04",
			[5] = "SP_PhotoActivityLevelTogANum05",
			[6] = "SP_PhotoActivityLevelTogANum06",
			[7] = "SP_PhotoActivityLevelTogANum07"
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_centerNumSpriteResourceIds = null;
		_gotNumSpriteResourceIds = null;
		_togANumSpriteResourceIds = null;
	}

	public static string GetCenterNumSpritePath(int chapter)
	{
		int key = Math.Clamp(chapter, 1, 7);
		return UiResourceConfig.Instance.GetResourcePath(_centerNumSpriteResourceIds[key]);
	}

	public static string GetGotNumSpritePath(int chapter)
	{
		int key = Math.Clamp(chapter, 1, 7);
		return UiResourceConfig.Instance.GetResourcePath(_gotNumSpriteResourceIds[key]);
	}

	public static string GetTogANumSpritePath(int chapter)
	{
		int key = Math.Clamp(chapter, 1, 7);
		return UiResourceConfig.Instance.GetResourcePath(_togANumSpriteResourceIds[key]);
	}
}
