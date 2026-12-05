using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Cook.View;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook;

public class SvInfo : UiPanelBase
{
	private GenericLayoutNew<MachiningClueItem>? InventoryViewComponent;

	private object? ItemData;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		InventoryViewComponent = new GenericLayoutNew<MachiningClueItem>((UUILayoutBase)(object)GetVerticalLayout(6), InitMachining);
		((UUIItem)GetText(3)).SetUIActive(false);
		AddEventListener();
		GetItem(1).SetUIActive(false);
		((UUIItem)GetText(3)).SetUIActive(true);
	}

	protected override void OnBeforeDestroy()
	{
		InventoryViewComponent = null;
		ItemData = null;
		RemoveEventListener();
	}

	private void AddEventListener()
	{
	}

	private void RemoveEventListener()
	{
	}

	private ILayoutItem<MachiningClueItem>? InitMachining(object? data, UUIItem uiItem, int index)
	{
		if (!(data is IMachiningClueData machiningClueData))
		{
			return null;
		}
		MachiningClueItem machiningClueItem = new MachiningClueItem(uiItem);
		machiningClueItem.Update(machiningClueData.IsUnlock, machiningClueData.ContentText);
		return new LayoutItem<MachiningClueItem>
		{
			Key = index,
			Value = machiningClueItem
		};
	}

	public void SetTypeName(string? tag = null)
	{
		UUIText text = GetText(0);
		if (tag != null)
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText(tag, true);
		}
		else
		{
			((UUIItem)text).SetUIActive(false);
		}
	}

	public void RefreshCooking(ICookingData data, int times)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (CheckDataValid(data))
		{
			if (ItemData != null && ((ICookItemData)ItemData).ItemId != data.ItemId)
			{
				CookModel.Instance.CurrentCookRoleId = null;
			}
			ItemData = data;
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(data.ItemId);
			string itemAttributeDesc = ItemConfig.Instance.GetItemAttributeDesc(data.DataId);
			string text = (string.IsNullOrEmpty(cookFormulaById.FoodBackground) ? "" : CookConfig.Instance.GetLocalText(cookFormulaById.FoodBackground));
			InventoryViewComponent.SetActive(bActive: false);
			((UUIItem)GetText(3)).SetUIActive(true);
			GetText(3).SetText(itemAttributeDesc, true);
			GetText(5).SetText(text, true);
		}
	}

	private bool CheckDataValid(object itemData)
	{
		if (itemData == null)
		{
			Log.Instance.Error((ELogModule)166, (ELogAuthor)50, "缺少itemData数据", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	public void RefreshMachining(IMachiningData data)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckDataValid(data))
		{
			return;
		}
		ItemData = data;
		InventoryViewComponent.SetActive(bActive: true);
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(data.ItemId);
		Nullable config = ConfigItemInfoById.GetConfig(cookProcessedById.FinalItemId, true);
		CookConfig instance = CookConfig.Instance;
		ItemInfo value = config.Value;
		string localText = instance.GetLocalText(value.BgDescription);
		((UUIItem)GetText(3)).SetUIActive(false);
		GetText(5).SetText(localText, true);
		List<IMachiningClueData> list = new List<IMachiningClueData>();
		for (int i = 0; i < cookProcessedById.InterationIdLength; i++)
		{
			int num = cookProcessedById.InterationId(i);
			CookProcessMsg cookProcessMsgById = CookConfig.Instance.GetCookProcessMsgById(num);
			if (data.InteractiveList.Contains(num))
			{
				string localText2 = CookConfig.Instance.GetLocalText(cookProcessMsgById.Introduce);
				list.Add(new MachiningClueData
				{
					IsUnlock = true,
					ContentText = localText2
				});
			}
			else
			{
				string localText3 = CookConfig.Instance.GetLocalText(cookProcessMsgById.Description);
				list.Add(new MachiningClueData
				{
					IsUnlock = false,
					ContentText = localText3
				});
			}
		}
		InventoryViewComponent.RebuildLayoutByDataNew(list);
	}
}
