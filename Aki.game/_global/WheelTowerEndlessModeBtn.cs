using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerEndlessModeBtn : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnButtonClick));
		BtnBindInfo = list2;
	}

	public void Refresh()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		WheelTowerData activityData = instance.ActivityData;
		int totalScore = activityData.GetTotalScore(isEndless: true);
		EScoreLevel totalScoreLevel = instance.GetTotalScoreLevel(totalScore, true);
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel);
		if (scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(1));
			UUITexture? texture = GetTexture(3);
			if (texture != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value.BgColor));
			}
		}
		bool flag = activityData.IsLevelUnlocked(endless: true);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(flag);
		}
		if (flag)
		{
			(int, int) bossProgress = instance.GetBossProgress(instance.GetMaxChallengeRound(true), true);
			MonsterInfoPreview lastBossInfo = instance.GetLastBossInfo(isEndless: true);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_Endless_CurProgress", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { lastBossInfo.Round, bossProgress.Item1, bossProgress.Item2 }));
		}
		NewTowerClimbingLevelRecord levelRecord = activityData.GetLevelRecord(isEndless: true);
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelRecord.LevelId);
		if (levelConfigById.HasValue)
		{
			NewTowerLevel value2 = levelConfigById.Value;
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value2.Cond);
			if (!string.IsNullOrEmpty(conditionGroupHintText))
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(6), conditionGroupHintText);
			}
		}
	}

	private void OnButtonClick()
	{
		WheelTowerModel.Instance.SetEndlessMode(endless: true);
		UiManager.Instance.OpenView(EUiViewName.WheelTowerModeDetailView);
	}
}
