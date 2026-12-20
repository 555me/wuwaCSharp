using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PhantomHandBookView : HandBookBaseView
{
	private List<PhantomHandBookPage> PhantomHandBookPageList;

	private List<HandBookFetterItem> HandBookFetterItemList;

	private List<HandBookPhantomItem> HandBookPhantomItemList;

	private List<HandBookCommonItem> HandBookCommonItemList;

	private EPhantomHandBookPageType? PageType;

	private UiCameraHandleData? UiCameraHandleData;

	private SkeletalObserverHandle? SkeletalObserverHandle;

	public PhantomHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		PhantomHandBookPageList = new List<PhantomHandBookPage>();
		HandBookFetterItemList = new List<HandBookFetterItem>();
		HandBookPhantomItemList = new List<HandBookPhantomItem>();
		HandBookCommonItemList = new List<HandBookCommonItem>();
	}

	protected override void OnStart()
	{
		SetDefaultState();
		Refresh();
	}

	protected override void OnAfterShow()
	{
		UiCameraHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName("1062", blend: false, playSequence: false);
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		RefreshTabComponent();
		RefreshPhantomTitle();
		RefreshPhantom();
		RefreshCollectText();
		RefreshLockText();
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
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (type != EHandBookTabType.Phantom)
		{
			return;
		}
		int count = HandBookCommonItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookCommonItem handBookCommonItem = HandBookCommonItemList[i];
			HandBookCommonItemData data = handBookCommonItem.GetData();
			Nullable val = data.Config as Nullable;
			if (val.HasValue)
			{
				PhantomHandBook value = val.Value;
				if (value.Id == id)
				{
					data.IsNew = false;
					handBookCommonItem.SetNewFlagVisible(false);
					break;
				}
			}
		}
	}

	protected void TabToggleCallBack(int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		SetDefaultState();
		GetItem(0).SetUIActive(true);
		PhantomHandBookPage val = PhantomHandBookPageList[index];
		int id = val.Id;
		PageType = (EPhantomHandBookPageType)id;
		if (id == 0)
		{
			RefreshPhantomTitle();
			RefreshPhantom();
		}
		else
		{
			RefreshPhantomFetterTitle();
			RefreshPhantomFetter();
		}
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
		HandBookCommonItemData handBookCommonItemData = callbackParameter.Data as HandBookCommonItemData;
		int gridIndex = (callbackParameter.MediumItemGrid as HandBookCommonItem).GridIndex;
		ScrollViewCommon.DeselectCurrentGridProxy();
		ScrollViewCommon.SelectGridProxy(gridIndex);
		ScrollViewCommon.RefreshGridProxy(gridIndex);
		if (handBookCommonItemData.IsLock)
		{
			SetLockState(isLock: true);
			return;
		}
		SetLockState(isLock: false);
		RefreshPhantomContent(handBookCommonItemData);
	}

	protected void RefreshPhantomContent(HandBookCommonItemData handBookCommonItemData)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (PageType != EPhantomHandBookPageType.PhantomFetter)
		{
			((ULGUIBehaviour)GetVerticalLayout(18)).RootUIComp.Get().SetUIActive(false);
			Nullable val = handBookCommonItemData.Config as Nullable;
			HandBookModel instance = HandBookModel.Instance;
			PhantomHandBook value = val.Value;
			HandBookEntry handBookInfo = instance.GetHandBookInfo(EHandBookTabType.Phantom, value.Id);
			if (handBookInfo != null)
			{
				SetDateText(handBookInfo.CreateTime);
			}
			if (handBookCommonItemData.IsNew)
			{
				HandBookController instance2 = HandBookController.Instance;
				value = val.Value;
				instance2.SendIllustratedReadRequest(EHandBookTabType.Phantom, value.Id);
			}
			value = val.Value;
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
			value = val.Value;
			string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.TypeDescrtption, (string)null);
			value = val.Value;
			string localTextNew3 = ConfigMultiTextLang.GetLocalTextNew(value.Intensity, (string)null);
			List<string> list = new List<string>();
			if (localTextNew3 != null)
			{
				list.Add(localTextNew3);
			}
			if (localTextNew2 != null)
			{
				list.Add(localTextNew2);
			}
			if (localTextNew != null)
			{
				SetNameText(localTextNew);
			}
			InitInfoItemLayout(list);
			HandBookController instance3 = HandBookController.Instance;
			value = val.Value;
			instance3.SetPhantomMeshShow(value.Id, SkeletalObserverHandle);
			List<HandBookContentItemData> list2 = new List<HandBookContentItemData>();
			value = val.Value;
			string localTextNew4 = ConfigMultiTextLang.GetLocalTextNew(value.Title1, (string)null);
			value = val.Value;
			string localTextNew5 = ConfigMultiTextLang.GetLocalTextNew(value.Descrtption1, (string)null);
			value = val.Value;
			string localTextNew6 = ConfigMultiTextLang.GetLocalTextNew(value.Title2, (string)null);
			value = val.Value;
			string localTextNew7 = ConfigMultiTextLang.GetLocalTextNew(value.Descrtption2, (string)null);
			if (localTextNew4 != null && localTextNew5 != null)
			{
				list2.Add(new HandBookContentItemData(localTextNew4, localTextNew5));
			}
			if (localTextNew6 != null && localTextNew7 != null)
			{
				list2.Add(new HandBookContentItemData(localTextNew6, localTextNew7));
			}
			InitContentItemLayout(list2);
		}
	}

	protected void RefreshPhantom()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		RefreshCollectText();
		GetItem(26).SetUIActive(true);
		IReadOnlyList<PhantomHandBook> phantomHandBookConfig = HandBookConfig.Instance.GetPhantomHandBookConfig();
		List<HandBookCommonItemData> list = new List<HandBookCommonItemData>();
		int num = phantomHandBookConfig?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			PhantomHandBook val = phantomHandBookConfig[i];
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.TypeDescrtption, (string)null);
			if (localTextNew != null)
			{
				handBookCommonItemData.Title = localTextNew;
			}
			IReadOnlyList<PhantomItem> phantomItemConfigListByMonsterId = InventoryConfig.Instance.GetPhantomItemConfigListByMonsterId(val.Id);
			if (phantomItemConfigListByMonsterId != null && phantomItemConfigListByMonsterId.Count > 0)
			{
				PhantomItem val2 = phantomItemConfigListByMonsterId[0];
				HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, val2.MonsterId);
				bool isLock = handBookInfo == null;
				bool isNew = handBookInfo != null && !handBookInfo.IsRead;
				handBookCommonItemData.Icon = val2.IconSmall;
				handBookCommonItemData.Config = val;
				handBookCommonItemData.IsLock = isLock;
				handBookCommonItemData.IsNew = isNew;
				list.Add(handBookCommonItemData);
			}
		}
		HandBookCommonItemList = new List<HandBookCommonItem>();
		InitScrollViewByCommonItem(list);
	}

	protected override CommonTabItem TabItemProxyCreate(UUIItem? uiItem, int? index)
	{
		return new CommonTabItem();
	}

	public override List<CommonTabItemData> GetTabItemData(List<CommonTabData> tabData)
	{
		int count = tabData.Count;
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		for (int i = 0; i < count; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			if (i == 0)
			{
				commonTabItemData.RedDotName = ERedDotName.PhantomHandBook;
			}
			commonTabItemData.Data = TabList[i];
			list.Add(commonTabItemData);
		}
		return list;
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Phantom);
		SetCollectText(collectProgress[0], collectProgress[1]);
	}

	protected void RefreshLockText()
	{
		string textById = TextConfig.Instance.GetTextById("PhantomHandBookLock");
		if (textById != null)
		{
			SetLockText(textById);
		}
	}

	protected void RefreshTabComponent()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		PhantomHandBookPageList = ConfigCommon.ToList<PhantomHandBookPage>(HandBookConfig.Instance.GetPhantomHandBookPageConfig());
		PhantomHandBookPageList.Sort(SortIndex);
		int count = PhantomHandBookPageList.Count;
		List<CommonTabData> list = new List<CommonTabData>();
		for (int i = 0; i < count; i++)
		{
			PhantomHandBookPage val = PhantomHandBookPageList[i];
			list.Add(new CommonTabData(val.Icon, null));
		}
		InitTabComponent(list);
		SetTabToggleCallBack(TabToggleCallBack);
	}

	protected void RefreshPhantomTitle()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable handBookEntranceConfig = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Phantom);
		HandBookEntrance value = handBookEntranceConfig.Value;
		string titleIcon = value.TitleIcon;
		value = handBookEntranceConfig.Value;
		InitCommonTabTitle(titleIcon, new CommonTabTitleData(value.Name));
	}

	protected void RefreshPhantomFetterTitle()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		string textContentIdById = TextConfig.Instance.GetTextContentIdById("Fetter");
		Nullable handBookEntranceConfig = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Phantom);
		if (textContentIdById != null)
		{
			HandBookEntrance value = handBookEntranceConfig.Value;
			InitCommonTabTitle(value.TitleIcon, new CommonTabTitleData(textContentIdById));
		}
	}

	private int SortIndex(PhantomHandBookPage a, PhantomHandBookPage b)
	{
		return a.Id - b.Id;
	}

	protected void RefreshPhantomFetter()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		GetItem(26).SetUIActive(true);
		((UUIItem)GetText(23)).SetUIActive(false);
		IReadOnlyList<PhantomFetterHandBook> phantomFetterHandBookConfig = HandBookConfig.Instance.GetPhantomFetterHandBookConfig();
		List<PhantomFetter> list = new List<PhantomFetter>();
		int num = phantomFetterHandBookConfig?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			PhantomFetterHandBook val = phantomFetterHandBookConfig[i];
			PhantomFetter phantomFetterById = PhantomBattleConfig.Instance.GetPhantomFetterById(val.Id);
			list.Add(phantomFetterById);
		}
		HandBookFetterItemList = new List<HandBookFetterItem>();
		InitScrollViewByFetterItem(list);
		InitToggleState();
		((UUIItem)GetText(17)).SetUIActive(false);
	}

	protected void InitToggleState()
	{
		int count = HandBookFetterItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookFetterItem handBookFetterItem = HandBookFetterItemList[i];
			if (i == 0)
			{
				handBookFetterItem.SetToggleStateForce((EToggleState)1);
				handBookFetterItem.OnSelected(fireEvent: true);
			}
			else
			{
				handBookFetterItem.SetToggleStateForce((EToggleState)0);
			}
		}
	}

	protected void RefreshHandBookPhantomLayout(PhantomFetter phantomFetter)
	{
		List<HandBookCommonItemData> handBookCommonItemData = new List<HandBookCommonItemData>();
		InitHandBookPhantomLayout(handBookCommonItemData);
		RefreshHandBookPhantomItemToggleState();
	}

	protected void RefreshHandBookPhantomItemToggleState()
	{
		int count = HandBookPhantomItemList.Count;
		if (count == 0)
		{
			return;
		}
		for (int i = 0; i < count; i++)
		{
			HandBookPhantomItem handBookPhantomItem = HandBookPhantomItemList[i];
			if (i == 0)
			{
				handBookPhantomItem.SetToggleStateForce((EToggleState)1);
				handBookPhantomItem.OnSelected(fireEvent: true);
			}
			else
			{
				handBookPhantomItem.SetToggleStateForce((EToggleState)0);
			}
		}
	}

	protected override ILayoutItem<HandBookPhantomItem> InitHandBookPhantom(object data, UUIItem uiItem, int index)
	{
		HandBookPhantomItem handBookPhantomItem = new HandBookPhantomItem();
		handBookPhantomItem.Initialize((HandBookCommonItemData)data, uiItem);
		handBookPhantomItem.BindToggleCallback(OnPhantomToggleClick);
		HandBookPhantomItemList.Add(handBookPhantomItem);
		return new LayoutItem<HandBookPhantomItem>
		{
			Key = index,
			Value = handBookPhantomItem
		};
	}

	protected override void OnPhantomToggleClick(HandBookCommonItemData handBookCommonItemData, int index)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (PageType != EPhantomHandBookPageType.Phantom)
		{
			Nullable val = handBookCommonItemData.Config as Nullable;
			SetLockState(isLock: false);
			PhantomItem value;
			if (handBookCommonItemData.IsNew)
			{
				HandBookController instance = HandBookController.Instance;
				value = val.Value;
				instance.SendIllustratedReadRequest(EHandBookTabType.Phantom, value.ItemId);
			}
			HandBookConfig instance2 = HandBookConfig.Instance;
			value = val.Value;
			Nullable phantomHandBookConfigById = instance2.GetPhantomHandBookConfigById(value.MonsterId);
			if (!phantomHandBookConfigById.HasValue)
			{
				Log instance3 = Log.Instance;
				value = val.Value;
				instance3.Error((ELogModule)65, (ELogAuthor)59, "怪物id为:" + value.MonsterId + "对应声骸图鉴数据找不到！", default(ReadOnlySpan<(string, object)>));
			}
			else if (!handBookCommonItemData.IsLock)
			{
				HandBookController instance4 = HandBookController.Instance;
				PhantomHandBook value2 = phantomHandBookConfigById.Value;
				instance4.SetPhantomMeshShow(value2.Id, SkeletalObserverHandle);
			}
		}
	}

	protected override HandBookFetterItem InitHandBookFetterItem()
	{
		HandBookFetterItem handBookFetterItem = new HandBookFetterItem();
		handBookFetterItem.BindFetterToggleCallback(OnFetterToggleClicked);
		HandBookFetterItemList.Add(handBookFetterItem);
		return handBookFetterItem;
	}

	private void OnFetterToggleClicked(HandBookFetterItem handBookFetterItem)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		int girdIndex = handBookFetterItem.GetGirdIndex();
		ScrollViewFetter.DeselectCurrentGridProxy();
		ScrollViewFetter.SelectGridProxy(girdIndex);
		ScrollViewFetter.RefreshGridProxy(girdIndex);
		Nullable phantomFetter = handBookFetterItem.GetPhantomFetter();
		PhantomFetter value = phantomFetter.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		if (localTextNew != null)
		{
			SetNameText(localTextNew);
		}
		RefreshPhantomFetterLayout(phantomFetter.Value);
		RefreshHandBookPhantomLayout(phantomFetter.Value);
	}

	protected void RefreshPhantomFetterLayout(PhantomFetter phantomFetter)
	{
		List<HandBookContentItemData> list = new List<HandBookContentItemData>();
		string textById = TextConfig.Instance.GetTextById("FetterEffectDescription");
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(phantomFetter.EffectDescription, (string)null);
		string textById2 = TextConfig.Instance.GetTextById("FetterEffectDefineDescription");
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(phantomFetter.EffectDefineDescription, (string)null);
		if (textById != null && localTextNew != null)
		{
			list.Add(new HandBookContentItemData(textById, localTextNew));
		}
		if (textById2 != null && localTextNew2 != null)
		{
			list.Add(new HandBookContentItemData(textById2, localTextNew2));
		}
		InitContentItemLayout(list);
	}

	protected override void OnBeforePlayCloseSequence()
	{
		if (UiCameraHandleData != null)
		{
			UiCameraModel.Instance.PopCameraHandle(UiCameraHandleData);
		}
	}

	protected override void OnBeforeCreateImplementImplement()
	{
		UiSceneManager.Instance.InitPhantomObserver();
		SkeletalObserverHandle = UiSceneManager.Instance.GetPhantomObserver();
	}

	protected override void OnBeforeDestroy()
	{
		UiSceneManager.Instance.DestroyPhantomObserver();
		SkeletalObserverHandle = null;
		PhantomHandBookPageList = new List<PhantomHandBookPage>();
		HandBookFetterItemList = new List<HandBookFetterItem>();
		HandBookPhantomItemList = new List<HandBookPhantomItem>();
		HandBookCommonItemList = new List<HandBookCommonItem>();
	}
}
