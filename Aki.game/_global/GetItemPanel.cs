using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class GetItemPanel : UiPanelBase
{
	private enum EGetItemPanelComponents
	{
		ButtonReward,
		TextureIcon,
		TextNum
	}

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnItemButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		((UUIItem)GetTexture(1)).SetUIActive(false);
	}

	private void OnItemButtonClick()
	{
		if (ItemId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}

	public void Refresh(int itemId, int count)
	{
		ItemId = itemId;
		UUITexture textureIcon = GetTexture(1);
		SetItemIcon(textureIcon, itemId, null, (bool _) =>
		{
			((UUIItem)textureIcon).SetUIActive(true);
		});
		UUIText text = GetText(2);
		LguiUtil.Instance.SetLocalTextNew(text, "Text_RoleCount_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(count.ToString()));
	}
}
