using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseEntryBtnItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int BtnSelf = 0;

		public const int TextTitle = 1;

		public const int TextScoreLabel = 2;

		public const int ArtTextScore = 3;

		public const int TextLevelLabel = 4;

		public const int TextLevelProgress = 5;

		public const int ItemRedDot = 6;

		public const int TextLockTips = 7;

		public const int ItemUnlockPanel = 8;

		public const int ItemLockPanel = 9;

		public const int ItemLevelInfo = 10;
	}

	public readonly ETrapDefenseLevelType Mode;

	public TrapDefenseEntryBtnItem(ETrapDefenseLevelType mode)
	{
		Mode = mode;
	}

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIArtText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		BindRedDot();
		RefreshByMode();
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.TrapDefenseMainLevel);
		RedDotController.Instance.UnBindRedDot(ERedDotName.TrapDefenseRougeLevel);
	}

	public void RefreshUnlockTimer()
	{
		if (!TrapDefenseModel.Instance.RougeModeData.ModeIsOpen())
		{
			double unlockRemainTime = TrapDefenseModel.Instance.RougeModeData.GetUnlockRemainTime();
			string item = TimeUtil.Instance.GetRemainTimeDataFormat3(unlockRemainTime).CountDownText ?? "";
			LguiUtil.Instance.SetLocalTextNew(GetText(7), ETrapDefenseTextKey.RogueUnlockCountDown.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		}
	}

	public void RefreshByMode()
	{
		if (Mode == ETrapDefenseLevelType.Mainline)
		{
			RefreshLevelMode();
		}
		else if (Mode == ETrapDefenseLevelType.RougeNormal)
		{
			RefreshRogueMode();
		}
	}

	private void RefreshLevelMode()
	{
		var (value, value2) = TrapDefenseModel.Instance.LevelModeData.GetModeStarProgress();
		GetArtText(3).SetText($"{value}/{value2}");
		TrapDefenseLevelData nextChallengeData = TrapDefenseModel.Instance.LevelModeData.GetNextChallengeData();
		if (nextChallengeData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), nextChallengeData.Config.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), nextChallengeData.GetDifficultyUiInfo().NameKey.ToString());
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "");
			GetText(5).SetText("", true);
		}
	}

	private void RefreshRogueMode()
	{
		bool flag = TrapDefenseModel.Instance.RougeModeData.ModeIsOpen();
		((UUIItem)GetText(2)).SetUIActive(flag);
		var (value, value2) = TrapDefenseModel.Instance.RougeModeData.GetModeStarProgress();
		GetArtText(3).SetText($"{value}/{value2}");
		int endlessPassedMaxWaveTimes = TrapDefenseModel.Instance.RougeModeData.GetEndlessPassedMaxWaveTimes();
		((UUIItem)GetText(4)).SetUIActive(endlessPassedMaxWaveTimes > 0);
		((UUIItem)GetText(5)).SetUIActive(endlessPassedMaxWaveTimes > 0);
		if (endlessPassedMaxWaveTimes > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), ETrapDefenseTextKey.EndlessRogueBestRecord.ToString());
			LguiUtil.Instance.SetLocalTextNew(GetText(5), ETrapDefenseTextKey.EndlessRogueBestWaves.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(endlessPassedMaxWaveTimes));
		}
		bool flag2 = TrapDefenseModel.Instance.RougeModeData.CanEnterRougeMode();
		GetItem(8).SetUIActive(flag & flag2);
		GetItem(9).SetUIActive(!flag || !flag2);
		RefreshUnlockTimer();
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), ETrapDefenseTextKey.RogueUnlockTimeLimit.ToString());
		}
		else if (!flag2 && TrapDefenseModel.Instance.RougeModeData.GetUnlockRemainTime() <= 0.0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), ETrapDefenseTextKey.RogueUnlockStageLimit.ToString());
		}
	}

	private void BindRedDot()
	{
		UUIItem item = GetItem(6);
		if (Mode == ETrapDefenseLevelType.Mainline)
		{
			RedDotController.Instance.BindRedDot(ERedDotName.TrapDefenseMainLevel, item);
		}
		else
		{
			RedDotController.Instance.BindRedDot(ERedDotName.TrapDefenseRougeModeOpen, item);
		}
	}

	private void OnBtnClick()
	{
		if (Mode == ETrapDefenseLevelType.Mainline)
		{
			TrapDefenseLevelData nextChallengeData = TrapDefenseModel.Instance.LevelModeData.GetNextChallengeData();
			TrapDefenseModel instance = TrapDefenseModel.Instance;
			int? id = nextChallengeData?.Id;
			ETrapDefenseDifficultyLevel? difficulty;
			if (nextChallengeData != null)
			{
				_ = nextChallengeData.Config.Difficulty;
				difficulty = (ETrapDefenseDifficultyLevel)((nextChallengeData != null) ? new int?(nextChallengeData.Config.Difficulty) : ((int?)null)).Value;
			}
			else
			{
				difficulty = null;
			}
			instance.OpenViewMainLevelMode(id, difficulty);
		}
		else
		{
			TrapDefenseModel.Instance.OpenViewRougeLevelMode();
		}
	}
}
