using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class CumulativePayShopContentPanel : UiPanelBase
{
	private enum EComponents
	{
		BtnItem
	}

	private PayShopCheckBtnItem? CheckBtnItem;

	private bool CheckBtnVisible;

	private int PreviewItemConfigId;

	private void OnPreviewCheckClick()
	{
		PayShopUtil.OpenItemPreview(InventoryConfig.Instance.GetItemDataTypeByConfigId(PreviewItemConfigId), PreviewItemConfigId);
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ApplyCheckButtonState();
	}

	public void SetCheckButtonVisible(bool active)
	{
		CheckBtnVisible = active;
		ApplyCheckButtonState();
	}

	public void RefreshCheckButtonVisibility(int itemConfigId)
	{
		PreviewItemConfigId = itemConfigId;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemConfigId);
		SetCheckButtonVisible(PayShopDefine.PayShopNeedCheckBtnItemTypeSet.Contains(itemDataTypeByConfigId));
	}

	private void ApplyCheckButtonState()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckBtnVisible)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		UUIItem? item2 = GetItem(0);
		AActor val = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return;
		}
		if (CheckBtnItem == null)
		{
			CheckBtnItem = new PayShopCheckBtnItem();
			UniTaskExtensions.ContinueWith(CheckBtnItem.CreateByActorAsync(val), (Action)(() =>
			{
				CheckBtnItem.SetCallback(OnPreviewCheckClick);
				UUIItem? item4 = GetItem(0);
				if (item4 != null)
				{
					item4.SetUIActive(CheckBtnVisible);
				}
			}));
		}
		else
		{
			UUIItem? item3 = GetItem(0);
			if (item3 != null)
			{
				item3.SetUIActive(true);
			}
		}
	}
}
