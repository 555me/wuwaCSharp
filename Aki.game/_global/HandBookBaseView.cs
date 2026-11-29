using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class HandBookBaseView : UiViewBase
{
	protected TabComponent<CommonTabItem>? TabComponent;

	protected List<CommonTabData> TabList;

	protected Action<int>? OnToggleCallBack;

	protected Action<PhantomItem>? OnPhantomToggleCallBack;

	protected CommonTabTitle? CommonTabTitle;

	protected List<HandBookCommonItemData> HandBookCommonItemDataList;

	protected List<PhantomFetter> PhantomFetterDataList;

	protected List<List<HandBookCommonItemData>> HandBookCommonTypeItemDataList;

	protected LoopScrollView<HandBookCommonItem, HandBookCommonItemData>? ScrollViewCommon;

	protected LoopScrollView<HandBookFetterItem, PhantomFetter>? ScrollViewFetter;

	protected GenericScrollView<HandBookCommonTypeItem>? ScrollViewCommonType;

	protected GenericLayoutNew<HandBookInfoTextItem>? InfoItemLayout;

	protected GenericLayoutNew<HandBookContentItem>? ContentItemLayout;

	protected GenericLayoutNew<UiPanelBase>? StarItemLayout;

	protected GenericLayoutNew<HandBookPhantomItem>? HandBookPhantomLayout;

	protected GenericLayout<AttributeItem, CSharpScript.Game.Module.Common.AttributeData>? AttributeLayout;

	protected List<string> InfoTextList;

	protected List<HandBookContentItemData> ContentTextList;

	protected List<CSharpScript.Game.Module.Common.AttributeData> AttributeList;

	protected List<HandBookCommonItemData> PhantomDataList;

	protected int StarCount;

	public HandBookBaseView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		TabList = new List<CommonTabData>();
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		PhantomFetterDataList = new List<PhantomFetter>();
		HandBookCommonTypeItemDataList = new List<List<HandBookCommonItemData>>();
		InfoTextList = new List<string>();
		ContentTextList = new List<HandBookContentItemData>();
		AttributeList = new List<CSharpScript.Game.Module.Common.AttributeData>();
		PhantomDataList = new List<HandBookCommonItemData>();
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUILoopScrollViewComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIScrollViewWithScrollbarComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIVerticalLayout)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIHorizontalLayout)),
			(15, typeof(UUIItem)),
			(16, typeof(UUIVerticalLayout)),
			(17, typeof(UUIText)),
			(18, typeof(UUIVerticalLayout)),
			(19, typeof(UUIVerticalLayout)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIButtonComponent)),
			(23, typeof(UUIText)),
			(24, typeof(UUIText)),
			(25, typeof(UUITexture)),
			(26, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (22, new Action(CloseClick)) };
	}

	protected void SetDefaultState()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		((ULGUIBehaviour)GetLoopScrollViewComponent(4)).RootUIComp.Get().SetUIActive(false);
		GetItem(5).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(7)).RootUIComp.Get().SetUIActive(false);
		GetItem(8).SetUIActive(false);
		((UUIItem)GetText(9)).SetUIActive(false);
		((UUIItem)GetText(10)).SetUIActive(false);
		((UUIItem)GetText(11)).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(12)).RootUIComp.Get().SetUIActive(false);
		GetItem(13).SetUIActive(false);
		((ULGUIBehaviour)GetHorizontalLayout(14)).RootUIComp.Get().SetUIActive(false);
		GetItem(15).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(16)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetText(17)).SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(18)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetVerticalLayout(19)).RootUIComp.Get().SetUIActive(false);
		((UUIItem)GetTexture(25)).SetUIActive(false);
		GetItem(26).SetUIActive(false);
	}

	protected void InitTabComponent(List<CommonTabData> tabList)
	{
		GetItem(26).SetUIActive(true);
		UUIItem item = GetItem(0);
		GetItem(1).SetUIActive(true);
		item.SetUIActive(true);
		if (TabComponent == null)
		{
			TabComponent = new TabComponent<CommonTabItem>(item, TabItemProxyCreate, ToggleCallBack, null);
		}
		TabList = tabList;
		List<CommonTabItemData> tabItemData = GetTabItemData(TabList);
		TabComponent.RefreshTabItem(tabItemData);
		TabComponent.SelectToggleByIndex(0);
	}

	public abstract List<CommonTabItemData> GetTabItemData(List<CommonTabData> tabData);

	protected void InitCommonTabTitle(string iconPath, CommonTabTitleData titleData)
	{
		UUIItem item = GetItem(2);
		item.SetUIActive(true);
		CommonTabTitle = new CommonTabTitle(item);
		CommonTabTitle.UpdateIcon(iconPath);
		CommonTabTitle.UpdateTitle(titleData);
	}

	protected void UpdateTitle(CommonTabTitleData titleData)
	{
		if (CommonTabTitle != null)
		{
			CommonTabTitle.UpdateTitle(titleData);
		}
	}

	public void SetTabToggleCallBack(Action<int> toggleCallBack)
	{
		OnToggleCallBack = toggleCallBack;
	}

	protected virtual void OnPhantomToggleClick(HandBookCommonItemData handBookCommonItemData, int girdIndex)
	{
	}

	private void ToggleCallBack(int index)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(index);
		}
	}

	protected virtual CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	public void InitScrollViewByCommonItem(List<HandBookCommonItemData> handBookCommonItemDataList)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemDataList = handBookCommonItemDataList;
		UUIItem? item = GetItem(6);
		AActor owner = ((UActorComponent)item).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		item.SetUIActive(true);
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(4);
		((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(true);
		if (ScrollViewFetter != null)
		{
			ScrollViewFetter.ClearGridProxies();
			ScrollViewFetter = null;
		}
		if (ScrollViewCommon == null)
		{
			ScrollViewCommon = new LoopScrollView<HandBookCommonItem, HandBookCommonItemData>(loopScrollViewComponent, gridActor, InitHandBookCommonItem);
		}
		item.SetUIActive(false);
		ScrollViewCommon.ClearGridProxies();
		ScrollViewCommon.DeselectCurrentGridProxy();
		ScrollViewCommon.ReloadProxyData(GetHandBookCommonItemData, HandBookCommonItemDataList.Count, cacheData: false);
		ScrollViewCommon.RefreshAllGridProxies();
		if (ScrollViewCommon.StartGridIndex != -1)
		{
			ScrollViewCommon.ScrollToGridIndex(0);
			ScrollViewCommon.SelectGridProxy(0, fireEvent: true);
		}
	}

	public void InitScrollViewByFetterItem(List<PhantomFetter> phantomFetterDataList)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		PhantomFetterDataList = phantomFetterDataList;
		UUIItem? item = GetItem(5);
		AActor owner = ((UActorComponent)item).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		item.SetUIActive(true);
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(4);
		((ULGUIBehaviour)loopScrollViewComponent).RootUIComp.Get().SetUIActive(true);
		if (ScrollViewCommon != null)
		{
			ScrollViewCommon.ClearGridProxies();
			ScrollViewCommon = null;
		}
		if (ScrollViewFetter == null)
		{
			ScrollViewFetter = new LoopScrollView<HandBookFetterItem, PhantomFetter>(loopScrollViewComponent, gridActor, InitHandBookFetterItem);
		}
		item.SetUIActive(false);
		ScrollViewFetter.ClearGridProxies();
		ScrollViewFetter.ReloadProxyData(GetPhantomFetterData, PhantomFetterDataList.Count, cacheData: false);
		ScrollViewFetter.RefreshAllGridProxies();
	}

	public void InitScrollViewByCommonTypeItem(List<List<HandBookCommonItemData>> handBookCommonTypeItemDataList)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonTypeItemDataList = handBookCommonTypeItemDataList;
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(7);
		((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get().SetUIActive(true);
		if (ScrollViewCommonType == null)
		{
			ScrollViewCommonType = new GenericScrollView<HandBookCommonTypeItem>(scrollViewWithScrollbar, InitHandBookCommonTypeItem);
		}
		ScrollViewCommonType.RefreshByData(HandBookCommonTypeItemDataList);
	}

	protected virtual HandBookCommonItem InitHandBookCommonItem()
	{
		return new HandBookCommonItem();
	}

	protected virtual HandBookFetterItem InitHandBookFetterItem()
	{
		return new HandBookFetterItem();
	}

	protected ILayoutItem<HandBookCommonTypeItem> InitHandBookCommonTypeItem(object data, UUIItem uiItem, int index)
	{
		HandBookCommonTypeItem handBookCommonTypeItem = new HandBookCommonTypeItem();
		handBookCommonTypeItem.Initialize();
		return new LayoutItem<HandBookCommonTypeItem>
		{
			Key = index,
			Value = handBookCommonTypeItem
		};
	}

	private PhantomFetter GetPhantomFetterData(int gridIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return PhantomFetterDataList[gridIndex];
	}

	private HandBookCommonItemData GetHandBookCommonItemData(int gridIndex)
	{
		return HandBookCommonItemDataList[gridIndex];
	}

	protected void SetNameText(string name)
	{
		UUIText? text = GetText(9);
		((UUIItem)text).SetUIActive(true);
		text.SetText(name, true);
	}

	protected void SetTypeText(string type)
	{
		UUIText? text = GetText(10);
		((UUIItem)text).SetUIActive(true);
		text.SetText(type, true);
	}

	protected void SetDescribeText(string describe)
	{
		UUIText? text = GetText(11);
		((UUIItem)text).SetUIActive(true);
		text.SetText(describe, true);
	}

	protected void InitInfoItemLayout(List<string> infoList)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		InfoTextList = infoList;
		UUIVerticalLayout verticalLayout = GetVerticalLayout(12);
		((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		if (InfoItemLayout == null)
		{
			InfoItemLayout = new GenericLayoutNew<HandBookInfoTextItem>((UUILayoutBase)(object)verticalLayout, HandBookBaseViewHelper.InitInfoItem);
		}
		InfoItemLayout.RebuildLayoutByDataNew(InfoTextList);
	}

	protected void InitStarItemLayout(int starCount)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		StarCount = starCount;
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(14);
		((ULGUIBehaviour)horizontalLayout).RootUIComp.Get().SetUIActive(true);
		if (StarItemLayout == null)
		{
			StarItemLayout = new GenericLayoutNew<UiPanelBase>((UUILayoutBase)(object)horizontalLayout, null);
		}
		StarItemLayout.RebuildLayoutByDataNew<int>(null, StarCount);
	}

	protected void InitContentItemLayout(List<HandBookContentItemData> contentTextList)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ContentTextList = contentTextList;
		UUIVerticalLayout verticalLayout = GetVerticalLayout(16);
		((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		if (ContentItemLayout == null)
		{
			ContentItemLayout = new GenericLayoutNew<HandBookContentItem>((UUILayoutBase)(object)verticalLayout, HandBookBaseViewHelper.InitContentItem);
		}
		ContentItemLayout.RebuildLayoutByDataNew(ContentTextList);
	}

	protected void InitAttributeLayout(List<CSharpScript.Game.Module.Common.AttributeData> attributeList)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetVerticalLayout(19)).RootUIComp.Get().SetUIActive(true);
		AttributeList = attributeList;
		AttributeLayout.RefreshByData(AttributeList);
	}

	protected void InitHandBookPhantomLayout(List<HandBookCommonItemData> handBookCommonItemData)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIVerticalLayout verticalLayout = GetVerticalLayout(18);
		((ULGUIBehaviour)verticalLayout).RootUIComp.Get().SetUIActive(true);
		PhantomDataList = handBookCommonItemData;
		if (HandBookPhantomLayout == null)
		{
			HandBookPhantomLayout = new GenericLayoutNew<HandBookPhantomItem>((UUILayoutBase)(object)verticalLayout, InitHandBookPhantom);
		}
		HandBookPhantomLayout.RebuildLayoutByDataNew(PhantomDataList);
	}

	protected virtual ILayoutItem<HandBookPhantomItem> InitHandBookPhantom(object data, UUIItem uiItem, int index)
	{
		HandBookPhantomItem handBookPhantomItem = new HandBookPhantomItem();
		handBookPhantomItem.Initialize((HandBookCommonItemData)data, uiItem);
		handBookPhantomItem.BindToggleCallback(OnPhantomToggleClick);
		return new LayoutItem<HandBookPhantomItem>
		{
			Key = index,
			Value = handBookPhantomItem
		};
	}

	protected void SetDateText(string time)
	{
		UUIText text = GetText(17);
		((UUIItem)text).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(text, "HandBookGet", new _003C_003Ez__ReadOnlySingleElementList<object>(time));
	}

	protected void SetCollectText(int curCount, int totalCount)
	{
		((UUIItem)GetText(23)).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(GetText(23), "RoleExp", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { curCount, totalCount }));
	}

	protected void SetOwnText(int count)
	{
		((UUIItem)GetText(17)).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(GetText(17), "HandBookItemHaveNum", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
	}

	protected void SetKillText(int count)
	{
		((UUIItem)GetText(17)).SetUIActive(true);
		LguiUtil.Instance.SetLocalText(GetText(17), "KillCount", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
	}

	protected void SetLockState(bool isLock)
	{
		GetItem(21).SetUIActive(isLock);
		GetItem(20).SetUIActive(!isLock);
	}

	protected void SetLockText(string lockDesc)
	{
		GetText(24).SetText(lockDesc, true);
	}

	protected void SetItemTexture(string path)
	{
		UUITexture texture = GetTexture(25);
		((UUIItem)texture).SetUIActive(true);
		SetTextureByPath(path, texture);
	}

	protected override void OnStart()
	{
	}

	protected override void OnAfterShow()
	{
	}

	protected void CloseClick()
	{
		CloseMe();
	}

	protected override void OnBeforeDestroy()
	{
		if (ScrollViewCommon != null)
		{
			ScrollViewCommon.ClearGridProxies();
			ScrollViewCommon = null;
		}
		if (ScrollViewFetter != null)
		{
			ScrollViewFetter.ClearGridProxies();
			ScrollViewFetter = null;
		}
		if (ScrollViewCommonType != null)
		{
			ScrollViewCommonType.ClearChildren();
			ScrollViewCommonType = null;
		}
		if (InfoItemLayout != null)
		{
			InfoItemLayout.ClearChildren();
			InfoItemLayout = null;
		}
		if (ContentItemLayout != null)
		{
			ContentItemLayout.ClearChildren();
			ContentItemLayout = null;
		}
		if (StarItemLayout != null)
		{
			StarItemLayout.ClearChildren();
			StarItemLayout = null;
		}
		if (TabComponent != null)
		{
			TabComponent.Destroy();
			TabComponent = null;
		}
		if (HandBookPhantomLayout != null)
		{
			HandBookPhantomLayout.ClearChildren();
			HandBookPhantomLayout = null;
		}
		TabList = new List<CommonTabData>();
		OnToggleCallBack = null;
		OnPhantomToggleCallBack = null;
		CommonTabTitle = null;
		HandBookCommonItemDataList = new List<HandBookCommonItemData>();
		PhantomFetterDataList = new List<PhantomFetter>();
		HandBookCommonTypeItemDataList = new List<List<HandBookCommonItemData>>();
		InfoTextList = new List<string>();
		ContentTextList = new List<HandBookContentItemData>();
		AttributeList = new List<CSharpScript.Game.Module.Common.AttributeData>();
		PhantomDataList = new List<HandBookCommonItemData>();
		StarCount = 0;
	}
}
