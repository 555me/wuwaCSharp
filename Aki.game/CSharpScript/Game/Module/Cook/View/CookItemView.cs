using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class CookItemView : GridProxyAbstract<ICookItemData>
{
	private enum ECookItemDefine
	{
		CookExtendToggle = 6,
		LockItem,
		ShadowItem,
		NewItem,
		QualitySprite,
		IconTexture,
		TxtName,
		RedDotItem
	}

	private ICookingData? ItemData;

	private IMachiningData? MachiningItemData;

	private Action<ICookingData>? OnCookingClickedCallback;

	private Action<IMachiningData>? OnMachiningClickedCallback;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (6, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (6, new Action<EToggleState>(OnItemButtonClicked));
		BtnBindInfo = list2;
	}

	public override void Refresh(ICookItemData data, bool isSelected, int gridIndex)
	{
		if (data is ICookingData data2)
		{
			Refresh(data2, isSelected, gridIndex);
		}
		else if (data is IMachiningData data3)
		{
			Refresh(data3, isSelected, gridIndex);
		}
	}

	public void Refresh(ICookingData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		RefreshQuality();
		RefreshIcon();
		RefreshLock();
		RefreshShadow();
		RefreshNew();
		RefreshName();
		Selected(isSelected, fire: false);
	}

	public void Refresh(IMachiningData data, bool isSelected, int gridIndex)
	{
		MachiningItemData = data;
		RefreshQuality();
		RefreshIcon();
		RefreshLock();
		RefreshShadow();
		RefreshNew();
		RefreshName();
		Selected(isSelected, fire: false);
	}

	private void RefreshQuality()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData != null)
		{
			if (ItemData.MainType == ECookListType.Cooking)
			{
				if (ItemData.SubType == ESubCookDataType.CookFood)
				{
					CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(ItemData.ItemId);
					SetItemQualityIcon(GetSprite(10), cookFormulaById.FoodItemId, null, (EQualityIconType)0);
				}
				else
				{
					SetItemQualityIcon(GetSprite(10), ItemData.ItemId, null, (EQualityIconType)0);
				}
			}
		}
		else if (MachiningItemData != null)
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(MachiningItemData.ItemId);
			SetItemQualityIcon(GetSprite(10), cookProcessedById.FinalItemId, null, (EQualityIconType)0);
		}
	}

	private void RefreshIcon()
	{
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData != null)
		{
			if (ItemData.MainType == ECookListType.Cooking)
			{
				if (ItemData.SubType == ESubCookDataType.CookFood)
				{
					CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(ItemData.ItemId);
					SetItemIcon(GetTexture(11), cookFormulaById.FoodItemId);
				}
				else
				{
					SetItemIcon(GetTexture(11), ItemData.ItemId);
				}
			}
		}
		else if (MachiningItemData != null)
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(MachiningItemData.ItemId);
			SetItemIcon(GetTexture(11), cookProcessedById.FinalItemId);
		}
	}

	private void RefreshName()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (ItemData != null)
		{
			if (ItemData.MainType == ECookListType.Cooking)
			{
				CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(ItemData.ItemId);
				LguiUtil.Instance.SetLocalTextNew(GetText(12), cookFormulaById.Name);
			}
		}
		else if (MachiningItemData != null)
		{
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(MachiningItemData.ItemId);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), cookProcessedById.Name);
		}
	}

	private void RefreshLock()
	{
		if (MachiningItemData != null)
		{
			GetItem(7).SetUIActive(!MachiningItemData.IsUnLock);
		}
		else if (ItemData != null)
		{
			GetItem(7).SetUIActive(!ItemData.IsUnLock);
		}
	}

	private void RefreshShadow()
	{
		if (MachiningItemData != null)
		{
			bool flag = CookController.Instance.CheckCanProcessed(MachiningItemData.ItemId) && MachiningItemData.IsUnLock;
			GetItem(8).SetUIActive(!flag);
		}
		else if (ItemData != null)
		{
			if (ItemData.SubType == ESubCookDataType.CookMenu)
			{
				GetItem(8).SetUIActive(false);
				return;
			}
			bool flag2 = CookController.Instance.CheckCanCook(ItemData.ItemId);
			GetItem(8).SetUIActive(!flag2);
		}
	}

	private void RefreshNew()
	{
		if (ItemData != null)
		{
			GetItem(9).SetUIActive(ItemData.IsNew);
		}
		else if (MachiningItemData != null)
		{
			GetItem(9).SetUIActive(MachiningItemData.IsNew);
		}
	}

	public void BindOnClickedCallback(Action<ICookingData> onItemButtonClicked)
	{
		OnCookingClickedCallback = onItemButtonClicked;
	}

	public void BindOnClickedCallback(Action<IMachiningData> onItemButtonClicked)
	{
		OnMachiningClickedCallback = onItemButtonClicked;
	}

	public override void OnSelected(bool fireEvent)
	{
		Selected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		Selected(bSelected: false);
	}

	private void Selected(bool bSelected, bool fire = true)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle extendToggle = GetExtendToggle(6);
		if (bSelected)
		{
			extendToggle.SetToggleState((EToggleState)1, fire, false, false);
		}
		else
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	private void OnItemButtonClicked(EToggleState state)
	{
		if (ItemData != null && OnCookingClickedCallback != null)
		{
			OnCookingClickedCallback(ItemData);
			RefreshNew();
		}
		else if (MachiningItemData != null && OnMachiningClickedCallback != null)
		{
			OnMachiningClickedCallback(MachiningItemData);
			RefreshNew();
		}
	}
}
