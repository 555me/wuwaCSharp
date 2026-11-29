using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Item;

internal class ItemSelectRewardItem : GridProxyAbstract<ItemSelectRewardItemData>
{
	public ItemSelectRewardItemData? Data;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	private void OnClickToggle(EToggleState state)
	{
		Data.OnClickToggleCallBack(Data.Index);
	}

	public override void Refresh(ItemSelectRewardItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshToggle(data);
		RefreshTexture(data);
		RefreshNameText(data);
		RefreshDoneItem(data);
		RefreshLimitInfoText(data);
	}

	private void RefreshToggle(ItemSelectRewardItemData data)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(data.SelectState ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private void RefreshTexture(ItemSelectRewardItemData data)
	{
		UUITexture texture = GetTexture(1);
		SetItemIcon(texture, data.ItemId);
	}

	private void RefreshNameText(ItemSelectRewardItemData data)
	{
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data.ItemId);
		GetText(2).ShowTextNew(itemConfigData.Name);
	}

	private bool IfHaveRoleCallBackItemNeedRole(int itemId)
	{
		int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(itemId);
		if (resonantItemRoleId == null)
		{
			return false;
		}
		int id = resonantItemRoleId[0];
		if (RoleModel.Instance.GetRoleInstanceById(id) == null)
		{
			return false;
		}
		return true;
	}

	private void RefreshDoneItem(ItemSelectRewardItemData data)
	{
		GetItem(3).SetUIActive(!IfHaveRoleCallBackItemNeedRole(data.ItemId));
	}

	private void RefreshLimitInfoText(ItemSelectRewardItemData data)
	{
		int num = 0;
		int num2 = data.LimitInfo?.LimitNum ?? 0;
		if (data.LimitInfo != null)
		{
			foreach (ResonantChainOptionLimitItemInfo itemInfo in data.LimitInfo.ItemInfos)
			{
				if (itemInfo.ItemId == data.ItemId)
				{
					num = itemInfo.Count;
					break;
				}
			}
		}
		int num3 = num2 - num;
		string textStringId = ((num3 > 0) ? "ResonantChainOptionLimitInfoTextNormal" : "ResonantChainOptionLimitInfoTextMax");
		LguiUtil.Instance.SetLocalTextNew(GetText(4), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, num2 }));
	}
}
