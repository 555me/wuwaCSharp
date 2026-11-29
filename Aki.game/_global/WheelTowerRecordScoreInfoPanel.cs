using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerRecordScoreInfoPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public void Refresh()
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		int selectedRound = instance.SelectedRound;
		bool endlessMode = instance.EndlessMode;
		UUIText? text = GetText(1);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(endlessMode);
		}
		MonsterInfoPreview bossInfoByRound = instance.GetBossInfoByRound(selectedRound);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_BossProgress_Endless", new _003C_003Ez__ReadOnlySingleElementList<object>(bossInfoByRound.Round));
		int roundScore = instance.GetRoundScore(selectedRound);
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			text2.SetText($"+{roundScore}", true);
		}
		(int, int) bossProgress = instance.GetBossProgress(selectedRound);
		int item = bossProgress.Item1;
		int item2 = bossProgress.Item2;
		UUIText? text3 = GetText(2);
		if (text3 != null)
		{
			text3.SetText($"{item}/{item2}", true);
		}
	}
}
