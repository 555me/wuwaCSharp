using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;
using UnrealEngine;

public class SettingGridBig : SettingGridBase
{
	private enum EComponentBig
	{
		TextureIcon,
		TextName,
		TextureAdd,
		TextureDelete,
		BtnSwitch
	}

	private InventoryDefine.IManageConfigSettingGridData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickedSwitch));
		BtnBindInfo = list2;
	}

	public override void Refresh(InventoryDefine.IManageConfigSettingGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (!CheckShow())
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		if (data.IsEmpty)
		{
			SetEmptyState();
			return;
		}
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(data.IsEditing);
		if (data.IsAdd)
		{
			SetAddState();
		}
		else
		{
			SetNormalState();
		}
	}

	private bool CheckShow()
	{
		InventoryDefine.IManageConfigSettingGridData data = Data;
		if (data.IsFirst)
		{
			if (!data.IsEditing)
			{
				if (data.IsEmpty)
				{
					return !data.IsEditing;
				}
				return false;
			}
			return true;
		}
		if (!data.IsSelect)
		{
			return false;
		}
		return true;
	}

	private void SetEmptyState()
	{
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(3)).SetUIActive(false);
		((UUIItem)GetTexture(0)).SetUIActive(false);
		((UUISelectableComponent)GetButton(4)).SetSelfInteractive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PhantomProject_EmptyChose");
	}

	private void SetAddState()
	{
		((UUIItem)GetTexture(2)).SetUIActive(true);
		((UUIItem)GetTexture(3)).SetUIActive(false);
		((UUIItem)GetTexture(0)).SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "PhantomProject_AddChose");
	}

	private void SetNormalState()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.IManageConfigSettingGridData data = Data;
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((UUIItem)GetTexture(3)).SetUIActive(data.IsEditing);
		FilterRule value = FilterConfig.Instance.GetFilterRuleConfig(data.RuleId).Value;
		int filterType = value.FilterType;
		FilterItemData filterItemData = FilterModel.Instance.GetFilterDataFuncByFilterType((FilterDefine.EFilterType)filterType)(new int[1] { data.Value })[0];
		GetText(1).SetText(filterItemData.Content ?? "", true);
		SetIcon(filterItemData);
	}

	private void SetIcon(FilterItemData filterData)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		string iconPath = filterData.GetIconPath();
		UUITexture texture = GetTexture(0);
		if (StringUtils.IsBlank(iconPath))
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetTextureByPath(iconPath, texture);
		bool needChangeColor = filterData.NeedChangeColor;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(needChangeColor, ref val);
	}

	private void OnClickedSwitch()
	{
		if (CallbackOnClicked != null && Data != null)
		{
			CallbackOnClicked(Data, Data.IsAdd);
		}
	}
}
