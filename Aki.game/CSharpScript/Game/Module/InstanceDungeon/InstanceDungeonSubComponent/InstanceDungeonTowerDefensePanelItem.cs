using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonSubComponent;

public class InstanceDungeonTowerDefensePanelItem : UiPanelBase
{
	private enum EChildType
	{
		BtnScoreReward,
		TxtScore,
		ScoreRedDot,
		TxtDesc
	}

	private IInstanceDungeonTowerDefensePanelItem? ItemDataHandle;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnScoreReward));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (ItemDataHandle != null && ItemDataHandle.HaveRefresh)
		{
			RefreshItem();
		}
	}

	public void RefreshItem()
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new IInstanceDungeonTowerDefensePanelItem
			{
				HaveRefresh = true
			};
			return;
		}
		GetItem(2).SetUIActive(TowerDefenseController.Instance.CheckHasReward());
		string text = TowerDefenseController.Instance.BuildTotalScoreContent();
		GetText(1).SetText(text ?? "", true);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "TowerDefence_PintDesc");
	}

	private void OnClickBtnScoreReward()
	{
		IActivityRewardViewData param = TowerDefenseController.Instance.BuildPreviewRewardData();
		UiManager.Instance.OpenView(EUiViewName.ActivityRewardPopUpView, param, (bool success, int viewId) =>
		{
			if (success && UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonEntranceView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.InstanceDungeonEntranceView)?.AddChildViewById(viewId);
			}
		});
	}
}
