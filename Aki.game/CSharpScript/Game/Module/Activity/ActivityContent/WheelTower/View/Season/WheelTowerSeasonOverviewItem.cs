using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;

public class WheelTowerSeasonOverviewItem : GridProxyAbstract<int>
{
	private int SeasonId;

	private GenericLayout<WheelTowerSeasonMedalSmallItem, IWheelTowerMedalItemData>? MedalLayout;

	private GenericLayout<WheelTowerStageMedalSmallItem, IWheelTowerMedalItemData>? ScoreLayout;

	private Action<int>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnSeasonItemClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(7);
		Func<WheelTowerSeasonMedalSmallItem> gridProxyCreateFunction = CreateMedalItem;
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		MedalLayout = new GenericLayout<WheelTowerSeasonMedalSmallItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		UUIHorizontalLayout? horizontalLayout2 = GetHorizontalLayout(9);
		Func<WheelTowerStageMedalSmallItem> gridProxyCreateFunction2 = CreateScoreItem;
		AActor owner2 = ((UActorComponent)GetItem(10)).GetOwner();
		ScoreLayout = new GenericLayout<WheelTowerStageMedalSmallItem, IWheelTowerMedalItemData>((UUILayoutBase)(object)horizontalLayout2, gridProxyCreateFunction2, (AUIBaseActor?)(object)((owner2 is AUIBaseActor) ? owner2 : null));
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SeasonId = data;
		Nullable seasonConfig = WheelTowerConfig.Instance.GetSeasonConfig(data);
		if (seasonConfig.HasValue)
		{
			RefreshSeasonHeader(seasonConfig.Value);
			RefreshMedalPanel(data);
			SetSelected(isSelected);
		}
	}

	private void RefreshSeasonHeader(NewTowerSeason seasonConfig)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText($"S{SeasonId}", true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(4), seasonConfig.Name);
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(seasonConfig.StartVersionId + "-" + seasonConfig.EndVersionId, true);
		}
		SetTextureByPath(seasonConfig.BossPortrait, GetTexture(1));
		bool uIActive = SeasonId == (WheelTowerModel.Instance.ActivityData?.SeasonId ?? 0);
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(14);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), "NewTower_CurrentSeason");
	}

	private void RefreshMedalPanel(int seasonId)
	{
		WheelTowerModel instance = WheelTowerModel.Instance;
		List<IWheelTowerMedalGroupData> seasonMedalGroupList = instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Season);
		List<IWheelTowerMedalGroupData> seasonMedalGroupList2 = instance.GetSeasonMedalGroupList(seasonId, EWheelTowerMedalType.Stage);
		List<IWheelTowerMedalGroupData> list = FilterAchieved(seasonMedalGroupList);
		List<IWheelTowerMedalGroupData> list2 = FilterAchieved(seasonMedalGroupList2);
		bool flag = list.Count > 0 || list2.Count > 0;
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUIItem? item2 = GetItem(6);
		if (item2 != null)
		{
			item2.SetUIActive(!flag);
		}
		MedalLayout?.SetActive(list.Count > 0);
		ScoreLayout?.SetActive(list2.Count > 0);
		MedalLayout?.RefreshByData(BuildItemDataList(list));
		ScoreLayout?.RefreshByData(BuildItemDataList(list2));
		bool uIActive = flag && AllAchieved(seasonMedalGroupList) && AllAchieved(seasonMedalGroupList2);
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		UUIItem? item4 = GetItem(15);
		if (item4 != null)
		{
			item4.SetUIActive(uIActive);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return SeasonId;
	}

	public void SetSelected(bool selected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(selected ? 1 : 0), false, false, true);
		}
	}

	public void SetClickCallback(Action<int> callback)
	{
		ClickCallback = callback;
	}

	private List<IWheelTowerMedalGroupData> FilterAchieved(IReadOnlyList<IWheelTowerMedalGroupData> groupList)
	{
		List<IWheelTowerMedalGroupData> list = new List<IWheelTowerMedalGroupData>();
		for (int i = 0; i < groupList.Count; i++)
		{
			if (groupList[i].CurrentMedalId != 0)
			{
				list.Add(groupList[i]);
			}
		}
		return list;
	}

	private bool AllAchieved(IReadOnlyList<IWheelTowerMedalGroupData> groupList)
	{
		for (int i = 0; i < groupList.Count; i++)
		{
			if (groupList[i].CurrentMedalId == 0)
			{
				return false;
			}
		}
		return true;
	}

	private List<IWheelTowerMedalItemData> BuildItemDataList(IReadOnlyList<IWheelTowerMedalGroupData> groupList)
	{
		List<IWheelTowerMedalItemData> list = new List<IWheelTowerMedalItemData>();
		for (int i = 0; i < groupList.Count; i++)
		{
			list.Add(new WheelTowerMedalItemData
			{
				GroupId = groupList[i].GroupId
			});
		}
		return list;
	}

	private WheelTowerSeasonMedalSmallItem CreateMedalItem()
	{
		return new WheelTowerSeasonMedalSmallItem();
	}

	private WheelTowerStageMedalSmallItem CreateScoreItem()
	{
		return new WheelTowerStageMedalSmallItem();
	}

	private void OnSeasonItemClick(EToggleState state)
	{
		ClickCallback?.Invoke(SeasonId);
	}
}
