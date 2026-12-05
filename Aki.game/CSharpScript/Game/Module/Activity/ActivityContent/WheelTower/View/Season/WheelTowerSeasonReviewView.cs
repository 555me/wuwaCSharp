using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonReviewView : UiViewBase
{
	private GenericLayout<WheelTowerSeasonMedalItem, IWheelTowerMedalItemData>? MedalLayout;

	private GenericLayout<WheelTowerStageMedalItem, IWheelTowerMedalItemData>? ScoreLayout;

	public WheelTowerSeasonReviewView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action(OnConfirmBtnClick));
		num++;
		span2[num] = (8, new Action(OnShareBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		string item = $"S{GetSeasonId()}";
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "NewTower_medalreview", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "NewTower_SeasonMedal", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		LguiUtil.Instance.SetLocalTextNew(GetText(4), "NewTower_Endlessmodereview", new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		MedalLayout = new GenericLayout<WheelTowerSeasonMedalItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)GetHorizontalLayout(2), CreateMedalItem);
		ScoreLayout = new GenericLayout<WheelTowerStageMedalItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)GetHorizontalLayout(5), CreateScoreMedalItem);
		RefreshMedalLayout();
		RefreshScoreLayout();
	}

	private void RefreshMedalLayout()
	{
		int seasonId = GetSeasonId();
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = WheelTowerModel.Instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
		List<IWheelTowerMedalItemData> list = new List<IWheelTowerMedalItemData>();
		for (int i = 0; i < seasonMedalGroupList.Count; i++)
		{
			list.Add(new WheelTowerMedalItemData
			{
				GroupId = seasonMedalGroupList[i].GroupId,
				IsLast = (i == seasonMedalGroupList.Count - 1),
				DisableInteract = true,
				HideDetails = true,
				HideMedalPnl = true
			});
		}
		MedalLayout?.RefreshByData(list);
	}

	private void RefreshScoreLayout()
	{
		int seasonId = GetSeasonId();
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = WheelTowerModel.Instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Stage);
		List<IWheelTowerMedalItemData> list = new List<IWheelTowerMedalItemData>();
		for (int i = 0; i < seasonMedalGroupList.Count; i++)
		{
			list.Add(new WheelTowerMedalItemData
			{
				GroupId = seasonMedalGroupList[i].GroupId,
				IsLast = (i == seasonMedalGroupList.Count - 1),
				DisableInteract = true
			});
		}
		ScoreLayout?.RefreshByData(list);
	}

	private int GetSeasonId()
	{
		return (OpenParam as WheelTowerSeasonReviewViewData)?.SeasonId ?? WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0;
	}

	private WheelTowerSeasonMedalItem CreateMedalItem()
	{
		return new WheelTowerSeasonMedalItem();
	}

	private WheelTowerStageMedalItem CreateScoreMedalItem()
	{
		return new WheelTowerStageMedalItem();
	}

	private void OnConfirmBtnClick()
	{
		CloseMe();
	}

	private void OnShareBtnClick()
	{
		WheelTowerController.Instance.OpenSeasonMedalView(GetSeasonId(), autoShare: true);
	}
}
