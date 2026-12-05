using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;

public class AdvanceNoticeViewModel
{
	public int DefaultSelectedTabId;

	public int TabIndex;

	public int CurrentSubTabIndex;

	public List<int> TabList = new List<int>();

	public List<int> SubTabIdList = new List<int>();

	public EUiTabViewName CurrentTabView = EUiTabViewName.AdvanceNoticeNewRoleTabView;

	public List<AdvanceNoticeThumbItemData> AdvanceNoticeThumbItemDataList = new List<AdvanceNoticeThumbItemData>();

	private readonly Dictionary<int, AdvanceNoticeThumbItemData> AdvanceNoticeThumbEnemyMap = new Dictionary<int, AdvanceNoticeThumbItemData>();

	public int ActivityId;

	public Action<int>? OnSwitchSubTabDelegate;

	public int TabId => TabList[TabIndex];

	public int CurrentSubTabId => AdvanceNoticeThumbItemDataList[CurrentSubTabIndex].SubTabId;

	public void UpdateTabDataOnTabChange(int tabIndex)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		TabIndex = tabIndex;
		int id = TabList[tabIndex];
		AdvertisingTabInfo advertisingTabInfoById = AdvanceNoticeConfig.Instance.GetAdvertisingTabInfoById(id);
		SubTabIdList.Clear();
		foreach (int item2 in advertisingTabInfoById.SubTabIdListIter())
		{
			SubTabIdList.Add(item2);
		}
		CurrentSubTabIndex = 0;
		AdvanceNoticeThumbItemDataList.Clear();
		AdvanceNoticeThumbEnemyMap.Clear();
		CurrentTabView = AdvanceNoticeDefine.advanceNoticeTabTypeToTabViewName[(EAdvanceNoticeTabType)advertisingTabInfoById.Type];
		foreach (int item3 in advertisingTabInfoById.SubTabIdListIter())
		{
			AdvanceNoticeThumbItemData item = BuildAdvanceNoticeThumbItemData((EAdvanceNoticeTabType)advertisingTabInfoById.Type, item3);
			AdvanceNoticeThumbItemDataList.Add(item);
		}
		SetEnemyShowLineData();
	}

	private AdvanceNoticeThumbItemData BuildAdvanceNoticeThumbItemData(EAdvanceNoticeTabType tabType, int subTabId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		AdvanceNoticeThumbItemData advanceNoticeThumbItemData = new AdvanceNoticeThumbItemData();
		switch (tabType)
		{
		case EAdvanceNoticeTabType.NewRole:
		{
			AdvertisingTabCharacter advertisingTabCharacterById = AdvanceNoticeConfig.Instance.GetAdvertisingTabCharacterById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabCharacterById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabCharacterById.ThumbnailText;
			break;
		}
		case EAdvanceNoticeTabType.NewJourney:
		{
			AdvertisingTabStory advertisingTabStoryById = AdvanceNoticeConfig.Instance.GetAdvertisingTabStoryById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabStoryById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabStoryById.ThumbnailText;
			break;
		}
		case EAdvanceNoticeTabType.NewArea:
		{
			AdvertisingTabRegion advertisingTabRegionById = AdvanceNoticeConfig.Instance.GetAdvertisingTabRegionById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabRegionById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabRegionById.ThumbnailText;
			break;
		}
		case EAdvanceNoticeTabType.NewSkin:
		{
			AdvertisingTabCostume advertisingTabCostumeById = AdvanceNoticeConfig.Instance.GetAdvertisingTabCostumeById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabCostumeById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabCostumeById.ThumbnailText;
			break;
		}
		case EAdvanceNoticeTabType.NewEnemy:
		{
			AdvertisingTabEnemy advertisingTabEnemyById = AdvanceNoticeConfig.Instance.GetAdvertisingTabEnemyById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabEnemyById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabEnemyById.ThumbnailText;
			AdvanceNoticeThumbEnemyMap[advertisingTabEnemyById.Type] = advanceNoticeThumbItemData;
			break;
		}
		case EAdvanceNoticeTabType.NewActivity:
		{
			AdvertisingTabActivity advertisingTabActivityById = AdvanceNoticeConfig.Instance.GetAdvertisingTabActivityById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabActivityById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabActivityById.ThumbnailText;
			break;
		}
		case EAdvanceNoticeTabType.NewSystemOptimize:
		{
			AdvertisingTabSystem advertisingTabSystemById = AdvanceNoticeConfig.Instance.GetAdvertisingTabSystemById(subTabId);
			advanceNoticeThumbItemData.BgTexturePath = advertisingTabSystemById.ThumbnailPic;
			advanceNoticeThumbItemData.NameTextId = advertisingTabSystemById.ThumbnailText;
			break;
		}
		}
		advanceNoticeThumbItemData.TabId = TabId;
		advanceNoticeThumbItemData.SubTabId = subTabId;
		return advanceNoticeThumbItemData;
	}

	private void SetEnemyShowLineData()
	{
		int num = 0;
		int count = AdvanceNoticeThumbEnemyMap.Count;
		foreach (KeyValuePair<int, AdvanceNoticeThumbItemData> item in AdvanceNoticeThumbEnemyMap)
		{
			num++;
			if (num == count)
			{
				break;
			}
			item.Value.ShowLine = true;
		}
	}

	public void OnSwitchSubTab(int subTabIndex)
	{
		CurrentSubTabIndex = subTabIndex;
		OnSwitchSubTabDelegate?.Invoke(subTabIndex);
	}

	public void ClickTabLogEvent()
	{
		NextVersionContentLogEvent nextVersionContentLogEvent = new NextVersionContentLogEvent();
		nextVersionContentLogEvent.i_activity_id = ActivityId;
		nextVersionContentLogEvent.i_second_tab = TabId;
		nextVersionContentLogEvent.i_third_tab = CurrentSubTabId;
		LogReportController.Instance.LogReport(nextVersionContentLogEvent);
	}
}
