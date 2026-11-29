using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchGoodsItem : GridProxyAbstract<FloroRanchShopItemDataBase>
{
	private class EComponentDefine
	{
		public const int Toggle = 0;

		public const int GoodsItem = 1;

		public const int GoodsIconTexture = 2;

		public const int GoodsQualitySprite = 3;

		public const int PriceIconTexture = 4;

		public const int CurPrice = 5;

		public const int OldPrice = 6;

		public const int RedDot = 7;

		public const int SoldMask = 8;

		public const int ToyRaceItem = 9;

		public const int ToyRaceIcon = 10;

		public const int ItemPhantomIcon = 11;

		public const int RecommendSprite = 12;
	}

	public FloroRanchShopItemDataBase Data;

	private Action<FloroRanchShopItemDataBase>? ClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUITexture));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickGoodsItem));
		BtnBindInfo = list2;
	}

	public override void Refresh(FloroRanchShopItemDataBase data, bool isSelected, int gridIndex)
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Invalid comparison between Unknown and I4
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Invalid comparison between Unknown and I4
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetTextureByPath(Data.GetIcon(), GetTexture(2));
		FloroRanchRarityData qualityData = Data.GetQualityData();
		SetSpriteByPath(qualityData.GetRarityShopItemBg(), GetSprite(3), setSize: true);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(Data.GetIsSpecialPhantom());
		}
		FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
		SetTextureByPath(diamondData.ConfigData.GetSmallIcon(), GetTexture(4));
		int price = Data.Price;
		bool flag = diamondData.GetAmount() >= price;
		UUIText text = GetText(5);
		text.SetText(price.ToString(), true);
		bool flag2 = !flag;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag2, ref val);
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(9);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		if ((int)data.Type == 2)
		{
			FloroRanchRaceData toyRaceData = data.GetToyRaceData();
			if (toyRaceData != null)
			{
				SetTextureByPath(toyRaceData.SmallIcon, GetTexture(10));
				UUIItem? item4 = GetItem(9);
				if (item4 != null)
				{
					item4.SetUIActive(true);
				}
			}
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(Data.IsSold);
		}
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return;
		}
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		EFloroRanchCardType? eFloroRanchCardType = null;
		if ((int)data.Type == 2)
		{
			eFloroRanchCardType = EFloroRanchCardType.Toy;
		}
		else if ((int)data.Type == 0)
		{
			eFloroRanchCardType = EFloroRanchCardType.Phantom;
		}
		bool num = eFloroRanchCardType.HasValue && currentActivityData.IsSubDungeonRecommendItem(subInstanceId, data.Id, eFloroRanchCardType.Value);
		UUISprite sprite = GetSprite(12);
		if (!num)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	public void BindClickCallback(Action<FloroRanchShopItemDataBase> callback)
	{
		ClickCallback = callback;
	}

	private void OnClickGoodsItem(EToggleState toggleState)
	{
		ClickCallback?.Invoke(Data);
	}

	public void SetSelectState(bool isSelect)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelect ? 1 : 0), false, false, false);
		}
	}
}
