using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookPopView : UiViewBase
{
	public enum ECookPopDefine
	{
		TitleText,
		ItemScrollView,
		InfoTextItem,
		InfoText,
		DoubleButtonItem,
		CancelButton,
		ConfirmButton,
		ExpItem,
		SingleConfirmButton,
		DisableButton
	}

	private GenericScrollView<CookPopItem>? CookPopScroll;

	private ExpItem? ExpItem;

	private ECookPopType Type;

	public CookPopView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, (Action)(() =>
		{
			OnCancel();
		}));
		num++;
		span2[num] = (6, (Action)(() =>
		{
			OnConfirm();
		}));
		num++;
		span2[num] = (8, (Action)(() =>
		{
			OnSingleConfirm();
		}));
		num++;
		span2[num] = (9, (Action)(() =>
		{
			OnDisable();
		}));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		CookRewardPopData cookRewardPopData = OpenParam as CookRewardPopData;
		Type = cookRewardPopData.CookRewardPopType;
		CookPopScroll = new GenericScrollView<CookPopItem>(GetScrollViewWithScrollbar(1), InitCookPopItem);
		GetItem(2).SetUIActive(Type == ECookPopType.Unlock || Type == ECookPopType.StudyFail);
		GetItem(4).SetUIActive(Type == ECookPopType.Unlock);
		bool uIActive = Type == ECookPopType.Cook && CookController.Instance.CheckCanShowExpItem();
		GetItem(7).SetUIActive(uIActive);
		if (Type == ECookPopType.Cook)
		{
			ExpItem = new ExpItem(GetItem(7));
		}
		AActor owner = ((UActorComponent)GetButton(8)).GetOwner();
		((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(Type != ECookPopType.Unlock);
	}

	private ILayoutItem<CookPopItem>? InitCookPopItem(object? data, UUIItem item, int index)
	{
		if (!(data is ICookPopItem data2))
		{
			return null;
		}
		CookPopItem cookPopItem = new CookPopItem(item);
		cookPopItem.Update(data2);
		return new LayoutItem<CookPopItem>
		{
			Key = index,
			Value = cookPopItem
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.FixSuccess, (Action)OnClose);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.FixSuccess, (Action)OnClose);
	}

	protected override void OnBeforeDestroy()
	{
		if (CookPopScroll != null)
		{
			CookPopScroll.ClearChildren();
			CookPopScroll = null;
		}
		if (ExpItem != null)
		{
			ExpItem.Destroy();
			ExpItem = null;
		}
	}

	protected override void OnAfterShow()
	{
		SetTitle();
		SetItemScroll();
		switch (Type)
		{
		case ECookPopType.Unlock:
			SetInfoText();
			RefreshDoubleConfirmButton();
			break;
		case ECookPopType.Cook:
			SetExpItem();
			break;
		case ECookPopType.StudyFail:
			SetInfoText();
			break;
		case ECookPopType.Machining:
			break;
		}
	}

	private void SetTitle()
	{
		switch (Type)
		{
		case ECookPopType.Unlock:
			LguiUtil.Instance.SetLocalText(GetText(0), "UnlockTitle");
			break;
		case ECookPopType.Cook:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		case ECookPopType.Machining:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		case ECookPopType.StudyFail:
			LguiUtil.Instance.SetLocalText(GetText(0), "StudyFail");
			break;
		}
	}

	private void SetItemScroll()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (Type == ECookPopType.Unlock)
		{
			List<ICookPopItem> list = new List<ICookPopItem>();
			CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(CookController.Instance.GetCurrentFixId());
			for (int i = 0; i < cookFixToolById.ItemsLength; i++)
			{
				Nullable val = cookFixToolById.Items(i);
				if (val.HasValue)
				{
					InventoryModel instance = InventoryModel.Instance;
					DicIntInt value = val.Value;
					int itemCountByConfigId = instance.GetItemCountByConfigId(value.Key);
					CSharpScript.Game.Module.Cook.CookPopItem cookPopItem = new CSharpScript.Game.Module.Cook.CookPopItem();
					value = val.Value;
					cookPopItem.ItemId = value.Key;
					cookPopItem.ItemNum = itemCountByConfigId;
					list.Add(cookPopItem);
				}
			}
			CookPopScroll.RefreshByData(list);
		}
		else
		{
			CookPopScroll.RefreshByData(CookModel.Instance.GetCookItemList());
		}
	}

	private void SetInfoText()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (Type == ECookPopType.Unlock)
		{
			CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(CookController.Instance.GetCurrentFixId());
			string localText = CookConfig.Instance.GetLocalText(cookFixToolById.Description);
			int num = 0;
			string text = "";
			for (int i = 0; i < cookFixToolById.ItemsLength; i++)
			{
				Nullable val = cookFixToolById.Items(i);
				if (val.HasValue)
				{
					DicIntInt value = val.Value;
					num = value.Value;
					ItemConfig instance = ItemConfig.Instance;
					value = val.Value;
					Nullable config = instance.GetConfig(value.Key);
					CookConfig instance2 = CookConfig.Instance;
					ItemInfo value2 = config.Value;
					text = instance2.GetLocalText(value2.Name);
				}
			}
			LguiUtil.Instance.SetLocalText(GetText(3), "FixText", new _003C_003Ez__ReadOnlyArray<object>(new object[3] { num, text, localText }));
		}
		else
		{
			LguiUtil.Instance.SetLocalText(GetText(3), "MaciningStudyFail");
		}
	}

	private void SetExpItem()
	{
		ICookerInfoData cookerInfo = CookModel.Instance.GetCookerInfo();
		int sumExpByLevel = CookModel.Instance.GetSumExpByLevel(CookModel.Instance.GetCookerInfo().CookingLevel);
		ExpItem.SetExpSprite(cookerInfo.TotalProficiencys, sumExpByLevel);
		ExpItem.SetAddText(cookerInfo.AddExp);
		ExpItem.SetLastText(cookerInfo.TotalProficiencys);
		ExpItem.SetSumText(sumExpByLevel);
	}

	private void RefreshDoubleConfirmButton()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(6)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		bool flag = CookController.Instance.CheckCanFix();
		((UUIInteractionGroup)obj).SetInteractable(flag);
		AActor owner2 = ((UActorComponent)GetButton(9)).GetOwner();
		((AUIBaseActor)((owner2 is AUIBaseActor) ? owner2 : null)).GetUIItem().SetUIActive(!flag);
	}

	private void OnClose()
	{
		DoClose();
	}

	private void OnCancel()
	{
		DoClose();
	}

	private void OnConfirm()
	{
		CookController.Instance.SendFixToolRequest(CookController.Instance.GetCurrentFixId(), CookController.Instance.GetCurrentEntityId().Value);
		DoClose();
	}

	private void OnSingleConfirm()
	{
		DoClose();
	}

	private void DoClose()
	{
		if (Type == ECookPopType.Unlock)
		{
			UiManager.Instance.CloseView(EUiViewName.CookPopFixView);
		}
		else
		{
			UiManager.Instance.CloseView(EUiViewName.CookPopView);
		}
	}

	private void OnDisable()
	{
		GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
	}
}
