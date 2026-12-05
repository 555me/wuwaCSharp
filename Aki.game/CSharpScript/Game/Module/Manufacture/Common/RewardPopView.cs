using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class RewardPopView : UiViewBase
{
	private class ERewardPopDefine
	{
		public const int TitleText = 0;

		public const int ItemScrollView = 1;

		public const int InfoTextItem = 2;

		public const int InfoText = 3;

		public const int DoubleButtonItem = 4;

		public const int CancelButton = 5;

		public const int ConfirmButton = 6;

		public const int ExpItem = 7;

		public const int SingleConfirmButton = 8;

		public const int DisableButton = 9;
	}

	private GenericScrollView<RewardPopItem>? RewardPopScroll;

	private ExpItem? ExpItem;

	private ERewardPopType Type;

	public RewardPopView(UiViewInfo viewInfo)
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
		span2[num] = (5, new Action(OnCancel));
		num++;
		span2[num] = (6, new Action(OnConfirm));
		num++;
		span2[num] = (8, new Action(OnSingleConfirm));
		num++;
		span2[num] = (9, new Action(OnDisable));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is RewardPopViewData rewardPopViewData)
		{
			Type = rewardPopViewData.RewardPopType.Value;
			RewardPopScroll = new GenericScrollView<RewardPopItem>(GetScrollViewWithScrollbar(1), InitCommonPopItem);
			GetItem(2).SetUIActive(Type == ERewardPopType.Unlock || Type == ERewardPopType.StudyFail);
			GetItem(4).SetUIActive(Type == ERewardPopType.Unlock);
			bool flag = Type == ERewardPopType.Cook || CommonManager.Instance.CheckCanShowExpItem() == true;
			GetItem(7).SetUIActive(flag);
			if (flag)
			{
				ExpItem = new ExpItem(GetItem(7));
			}
			AActor owner = ((UActorComponent)GetButton(8)).GetOwner();
			((AUIBaseActor)((owner is AUIBaseActor) ? owner : null)).GetUIItem().SetUIActive(Type != ERewardPopType.Unlock);
		}
	}

	private ILayoutItem<RewardPopItem>? InitCommonPopItem(object data, UUIItem item, int index)
	{
		if (!(data is ICommonPopItemData data2))
		{
			return null;
		}
		RewardPopItem rewardPopItem = new RewardPopItem(item);
		rewardPopItem.Update(data2);
		return new LayoutItem<RewardPopItem>
		{
			Key = index,
			Value = rewardPopItem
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
		if (RewardPopScroll != null)
		{
			RewardPopScroll.ClearChildren();
			RewardPopScroll = null;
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
		case ERewardPopType.Unlock:
			SetInfoText();
			RefreshDoubleConfirmButton();
			break;
		case ERewardPopType.Cook:
			SetExpItem();
			break;
		case ERewardPopType.StudyFail:
			SetInfoText();
			break;
		case ERewardPopType.Compose:
			if (CommonManager.Instance.CheckCanShowExpItem() == true)
			{
				SetExpItem();
			}
			break;
		case ERewardPopType.Machining:
		case ERewardPopType.Forging:
			break;
		}
	}

	private void SetTitle()
	{
		switch (Type)
		{
		case ERewardPopType.Unlock:
			LguiUtil.Instance.SetLocalText(GetText(0), "UnlockTitle");
			break;
		case ERewardPopType.Cook:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		case ERewardPopType.Machining:
			LguiUtil.Instance.SetLocalText(GetText(0), "GetItem");
			break;
		case ERewardPopType.StudyFail:
			LguiUtil.Instance.SetLocalText(GetText(0), "StudyFail");
			break;
		case ERewardPopType.Compose:
			LguiUtil.Instance.SetLocalText(GetText(0), "ComposeSuccess");
			break;
		case ERewardPopType.Forging:
			LguiUtil.Instance.SetLocalText(GetText(0), "ForgingSuccess");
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
		if (Type == ERewardPopType.Unlock)
		{
			List<ICommonPopItemData> list = new List<ICommonPopItemData>();
			CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(CommonManager.Instance.GetCurrentFixId());
			for (int i = 0; i < cookFixToolById.ItemsLength; i++)
			{
				Nullable val = cookFixToolById.Items(i);
				if (val.HasValue)
				{
					InventoryModel instance = InventoryModel.Instance;
					DicIntInt value = val.Value;
					int itemCountByConfigId = instance.GetItemCountByConfigId(value.Key);
					ICommonPopItemData commonPopItemData = new ICommonPopItemData();
					value = val.Value;
					commonPopItemData.ItemId = value.Key;
					commonPopItemData.ItemNum = itemCountByConfigId;
					list.Add(commonPopItemData);
				}
			}
			RewardPopScroll.RefreshByData(list);
		}
		else
		{
			RewardPopScroll.RefreshByData(CommonManager.Instance.GetCommonItemList());
		}
	}

	private void SetInfoText()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (Type == ERewardPopType.Unlock)
		{
			CookFixTool cookFixToolById = CookConfig.Instance.GetCookFixToolById(CommonManager.Instance.GetCurrentFixId());
			string localText = CookConfig.Instance.GetLocalText(cookFixToolById.Description);
			int num = 0;
			string text = string.Empty;
			cookFixToolById.Items(0);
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
		int? sumExpByLevel = CommonManager.Instance.GetSumExpByLevel(CommonManager.Instance.GetCurrentRewardLevel().Value);
		int? currentRewardTotalProficiency = CommonManager.Instance.GetCurrentRewardTotalProficiency();
		ExpItem.SetExpSprite(currentRewardTotalProficiency.Value, sumExpByLevel.Value);
		ExpItem.SetAddText(CommonManager.Instance.GetCurrentRewardAddExp().Value);
		ExpItem.SetLastText(currentRewardTotalProficiency.Value);
		ExpItem.SetSumText(sumExpByLevel.Value);
	}

	private void RefreshDoubleConfirmButton()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)GetButton(6)).GetOwner();
		UActorComponent componentByClass = ((owner is AUIBaseActor) ? owner : null).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInteractionGroup.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInteractionGroup) ? componentByClass : null);
		bool flag = CommonManager.Instance.CheckCanFix();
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
		CommonManager.Instance.SendFixToolRequest();
		DoClose();
	}

	private void OnSingleConfirm()
	{
		DoClose();
	}

	private void DoClose()
	{
		switch (Type)
		{
		case ERewardPopType.Unlock:
			UiManager.Instance.CloseView(EUiViewName.CookPopFixView);
			break;
		case ERewardPopType.Compose:
			UiManager.Instance.CloseView(EUiViewName.RewardPopView);
			break;
		case ERewardPopType.Forging:
			UiManager.Instance.CloseView(EUiViewName.RewardPopView);
			break;
		default:
			UiManager.Instance.CloseView(EUiViewName.CookPopView);
			break;
		}
	}

	private void OnDisable()
	{
		GenericPromptController.Instance.ShowPromptByCode("MaterialShort");
	}
}
