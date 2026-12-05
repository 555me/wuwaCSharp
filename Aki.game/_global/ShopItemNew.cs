using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShopItemNew : GridProxyAbstract<ShopItemFullInfo>
{
	private enum EShopItemNewDefine
	{
		QualitySprite = 0,
		TextureIcon = 1,
		TxtName = 2,
		PanelName = 3,
		Toggle = 4,
		SoldOutSprite = 10,
		LockSprite = 11
	}

	public ShopItemFullInfo? ItemInfo;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIExtendToggle)),
			(10, typeof(UUISprite)),
			(11, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (4, new Action<EToggleState>(ButtonClick)) };
	}

	public void UpdateItem(ShopItemFullInfo data)
	{
		if (data != null)
		{
			RootItem.SetAsLastHierarchy();
			ItemInfo = data;
			SetItemQualityIcon(GetSprite(0), ItemInfo.ItemId, null, (EQualityIconType)0);
			SetItemIcon(GetTexture(1), ItemInfo.ItemId);
			ItemConfig itemInfo = ItemInfo.ItemInfo;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), itemInfo.Name);
			((UUIItem)GetSprite(10)).SetUIActive(ItemInfo.IsSoldOut());
			((UUIItem)GetSprite(11)).SetUIActive(ItemInfo.IsLocked);
		}
	}

	private void ButtonClick(EToggleState toggleState)
	{
		ShopModel.Instance.OpenItemInfo = ItemInfo;
		EventSystem.Instance.Emit(EEventName.OpenItemInfo);
	}

	public override void OnSelected(bool fireEvent)
	{
		if (fireEvent)
		{
			ButtonClick((EToggleState)1);
		}
	}

	public override void Refresh(ShopItemFullInfo data, bool isSelected, int gridIndex)
	{
		UpdateItem(data);
	}
}
