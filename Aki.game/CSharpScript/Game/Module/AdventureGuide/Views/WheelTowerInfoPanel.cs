using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class WheelTowerInfoPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh(bool isEndless)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		int totalScore = instance.ActivityData.GetTotalScore(isEndless);
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(totalScore.ToString(), true);
		}
		EScoreLevel totalScoreLevel = instance.GetTotalScoreLevel(totalScore, isEndless);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(totalScoreLevel > EScoreLevel.None);
		}
		Nullable scoreLevelConfigById = WheelTowerConfig.Instance.GetScoreLevelConfigById((int)totalScoreLevel);
		if (totalScoreLevel > EScoreLevel.None && scoreLevelConfigById.HasValue)
		{
			NewTowerScoreLevel value = scoreLevelConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				value = scoreLevelConfigById.Value;
				((UUIItem)texture).SetColor(FColor.FromHex(value.BgColor));
			}
		}
		bool flag = instance.ActivityData.IsLevelUnlocked(endless: true);
		if (isEndless && !flag)
		{
			UUIText? text2 = GetText(3);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "WheelTower_Endless_NoRecord");
			return;
		}
		(int, int) bossProgress = instance.GetBossProgress(instance.GetMaxChallengeRound(isEndless), isEndless);
		UUIText? text3 = GetText(5);
		if (text3 != null)
		{
			text3.SetText($"({bossProgress.Item1}/{bossProgress.Item2})", true);
		}
		UUIText? text4 = GetText(3);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(isEndless);
		}
		if (isEndless)
		{
			MonsterInfoPreview lastBossInfo = instance.GetLastBossInfo(isEndless: true);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTowerEndlessFinishedNum", new _003C_003Ez__ReadOnlySingleElementList<object>(lastBossInfo.Round));
		}
	}
}
