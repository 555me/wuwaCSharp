using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Level;

public class PinballLevelInfoScoreItem : UiPanelBase
{
	private enum EComponent
	{
		DoneItem,
		TxtScoreRewardNum,
		TxtScore,
		TxtLightScore,
		BtnIcon,
		SprIconDone,
		TexItemIcon
	}

	private int RewardItemId;

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickIcon));
		BtnBindInfo = list2;
	}

	public void Refresh(IPinballLevelScoreData data)
	{
		TItem tItem = RewardConfig.Instance.GetDropPackagePreviewItemList(data.ConfigDropId)[0];
		int itemId = tItem.ItemData.ItemId;
		int count = tItem.Count;
		RewardItemId = itemId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		SetTextureByPath(itemConfigData.Icon, GetTexture(6));
		GetItem(0).SetUIActive(data.CurScore >= data.ConfigScore);
		((UUIItem)GetSprite(5)).SetUIActive(data.CurScore >= data.ConfigScore);
		GetText(1).SetText(count.ToString(), true);
		GetText(2).SetText(data.ConfigScore.ToString(), true);
		GetText(3).SetText(data.ConfigScore.ToString(), true);
	}

	private void OnClickIcon()
	{
		if (RewardItemId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(RewardItemId);
		}
	}
}
