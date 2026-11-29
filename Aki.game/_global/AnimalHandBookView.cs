using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;

public class AnimalHandBookView : HandBookBaseView
{
	private IReadOnlyList<AnimalHandBook> ConfigList;

	private List<HandBookCommonItem> HandBookCommonItemList;

	private UiCameraHandleData? UiCameraHandleData;

	private SkeletalObserverHandle? SkeletalObserverHandle;

	public AnimalHandBookView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
		ConfigList = new List<AnimalHandBook>();
		HandBookCommonItemList = new List<HandBookCommonItem>();
	}

	protected override void OnStart()
	{
		SetDefaultState();
		Refresh();
		RefreshLockText();
	}

	protected override void OnAfterShow()
	{
		UiCameraHandleData = UiCameraModel.Instance.PushCameraHandleByHandleName("1062");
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

	protected override HandBookCommonItem InitHandBookCommonItem()
	{
		HandBookCommonItem handBookCommonItem = new HandBookCommonItem();
		handBookCommonItem.BindOnExtendToggleStateChanged(OnToggleClick);
		HandBookCommonItemList.Add(handBookCommonItem);
		return handBookCommonItem;
	}

	public override List<CommonTabItemData> GetTabItemData(List<CommonTabData> tabData)
	{
		List<CommonTabItemData> list = new List<CommonTabItemData>();
		int count = TabList.Count;
		for (int i = 0; i < count; i++)
		{
			CommonTabItemData commonTabItemData = new CommonTabItemData();
			commonTabItemData.Index = i;
			commonTabItemData.Data = TabList[i];
			list.Add(commonTabItemData);
		}
		return list;
	}

	protected void OnToggleClick(MediumItemGridExtendCallback callbackParameter)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		HandBookCommonItemData handBookCommonItemData = callbackParameter.Data as HandBookCommonItemData;
		int gridIndex = (callbackParameter.MediumItemGrid as HandBookCommonItem).GridIndex;
		ScrollViewCommon.DeselectCurrentGridProxy();
		ScrollViewCommon.SelectGridProxy(gridIndex);
		ScrollViewCommon.RefreshGridProxy(gridIndex);
		HandBookController.Instance.ClearEffect();
		if (handBookCommonItemData.IsLock)
		{
			SetLockState(isLock: true);
			return;
		}
		AnimalHandBook val = (AnimalHandBook)handBookCommonItemData.Config;
		if (handBookCommonItemData.IsNew)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Animal, val.Id);
		}
		SetLockState(isLock: false);
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Animal, val.Id);
		if (handBookInfo != null)
		{
			SetDateText(handBookInfo.CreateTime);
		}
		if (handBookCommonItemData.IsNew)
		{
			HandBookController.Instance.SendIllustratedReadRequest(EHandBookTabType.Animal, val.Id);
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.Name, (string)null);
		SetNameText(localTextNew);
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(val.Descrtption, (string)null);
		SetTypeText(localTextNew2);
		RefreshInfoItemLayout(val);
		RefreshDropItem(val);
		HandBookController.Instance.SetAnimalMeshShow(val.Id, SkeletalObserverHandle);
	}

	protected void RefreshCollectText()
	{
		int[] collectProgress = HandBookController.Instance.GetCollectProgress(EHandBookTabType.Animal);
		SetCollectText(collectProgress[0], collectProgress[1]);
	}

	protected void RefreshLockText()
	{
		string textById = TextConfig.Instance.GetTextById("AnimalHandBookLock");
		SetLockText(textById);
	}

	protected void RefreshDropItem(AnimalHandBook animalHandBook)
	{
		List<TItem> list = new List<TItem>();
		int[] dropItemIdArray = animalHandBook.GetDropItemIdArray();
		int num = dropItemIdArray.Length;
		for (int i = 0; i < num; i++)
		{
			int itemId = dropItemIdArray[i];
			TItem item = new TItem(new InventoryDefine.GetItemData(itemId, 0), 0);
			list.Add(item);
		}
	}

	protected void RefreshInfoItemLayout(AnimalHandBook handBookConfig)
	{
		List<string> list = new List<string>();
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(handBookConfig.TypeDescrtption, (string)null);
		list.Add(localTextNew);
		InitInfoItemLayout(list);
	}

	private void OnHandBookDataUpdate(EHandBookTabType eHandBookTabType, int i)
	{
		Refresh();
	}

	protected void Refresh()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ConfigList = HandBookConfig.Instance.GetAnimalHandBookConfigList();
		List<HandBookCommonItemData> list = new List<HandBookCommonItemData>();
		int count = ConfigList.Count;
		for (int i = 0; i < count; i++)
		{
			AnimalHandBook val = ConfigList[i];
			HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Animal, val.Id);
			bool isLock = handBookInfo == null;
			bool isNew = handBookInfo != null && !handBookInfo.IsRead;
			HandBookCommonItemData handBookCommonItemData = new HandBookCommonItemData();
			handBookCommonItemData.Icon = val.Icon;
			handBookCommonItemData.Config = val;
			handBookCommonItemData.IsLock = isLock;
			handBookCommonItemData.IsNew = isNew;
			list.Add(handBookCommonItemData);
		}
		HandBookCommonItemList = new List<HandBookCommonItem>();
		InitScrollViewByCommonItem(list);
		HandBookEntrance value = HandBookConfig.Instance.GetHandBookEntranceConfig(EHandBookTabType.Animal).Value;
		InitCommonTabTitle(value.TitleIcon, new CommonTabTitleData(value.Name));
		RefreshCollectText();
	}

	protected void OnHandBookRead(EHandBookTabType type, int id)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (type != EHandBookTabType.Animal)
		{
			return;
		}
		int count = HandBookCommonItemList.Count;
		for (int i = 0; i < count; i++)
		{
			HandBookCommonItem handBookCommonItem = HandBookCommonItemList[i];
			AnimalHandBook val = (AnimalHandBook)handBookCommonItem.GetData().Config;
			if (val.Id == id)
			{
				handBookCommonItem.SetNewFlagVisible(false);
				break;
			}
		}
	}

	protected override void OnBeforePlayCloseSequence()
	{
		UiCameraModel.Instance.PopCameraHandle(UiCameraHandleData);
	}

	protected override void OnBeforeCreate()
	{
		UiSceneManager.Instance.InitHandBookObserver();
		SkeletalObserverHandle = UiSceneManager.Instance.GetHandBookObserver();
	}

	protected override void OnBeforeDestroy()
	{
		UiSceneManager.Instance.DestroyHandBookObserver();
		SkeletalObserverHandle = null;
		HandBookController.Instance.ClearEffect();
		ConfigList = new List<AnimalHandBook>();
		HandBookCommonItemList = new List<HandBookCommonItem>();
	}
}
