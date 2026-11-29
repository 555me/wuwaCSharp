using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPickRoleItemPanel : UiPanelBase
{
	private int ItemId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickCheck)) };
	}

	public void Refresh(TotalTopUpPickRoleViewModel viewModel)
	{
		if (viewModel.CurrentRoleId <= 0)
		{
			ItemId = viewModel.CurrentItemId;
			CSharpScript.Game.Module.Inventory.ItemConfig? currentSelectItemConfigData = viewModel.CurrentSelectItemConfigData;
			UUIText text = GetText(0);
			TableTextArgNew tableTextArgNew = new TableTextArgNew(currentSelectItemConfigData?.Name);
			LguiUtil.Instance.SetLocalTextNew(text, "Text_ItemNameShowCount_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { tableTextArgNew, viewModel.CurrentItemCount }));
		}
	}

	private void OnClickCheck()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemId, canSkip: false);
	}
}
