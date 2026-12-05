using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonMowingPanelItem : UiPanelBase
{
	private enum EChildType
	{
		LeftButton,
		LeftRedDotItem,
		RightButton,
		RightRedDotItem,
		ProgressText,
		LeftItem,
		ScoreItem
	}

	private InstanceDungeonMowingPanelItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnLeftClick));
		num++;
		span2[num] = (2, new Action(OnRightClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotMowingRiskBuffAll, GetItem(1));
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotMowingRiskReward, GetItem(3));
		if (Data != null)
		{
			RefreshItem();
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindRedDot(ERedDotName.RedDotMowingRiskBuffAll);
		RedDotController.Instance.UnBindRedDot(ERedDotName.RedDotMowingRiskReward);
	}

	public void RefreshItemByData(InstanceDungeonMowingPanelItemData data)
	{
		Data = data;
		if (!InAsyncLoading())
		{
			RefreshItem();
		}
	}

	public void RefreshItem()
	{
		if (Data != null)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(Data.ScoreItemActive);
			}
			if (Data.ScoreItemActive && !string.IsNullOrEmpty(Data.ScoreText))
			{
				GetText(4).SetText(Data.ScoreText, true);
			}
		}
	}

	private void OnLeftClick()
	{
		Data?.LeftBtnClickCallBack?.Invoke();
	}

	private void OnRightClick()
	{
		Data?.RightBtnClickCallBack?.Invoke();
	}
}
