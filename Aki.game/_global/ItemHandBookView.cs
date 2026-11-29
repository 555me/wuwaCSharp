using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ItemHandBookView(UiViewInfo viewInfo) : HandBookBaseView(viewInfo)
{
	private List<ItemHandBookType> ItemHandBookTypeList = new List<ItemHandBookType>();

	private List<HandBookCommonItem> HandBookCommonItemList = new List<HandBookCommonItem>();

	private readonly Comparison<ItemHandBookType> SortIndex = (ItemHandBookType a, ItemHandBookType b) => a.Id - b.Id;

	protected override void OnStart()
	{
		SetDefaultState();
		RefreshTabComponent();
		RefreshItemTitle();
		RefreshCollectText();
		RefreshLockText();
		int? firstPageType = GetFirstPageType();
		if (firstPageType.HasValue)
		{
			RefreshScrollView(firstPageType.Value);
		}
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		int? firstPageType = GetFirstPageType();
		if (firstPageType.HasValue)
		{
			RefreshScrollView(firstPageType.Value);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Add<EHandBookTabType, int>(EEventName.OnHandBookDataUpdate, OnHandBookDataUpdate);
		EventSystem.Instance.Add(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnHandBookDataInit, (Action)Refresh);
		EventSystem.Instance.Remove(EEventName.OnHandBookDataUpdate, (Delegate)new Action<EHandBookTabType, int>(OnHandBookDataUpdate));
		EventSystem.Instance.Remove(EEventName.OnHandBookRead, (Delegate)new Action<EHandBookTabType, int>(OnHandBookRead));
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (type != EHandBookTabType.Item)
		{
			return;
		}
		int count = HandBookCommonItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookCommonItem handBookCommonItem = HandBookCommonItemList[i];
			ItemHandBook val = (ItemHandBook)handBookCommonItem.GetData().Config;
			if (val.Id == id)
			{
				handBookCommonItem.SetNewFlagVisible(false);
				break;
			}
		}
	}

	protected void TabToggleCallBack(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ItemHandBookType val = ItemHandBookTypeList[index];
		int id = val.Id;
		RefreshScrollView(id);
	}

	protected override HandBookCommonItem InitHandBookCommonItem()
	{
		HandBookCommonItem handBookCommonItem = new HandBookCommonItem();
		HandBookCommonItemList.Add(handBookCommonItem);
		handBookCommonItem.BindOnExtendToggleStateChanged(OnToggleClick);
		return handBookCommonItem;
	}

	protected void OnToggleClick(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemData handBookCommonItemData = callbackParameter.Data as HandBookCommonItemData;
		int gridIndex = (callbackParameter.MediumItemGrid as HandBookCommonItem).GridIndex;
		ScrollViewCommon.DeselectCurrentGridProxy();
		ScrollViewCommon.SelectGridProxy(gridIndex);
		ScrollViewCommon.RefreshGridProxy(gridIndex);
		ItemHandBook val = (ItemHandBook)handBookCommonItemData.Config;
		RefreshTitleText(val.Id);
		if (handBookCommonItemData.IsLock)
		{
			SetItemLockState(state: true);
			return;
		}
		SetItemLockState(state: false);
		RefreshItemContent(handBookCommonItemData);
	}

	protected void SetItemLockState(bool state)
	{
		SetLockState(state);
		((UUIItem)GetTexture(25)).SetUIActive(!state);
	}

	protected void RefreshItemContent(HandBookCommonItemData handBookCommonItemData)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		ItemHandBook val = (ItemHandBook)handBookCommonItemData.Config;
		if (handBookCommonItemData.IsNew)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Item, val.Id);
		}
		ItemInfo value = InventoryConfig.Instance.GetItemConfig(val.Id).Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		SetNameText(localTextNew);
		SetItemTexture(value.IconMiddle);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(val.Title, (string)null);
		List<string> list = new List<string>();
		if (localTextNew2 != null)
		{
			list.Add(localTextNew2);
		}
		InitInfoItemLayout(list);
		List<HandBookContentItemData> list2 = new List<HandBookContentItemData>();
		string desc = ConfigMultiTextLang.GetLocalTextNew(value.BgDescription, (string)null) ?? "";
		list2.Add(new HandBookContentItemData("", desc));
		InitContentItemLayout(list2);
		RefreshOwnText(value.Id);
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Item);
		SetCollectText(collectProgress[0], collectProgress[1]);
	}

	protected void RefreshLockText()
	{
		string textById = TextConfig.Instance.GetTextById("ItemHandBookLock");
		SetLockText(textById);
	}

	protected void RefreshOwnText(int itemId)
	{
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Item, itemId);
		SetOwnText(handBookInfo.Num);
	}

	protected int GetFirstTypeId()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ItemHandBookType val = HandBookConfig.Instance.GetItemHandBookTypeConfigList()[0];
		return val.Id;
	}

	protected void RefreshScrollView(int type)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		if (type != 0)
		{
			IReadOnlyList<ItemHandBook> itemHandBookConfigByType = HandBookConfig.Instance.GetItemHandBookConfigByType(type);
			List<HandBookCommonItemData> list = new List<HandBookCommonItemData>();
			int count = itemHandBookConfigByType.Count;
			for (int i = 0; i < count; i++)
			{
				ItemHandBook val = itemHandBookConfigByType[i];
				HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Item, val.Id);
				bool isLock = handBookInfo == null;
				bool isNew = handBookInfo != null && !handBookInfo.IsRead;
				HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
				ItemInfo value = InventoryConfig.Instance.GetItemConfig(val.Id).Value;
				handBookCommonItemData.Icon = value.IconSmall;
				handBookCommonItemData.QualityId = value.QualityId;
				handBookCommonItemData.ConfigId = value.Id;
				handBookCommonItemData.IsLock = isLock;
				handBookCommonItemData.IsNew = isNew;
				handBookCommonItemData.Config = val;
				list.Add(handBookCommonItemData);
			}
			InitScrollViewByCommonItem(list);
		}
	}

	protected int? GetFirstPageType()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (ItemHandBookTypeList.Count == 0)
		{
			return null;
		}
		ItemHandBookType val = ItemHandBookTypeList[0];
		return val.Id;
	}

	protected void RefreshTabComponent()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ItemHandBookTypeList = ConfigCommon.ToList<ItemHandBookType>(HandBookConfig.Instance.GetItemHandBookTypeConfigList());
		ItemHandBookTypeList.Sort(SortIndex);
		int count = ItemHandBookTypeList.Count;
		List<CommonTabData> list = new List<CommonTabData>();
		for (int i = 0; i < count; i++)
		{
			ItemHandBookType val = ItemHandBookTypeList[i];
			list.Add(new CommonTabData(val.Icon, null));
		}
		InitTabComponent(list);
		SetTabToggleCallBack(TabToggleCallBack);
	}

	protected void RefreshItemTitle()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		HandBookEntrance value = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Item).Value;
		InitCommonTabTitle(value.TitleIcon, new CommonTabTitleData(value.Name));
	}

	protected void RefreshTitleText(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		ItemHandBook value = HandBookConfig.Instance.GetItemHandBookConfigById(id).Value;
		Nullable itemHandBookTypeConfig = HandBookConfig.Instance.GetItemHandBookTypeConfig(value.Type);
		ItemHandBookType value2 = itemHandBookTypeConfig.Value;
		UpdateTitle(new CommonTabTitleData(value2.Descrtption));
	}

	protected override CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	public override List<CommonTabItemData> GetTabItemData(List<CommonTabData> tabData)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		int count = tabData.Count;
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < count; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			commonTabItemData.RedDotName = ERedDotName.ItemHandBook;
			ItemHandBookType val = ItemHandBookTypeList[i];
			commonTabItemData.RedDotUid = val.Id;
			commonTabItemData.Data = TabList[i];
			list.Add(commonTabItemData);
		}
		return list;
	}

	protected override void OnBeforeDestroy()
	{
		ItemHandBookTypeList = new List<ItemHandBookType>();
		HandBookCommonItemList = new List<HandBookCommonItem>();
	}
}
