using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GachaAccumulateRewardItem : GridProxyAbstract<GachaAccumulateRewardItemData>
{
	private GachaAccumulateRewardItemData? Data;

	private CommonItemSmallItemGrid? CommonItemGrid;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		CommonItemGrid = new CommonItemSmallItemGrid();
		CommonItemGrid.CreateThenShowByActor(((UActorComponent)GetItem(5)).GetOwner());
		CommonItemGrid.SetAllowClickBack(isAllow: false);
	}

	public void RefreshSpriteWidth(float width)
	{
		((UUIItem)GetSprite(11)).SetWidth(width);
	}

	private void OnClickButton()
	{
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		if (Data.Data.Status == EGachaAccumulateRewardStatus.CanClaim)
		{
			if (Data.IfSpecial)
			{
				ItemRewardSelectViewOpenParam viewData = new ItemRewardSelectViewOpenParam();
				int configId = Data.Data.GetRewardItemList()[0].ConfigId;
				int giftPackageId = (InventoryConfig.Instance.GetItemConfigData(configId).Parameters.TryGetValue(2, out var value) ? value : 0);
				viewData.GiftPackageId = giftPackageId;
				viewData.AccumulateSourceId = Data.AccumulateId;
				viewData.OnSelectItemCallBack = (int index, int itemId) =>
				{
					//IL_0033: Unknown result type (might be due to invalid IL or missing references)
					UniTaskExtensions.Forget<bool>(GachaAccumulateController.Instance.ClaimAccumulateRewardAsync(Data.AccumulateId, new int[1] { Data.Data.Id }, new int[1] { itemId }));
				};
				UiManager.Instance.CloseView(EUiViewName.GachaAccumulateBonusView, (bool _) =>
				{
					UiManager.Instance.OpenView(EUiViewName.ItemRewardSelectView, viewData);
				});
			}
			else
			{
				List<int> list = GachaAccumulateModel.Instance.GetAccumulateData(Data.AccumulateId).CollectAllClaimableRewardIds();
				UniTaskExtensions.Forget<bool>(GachaAccumulateController.Instance.ClaimAccumulateRewardAsync(Data.AccumulateId, list.ToArray(), Array.Empty<int>()));
			}
		}
		else
		{
			ItemController.Instance.OpenItemTipsByItemId(Data.Data.GetRewardItemList()[0].ConfigId);
		}
	}

	public override void Refresh(GachaAccumulateRewardItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshCanFinishItem(data);
		RefreshFinishItem(data);
		RefreshSelectTag(data);
		RefreshProgressText(data);
		RefreshTextBg(data);
		RefreshItem(data);
		RefreshRedDot(data);
		RefreshSpriteBar(data);
	}

	private void RefreshSpriteBar(GachaAccumulateRewardItemData data)
	{
		UUISprite sprite = GetSprite(11);
		int curGachaNum = GachaAccumulateModel.Instance.GetAccumulateData(data.AccumulateId).CurGachaNum;
		int num = data.Data?.GachaNum ?? 0;
		if (curGachaNum >= num)
		{
			sprite.SetFillAmount(1f);
			return;
		}
		int num2 = data.LastData?.GachaNum ?? 0;
		int num3 = num - num2;
		float num4 = ((num3 != 0) ? ((float)(curGachaNum - num2) / (float)num3) : 0f);
		_003F val = sprite;
		float fillAmount;
		if (num4 < 0f)
		{
			fillAmount = 0f;
		}
		else
		{
			fillAmount = ((num4 > 1f) ? 1f : num4);
		}
		((UUISprite)val).SetFillAmount(fillAmount);
	}

	private void RefreshProgressText(GachaAccumulateRewardItemData data)
	{
		GetText(6).SetText(data.Data.GachaNum.ToString(), true);
	}

	private void RefreshItem(GachaAccumulateRewardItemData data)
	{
		RewardItemData rewardItemData = data.Data.GetRewardItemList()[0];
		TItem data2 = new TItem
		{
			ItemData = new InventoryDefine.GetItemData(rewardItemData.ConfigId, 0),
			Count = rewardItemData.Count
		};
		CommonItemGrid.Refresh(data2);
	}

	private void RefreshTextBg(GachaAccumulateRewardItemData data)
	{
		UUIItem item = GetItem(7);
		UUIItem? item2 = GetItem(8);
		bool flag = data.Data.Status == EGachaAccumulateRewardStatus.Claimed || data.Data.Status == EGachaAccumulateRewardStatus.CanClaim;
		item.SetUIActive(!flag);
		item2.SetUIActive(flag);
	}

	private void RefreshCanFinishItem(GachaAccumulateRewardItemData data)
	{
		bool flag = data.Data.Status == EGachaAccumulateRewardStatus.Claimed || data.Data.Status == EGachaAccumulateRewardStatus.CanClaim;
		GetItem(3).SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		if (data.IfSpecial)
		{
			GetItem(flag ? 3 : 4).SetUIActive(true);
		}
		else
		{
			GetItem(flag ? 1 : 2).SetUIActive(true);
		}
	}

	private void RefreshFinishItem(GachaAccumulateRewardItemData data)
	{
		bool uIActive = data.Data.Status == EGachaAccumulateRewardStatus.Claimed;
		GetItem(14).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		if (data.IfSpecial)
		{
			GetItem(14).SetUIActive(uIActive);
		}
		else
		{
			GetItem(13).SetUIActive(uIActive);
		}
	}

	private void RefreshSelectTag(GachaAccumulateRewardItemData data)
	{
		GetItem(9).SetUIActive(data.IfSpecial);
	}

	private void RefreshRedDot(GachaAccumulateRewardItemData data)
	{
		GetItem(10).SetUIActive(data.Data.Status == EGachaAccumulateRewardStatus.CanClaim);
	}
}
