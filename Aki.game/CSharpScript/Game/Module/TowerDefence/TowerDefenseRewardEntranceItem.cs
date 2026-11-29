using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRewardEntranceItem : UiPanelBase
{
	private class ERewardEntranceComponent
	{
		public const int RewardBtn = 0;

		public const int ProgressSpr = 1;

		public const int TitleTxt = 2;

		public const int ProgressTxt = 3;

		public const int RedDotItem = 4;
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnReward));
		BtnBindInfo = list2;
	}

	public void RefreshItem()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(TowerDefenseController.Instance.CheckHasReward());
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "TowerDefence_PintDesc");
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText(TowerDefenseController.Instance.BuildTotalScoreContent(), true);
		}
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			sprite.SetFillAmount((float)TowerDefenseController.Instance.GetTotalScoreProgress());
		}
	}

	private void OnClickBtnReward()
	{
		TowerDefenseController.Instance.HandleOnClickReward();
	}
}
