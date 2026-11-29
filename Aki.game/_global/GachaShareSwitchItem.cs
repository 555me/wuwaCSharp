using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GachaShareSwitchItem : GridProxyAbstract<GachaShareSwitchData>
{
	private enum EComponents
	{
		Toggle,
		DefaultIcon,
		WeaponIcon,
		RoleIcon
	}

	private GachaShareSwitchData? SwitchData;

	private Action<GachaShareSwitchData, int>? ToggleClickCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIItem)),
			(2, typeof(UUITexture)),
			(3, typeof(UUITexture))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState obj)
	{
		if (ToggleClickCb != null)
		{
			ToggleClickCb(SwitchData, GridIndex);
		}
	}

	public void SetToggleClickCallback(Action<GachaShareSwitchData, int> cb)
	{
		ToggleClickCb = cb;
	}

	public override void Refresh(GachaShareSwitchData switchData, bool isSelected, int gridIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		SwitchData = switchData;
		GridIndex = gridIndex;
		if (switchData.TenGachaInfo != null)
		{
			GetItem(1).SetUIActive(true);
			((UUIItem)GetTexture(3)).SetUIActive(false);
			((UUIItem)GetTexture(2)).SetUIActive(false);
			return;
		}
		int itemId = switchData.GachaInfo.Proto_GachaReward.ItemId;
		GetItem(1).SetUIActive(false);
		InventoryDefine.EItemDataType itemIdType = GachaConfig.Instance.GetItemIdType(itemId);
		((UUIItem)GetTexture(3)).SetUIActive(itemIdType == InventoryDefine.EItemDataType.RoleItem);
		((UUIItem)GetTexture(2)).SetUIActive(itemIdType == InventoryDefine.EItemDataType.WeaponItem);
		switch (itemIdType)
		{
		case InventoryDefine.EItemDataType.RoleItem:
		{
			RoleInfo value2 = RoleConfig.Instance.GetRoleConfig(itemId).Value;
			string card = value2.Card;
			SetTextureByPath(card, GetTexture(3));
			break;
		}
		case InventoryDefine.EItemDataType.WeaponItem:
		{
			WeaponConf value = WeaponConfig.Instance.GetWeaponConfigByItemId(itemId).Value;
			string icon = value.Icon;
			SetTextureByPath(icon, GetTexture(2));
			break;
		}
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, false, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}
}
