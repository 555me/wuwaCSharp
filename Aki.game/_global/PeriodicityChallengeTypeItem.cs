using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PeriodicityChallengeTypeItem : GridProxyAbstract<EDungeonType>
{
	private enum ENodeDefine
	{
		Toggle,
		DoubleTip,
		RedDotItem,
		Icon,
		TypeText,
		SubItemA,
		DoingItem,
		FinishItem,
		SubText,
		SubItemB,
		SubItemBText,
		SubItemBIconItem,
		TimeOutItem,
		SprIconR
	}

	private EDungeonType TypeId = EDungeonType.Mat;

	private Action<int, UUIExtendToggle>? ToggleFunc;

	private Func<int, bool>? OnCanToggleClicked;

	private UUIExtendToggle? Toggle;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		Toggle = GetExtendToggle(0);
		UUIExtendToggle? toggle = Toggle;
		if (toggle != null)
		{
			toggle.CanExecuteChange.Bind((Func<bool>)CanToggleExecuteChange);
		}
		GetItem(2).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		((UUIItem)GetText(10)).SetUIActive(false);
		GetItem(11).SetUIActive(false);
	}

	public void BindOnToggleFunc(Action<int, UUIExtendToggle> toggleFunc)
	{
		ToggleFunc = (int curId, UUIExtendToggle toggle) =>
		{
			toggleFunc(curId, toggle);
		};
	}

	public void BindCanToggleExecuteChange(Func<int, bool> toggle)
	{
		OnCanToggleClicked = toggle;
	}

	private bool CanToggleExecuteChange()
	{
		if (OnCanToggleClicked != null)
		{
			return OnCanToggleClicked((int)TypeId);
		}
		return true;
	}

	public override void Refresh(EDungeonType data, bool isSelected, int gridIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		TypeId = data;
		SecondaryGuideData value = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf((int)TypeId).Value;
		UUIText text = GetText(4);
		LguiUtil.Instance.SetLocalTextNew(text, value.Text);
		SetSpriteByPath(value.Icon, GetSprite(3), setSize: false);
		SetSpriteByPath(value.Icon, GetSprite(13), setSize: false);
		Toggle.SetToggleState((EToggleState)0, false, false, false);
		RefreshSubText();
		RefreshDoubleIcon();
	}

	public void RefreshSubText()
	{
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		bool flag = TypeId == EDungeonType.LordGym;
		GetItem(5).SetUIActive(!flag);
		GetItem(7).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		GetItem(12).SetUIActive(false);
		GetText(8).SetText("", true);
		if (flag)
		{
			AdventureGuideModel instance = AdventureGuideModel.Instance;
			GetItem(2).SetUIActive(instance.CheckRedDotSecondary(TypeId) || instance.CheckExtraRedDotSecondary(TypeId));
			return;
		}
		IPeriodicityChallengeTypeData periodicityChallengeTypeData = null;
		if (TypeId == EDungeonType.Tower)
		{
			periodicityChallengeTypeData = GetTowerData();
		}
		else if (TypeId == EDungeonType.ShipTower)
		{
			periodicityChallengeTypeData = GetShipTowerData();
		}
		else if (TypeId == EDungeonType.WeeklyRogue)
		{
			periodicityChallengeTypeData = GetWeeklyRougeData();
		}
		else if (TypeId == EDungeonType.WheelTower)
		{
			periodicityChallengeTypeData = GetWheelTowerData();
		}
		if (periodicityChallengeTypeData == null)
		{
			return;
		}
		GetItem(7).SetUIActive(periodicityChallengeTypeData.IsFinish);
		GetItem(2).SetUIActive(periodicityChallengeTypeData.RedPoint);
		GetText(8).SetText(periodicityChallengeTypeData.SubText, true);
		Nullable secondaryGuideDataConf = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf((int)TypeId);
		if (secondaryGuideDataConf.HasValue)
		{
			SecondaryGuideData value = secondaryGuideDataConf.Value;
			if (value.TimeOutDay > 0 && IsTimeOutType())
			{
				float leftTime = periodicityChallengeTypeData.LeftTime;
				value = secondaryGuideDataConf.Value;
				bool uIActive = leftTime <= (float)(value.TimeOutDay * TimeUtil.Instance.OneDaySeconds);
				GetItem(12).SetUIActive(uIActive);
			}
		}
	}

	private IPeriodicityChallengeTypeData? GetTowerData()
	{
		if (!FunctionModel.Instance.IsOpen(10055))
		{
			return null;
		}
		TowerModel instance = TowerModel.Instance;
		double num = (double)(int)MathUtils.Instance.LongToNumber(instance.TowerEndTime.Value) - TimeUtil.Instance.GetServerTime();
		int difficultyMaxStars = instance.GetDifficultyMaxStars(3);
		int difficultyAllStars = instance.GetDifficultyAllStars(3);
		float difficultyRewardProgress = instance.GetDifficultyRewardProgress(3);
		int maxDifficulty = TowerModel.Instance.GetMaxDifficulty();
		string newTowerDifficultTitle = TowerClimbConfig.Instance.GetNewTowerDifficultTitle(maxDifficulty);
		return new PeriodicityChallengeTypeData
		{
			LeftTime = ((num > 0.0) ? ((float)num) : 0f),
			CurrentNum = difficultyMaxStars,
			TotalNum = difficultyAllStars,
			IsFinish = (difficultyRewardProgress == 1f),
			RedPoint = AdventureGuideModel.Instance.GetPeriodicityRedDot(EPeriodicityChallengeType.TowerVariation, TowerModel.Instance.CurrentSeason),
			SubText = newTowerDifficultTitle
		};
	}

	private IPeriodicityChallengeTypeData? GetShipTowerData()
	{
		ActivityShipTowerData activityShipTowerData = ActivityShipTowerController.Instance?.Data;
		if (activityShipTowerData == null || !activityShipTowerData.IsUnLock())
		{
			return null;
		}
		ShipTowerModel instance = ShipTowerModel.Instance;
		var (num, num2) = instance.GetEndlessRewardProgressNumData();
		return new PeriodicityChallengeTypeData
		{
			LeftTime = (float)instance.GetRemainTime(),
			CurrentNum = num,
			TotalNum = num2,
			IsFinish = (num == num2 && num != 0),
			RedPoint = AdventureGuideModel.Instance.GetPeriodicityRedDot(EPeriodicityChallengeType.ShipTowerPeriodicity, ShipTowerModel.Instance.CurSeason),
			SubText = instance.GetCurrentStageSeasonName2()
		};
	}

	private IPeriodicityChallengeTypeData? GetWeeklyRougeData()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		WeeklyRogueData activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
		if (activityDataNew == null || !activityDataNew.IsUnLock())
		{
			return null;
		}
		int score = activityDataNew.Score;
		Nullable cycleConfig = activityDataNew.GetCycleConfig();
		int num;
		RogueWeeklyCycle valueOrDefault;
		if (!cycleConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = cycleConfig.GetValueOrDefault();
			num = valueOrDefault.MaxScore;
		}
		int totalNum = num;
		WeeklyRogueData weeklyRogueData = WeeklyRogueModel.Instance?.ActivityData;
		object obj;
		if (weeklyRogueData == null)
		{
			obj = null;
		}
		else
		{
			cycleConfig = weeklyRogueData.GetCycleConfig();
			if (!cycleConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = cycleConfig.GetValueOrDefault();
				obj = valueOrDefault.CycleName;
			}
		}
		if (obj == null)
		{
			obj = "";
		}
		string key = (string)obj;
		return new PeriodicityChallengeTypeData
		{
			LeftTime = (float)activityDataNew.GetCycleRemainTime(),
			CurrentNum = score,
			TotalNum = totalNum,
			IsFinish = activityDataNew.IsScoreRewardAllReceive(),
			RedPoint = AdventureGuideModel.Instance.GetPeriodicityRedDot(EPeriodicityChallengeType.WeeklyRogue, WeeklyRogueModel.Instance.CycleId),
			SubText = (TextConfig.Instance.GetMultiTextByKey(key) ?? "")
		};
	}

	private IPeriodicityChallengeTypeData? GetWheelTowerData()
	{
		WheelTowerData activityData = WheelTowerModel.Instance.ActivityData;
		if (activityData == null || !activityData.IsUnLock() || !activityData.IsInCycle())
		{
			return null;
		}
		string key = (activityData.IsLevelUnlocked(endless: true) ? "WheelTowerModeTitle_Endless" : "WheelTowerModeTitle_Normal");
		return new PeriodicityChallengeTypeData
		{
			LeftTime = (float)activityData.GetCycleRemainTime(),
			CurrentNum = 0,
			TotalNum = 0,
			IsFinish = activityData.GetExDataFinishShowStateExternal(),
			RedPoint = activityData.CheckFirstOpenPage(),
			SubText = (TextConfig.Instance.GetMultiTextByKey(key) ?? "")
		};
	}

	public void RefreshDoubleIcon()
	{
		ActivityDoubleRewardData adventureUpActivity = ActivityDoubleRewardController.Instance.GetAdventureUpActivity(TypeId);
		bool flag = ActivityRegressModel.Instance.IsHasDoubleDrop(TypeId);
		bool uIActive = (adventureUpActivity != null) | flag;
		GetItem(1).SetUIActive(uIActive);
	}

	private void OnToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunc((int)TypeId, Toggle);
		}
	}

	public override void OnSelected(bool bFireEvent)
	{
		if (bFireEvent)
		{
			SetSelectToggle((EToggleState)1);
		}
	}

	public void SetSelectToggle(EToggleState state = (EToggleState)1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, false, true, false);
		ToggleFunc((int)TypeId, Toggle);
	}

	public void OnlySetSelectToggle(EToggleState state = (EToggleState)1)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleStateForce(state, false, true, false);
	}

	public UUIExtendToggle? GetSelfToggle()
	{
		return GetExtendToggle(0);
	}

	public UUIItem? GetButtonItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
	}

	public bool IsTimeOutType()
	{
		if (TypeId != EDungeonType.Tower && TypeId != EDungeonType.ShipTower && TypeId != EDungeonType.WeeklyRogue)
		{
			return TypeId == EDungeonType.WheelTower;
		}
		return true;
	}
}
