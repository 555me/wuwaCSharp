using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerNormalModeBtn : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		WheelTowerModel instance = WheelTowerModel.Instance;
		int totalScore = instance.ActivityData.GetTotalScore(isEndless: false);
		EScoreLevel totalScoreLevel = instance.GetTotalScoreLevel(totalScore, false);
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
			(int, int) bossProgress = instance.GetBossProgress(instance.GetMaxChallengeRound(false), false);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTowerNormalFinishedNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { bossProgress.Item1, bossProgress.Item2 }));
		}
	}

	private void OnButtonClick()
	{
		WheelTowerModel.Instance.SetEndlessMode(endless: false);
		UiManager.Instance.OpenView(EUiViewName.WheelTowerModeDetailView);
	}
}
