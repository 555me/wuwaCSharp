using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AwardItem : UiPanelBase
{
	private class EComponents
	{
		public const int DefaultBgSprite = 0;

		public const int SelectBgSprite = 1;

		public const int IconTexture = 2;

		public const int CountText = 3;

		public const int MaskSprite = 4;

		public const int ReceivedBgSprite = 5;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(TimePointRewardData data, IntPair rewardItem)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(rewardItem.Item1);
		if (itemConfigData == null)
		{
			return;
		}
		string text = itemConfigData.Icon;
		if (itemConfigData.ItemDataType == InventoryDefine.EItemDataType.PlayerHeadItem)
		{
			Nullable config = ConfigPlayerHeadReById.GetConfig(rewardItem.Item1, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PlayerHeadRe valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.RoleHeadIconCircle;
			}
			if (obj == null)
			{
				obj = text;
			}
			text = (string)obj;
		}
		SetTextureByPath(text, GetTexture(2));
		GetText(3).SetText(rewardItem.Item2.ToString(), true);
	}

	public void RefreshState(TimePointRewardData data)
	{
		bool uIActive = data.RewardState == ETimePointRewardState.Lock;
		bool uIActive2 = data.RewardState == ETimePointRewardState.UnlockAndUnClaimed;
		bool uIActive3 = data.RewardState == ETimePointRewardState.UnlockAndClaimed;
		((UUIItem)GetSprite(0)).SetUIActive(uIActive);
		((UUIItem)GetSprite(1)).SetUIActive(uIActive2);
		((UUIItem)GetSprite(4)).SetUIActive(uIActive3);
		((UUIItem)GetSprite(5)).SetUIActive(uIActive3);
	}
}
