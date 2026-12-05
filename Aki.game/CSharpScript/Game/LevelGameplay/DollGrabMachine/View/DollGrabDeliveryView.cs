using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabDeliveryView : UiViewBase
{
	private GenericLayout<DollCollectSmallItemGrid, IDollRewardItemData>? RewardItemScrollView;

	private UUISprite? ProgressBarSprite;

	private bool IsRequesting;

	public DollGrabDeliveryView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUITexture)),
			(11, typeof(UUITexture)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickedConfirmButton)),
			(9, new Action(OnClickedBackButton))
		};
	}

	protected override void OnStart()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = ((UActorComponent)GetItem(3)).GetOwner().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUILayoutBase.StaticClass()));
		UUILayoutBase layout = (UUILayoutBase)(object)((componentByClass is UUILayoutBase) ? componentByClass : null);
		RewardItemScrollView = new GenericLayout<DollCollectSmallItemGrid, IDollRewardItemData>(layout, OnCreateRewardItem);
		ProgressBarSprite = GetSprite(0);
		Refresh();
	}

	private void Refresh()
	{
		RefreshProgressBar();
		RefreshReward();
		RefreshConfirmButton();
	}

	private void RefreshReward()
	{
		Dictionary<int, IDollRewardItemData> dictionary = new Dictionary<int, IDollRewardItemData>();
		List<IShowcaseDeliveryReward> deliveryRewards = DollGrabShowcaseController.Instance.DeliveryRewards;
		if (deliveryRewards == null)
		{
			RewardItemScrollView.SetActive(bActive: false);
			return;
		}
		IDollCollectData collectData = DollGrabShowcaseController.Instance.GetCollectData();
		if (collectData == null)
		{
			return;
		}
		int num = 0;
		List<int> list = new List<int>();
		foreach (IShowcaseDeliveryReward item in deliveryRewards)
		{
			num += item.AchievedDollCount;
			list.Add(item.DropId);
			Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(item.DropId);
			if (dropPackagePreview == null || dropPackagePreview.Count <= 0)
			{
				continue;
			}
			foreach (var (num4, num5) in dropPackagePreview)
			{
				if (!dictionary.ContainsKey(num4))
				{
					dictionary.Add(num4, new IDollRewardItemData
					{
						ItemInfo = InventoryConfig.Instance.GetItemConfigData(num4),
						Count = num5
					});
				}
				else
				{
					dictionary[num4].Count += num5;
				}
			}
		}
		bool flag = collectData.CurrentCollectItemCount >= num;
		List<IDollRewardItemData> list2 = new List<IDollRewardItemData>();
		foreach (IDollRewardItemData value in dictionary.Values)
		{
			list2.Add(value);
		}
		RewardItemScrollView.RefreshByData(list2);
		if (flag)
		{
			int displayGridNum = RewardItemScrollView.GetDisplayGridNum();
			for (int i = 0; i < displayGridNum; i++)
			{
				RewardItemScrollView.GetLayoutItemByIndex(i).SetReceivableVisible(bVisible: true);
			}
		}
	}

	private DollCollectSmallItemGrid OnCreateRewardItem()
	{
		DollCollectSmallItemGrid dollCollectSmallItemGrid = new DollCollectSmallItemGrid();
		dollCollectSmallItemGrid.BindOnExtendToggleRelease(OnExtendToggleRelease);
		dollCollectSmallItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		return dollCollectSmallItemGrid;
	}

	private void OnExtendToggleRelease(MediumItemGridExtendCallback callback)
	{
		if (callback.MediumItemGrid.IsHover && callback.Data is IDollRewardItemData dollRewardItemData)
		{
			ItemController.Instance.OpenItemTipsByItemId(dollRewardItemData.ItemInfo.Id);
		}
	}

	private void RefreshProgressBar()
	{
		IDollCollectData collectData = DollGrabShowcaseController.Instance.GetCollectData();
		if (collectData != null)
		{
			int currentCollectItemCount = collectData.CurrentCollectItemCount;
			int totalCollectItemCount = collectData.TotalCollectItemCount;
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText($"{currentCollectItemCount}/{totalCollectItemCount}", true);
			}
			UUISprite? progressBarSprite = ProgressBarSprite;
			if (progressBarSprite != null)
			{
				progressBarSprite.SetFillAmount((totalCollectItemCount == 0) ? 0f : ((float)currentCollectItemCount / (float)totalCollectItemCount));
			}
			UUIItem? item = GetItem(13);
			if (item != null)
			{
				item.SetUIActive(currentCollectItemCount >= totalCollectItemCount);
			}
		}
	}

	private void RefreshConfirmButton()
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		IDollCollectData collectData = DollGrabShowcaseController.Instance.GetCollectData();
		if (collectData == null)
		{
			return;
		}
		if (collectData.CurrentCollectCount >= collectData.TotalCollectCount)
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.ShowTextNew("KClawDeliver_Btn_Complete_Text");
			}
			UUIButtonComponent? button = GetButton(4);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			object obj;
			if (button == null)
			{
				obj = null;
			}
			else
			{
				AActor owner = ((UActorComponent)button).GetOwner();
				obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIItem.StaticClass())) : null);
			}
			object obj2 = ((obj is UUIItem) ? obj : null);
			if (obj2 != null)
			{
				((UUIItem)obj2).SetUIActive(false);
			}
			RefreshCountText(0);
			return;
		}
		int deliveryItemCount = GetDeliveryItemCount();
		RefreshCountText(deliveryItemCount);
		if (deliveryItemCount > 0)
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew("KClawDeliver_Btn_Text");
			}
			UUIButtonComponent? button2 = GetButton(4);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(true);
			}
		}
		else
		{
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.ShowTextNew("KClawDeliver_Btn_Lack_Text");
			}
			UUIButtonComponent? button3 = GetButton(4);
			if (button3 != null)
			{
				((UUISelectableComponent)button3).SetSelfInteractive(false);
			}
		}
	}

	private int GetDeliveryItemCount()
	{
		int num = 0;
		foreach (int showcaseBindingItemId in DollGrabShowcaseController.Instance.GetShowcaseBindingItemIds())
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(showcaseBindingItemId) > 0)
			{
				num++;
			}
		}
		return num;
	}

	private void RefreshCountText(int count)
	{
		UUIText? text = GetText(7);
		if (text != null)
		{
			text.SetText(count.ToString(), true);
		}
	}

	private void OnClickedConfirmButton()
	{
		if (!IsRequesting)
		{
			IsRequesting = true;
			UUIButtonComponent? button = GetButton(4);
			if (button != null)
			{
				((UUISelectableComponent)button).SetSelfInteractive(false);
			}
			UUIButtonComponent? button2 = GetButton(9);
			if (button2 != null)
			{
				((UUISelectableComponent)button2).SetSelfInteractive(false);
			}
			EventSystem.Instance.Once<bool, bool>(EEventName.OnDollGrabMachineDelivery, OnDollGrabMachineDelivery);
			EventSystem.Instance.Once<bool>(EEventName.OnDollGrabMachineDeliveryFinish, OnDollGrabMachineDeliveryFinish);
			DollGrabShowcaseController.Instance.OnClickDelivery();
		}
	}

	private void OnDollGrabMachineDelivery(bool isAlreadyFirst, bool isComplete)
	{
		IsRequesting = false;
		Refresh();
	}

	private void OnDollGrabMachineDeliveryFinish(bool isSuccess)
	{
		if (isSuccess)
		{
			DollGrabShowcaseController.Instance.StartDollGrabShowcaseViewByDelivery();
			return;
		}
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(true);
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(true);
	}

	private void OnClickedBackButton()
	{
		CloseMe();
	}
}
