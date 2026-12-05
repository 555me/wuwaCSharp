using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingTechCostItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TipsText = 0;

		public const int CostText = 1;

		public const int Texture = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshCost(int itemId, int costNum, bool setColor = true)
	{
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData != null)
		{
			SetTextureByPath(itemConfigData.IconSmall, GetTexture(2));
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			string text = "";
			if (setColor)
			{
				text = ((itemCountByConfigId >= costNum) ? StringUtils.Format("<color=#81764c>{0}</color>", new string[1] { costNum.ToString() }) : StringUtils.Format("<color=#c25757>{0}</color>", new string[1] { costNum.ToString() }));
			}
			else
			{
				text = costNum.ToString();
			}
			GetText(1).SetText(text, true);
		}
	}
}
