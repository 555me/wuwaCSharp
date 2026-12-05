using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShareRewardInfo : UiPanelBase
{
	private enum EChildType
	{
		TxtTip,
		TxtCount,
		Icon
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture))
		};
	}

	public void SetItemInfo(int id, int count)
	{
		GetText(1).SetText(count.ToString(), true);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(id);
		if (itemConfigData != null)
		{
			string icon = itemConfigData.Icon;
			SetTextureByPath(icon, GetTexture(2), null, (bool _) =>
			{
				((UUIItem)GetTexture(2)).SetUIActive(true);
			});
		}
	}
}
