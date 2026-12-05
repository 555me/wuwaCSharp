using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolShopTogItem : GridProxyAbstract<SolarSchoolShopSlotData>
{
	private class EComponent
	{
		public const int Toggle = 0;

		public const int TexIcon = 1;

		public const int TxtPrice = 3;

		public const int TxtOriginalPrice = 4;

		public const int PnlSoldOut = 5;

		public const int SprNum = 6;

		public const int TxtNum = 7;

		public const int PnlContent = 8;

		public const int PnlNone = 9;
	}

	private SolarSchoolShopGoodsData? Data;

	public Action<SolarSchoolShopGoodsData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleChanged));
		BtnBindInfo = list2;
	}

	public override void Refresh(SolarSchoolShopSlotData data, bool isSelected, int gridIndex)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(!data.IsEmpty);
		}
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(!data.IsEmpty);
		}
		UUIItem? item2 = GetItem(9);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsEmpty);
		}
		Nullable val;
		if (data.IsEmpty)
		{
			Data = null;
			UUITexture? texture = GetTexture(1);
			if (texture != null)
			{
				((UUIBatchGeometryRenderable)texture).SetIsGray(false);
			}
			UUIText? text = GetText(3);
			val = ((UUIItem)GetText(3)).changeColor;
			((UUIItem)text).SetChangeColor(false, ref val);
			UUIItem? item3 = GetItem(5);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUISprite? sprite = GetSprite(6);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			UUIText? text2 = GetText(7);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			SetSelectedState(selected: false);
			return;
		}
		SolarSchoolShopGoodsData solarSchoolShopGoodsData = (Data = data.Goods);
		SolarSchoolItem item4 = solarSchoolShopGoodsData.Item;
		SetTextureShowUntilLoaded(item4.Icon, GetTexture(1));
		int price = solarSchoolShopGoodsData.GetPrice();
		UUIText text3 = GetText(3);
		text3.SetText(price.ToString(), true);
		bool flag = SolarSchoolGamePlayModel.Instance.PlayerData.GetAttr(ESolarSchoolSecondAttr.Money) < price;
		bool flag2 = flag;
		val = ((UUIItem)text3).changeColor;
		((UUIItem)text3).SetChangeColor(flag2, ref val);
		UUIText? text4 = GetText(4);
		SolarSchoolShopGoods goods;
		if (text4 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(7, 1);
			defaultInterpolatedStringHandler.AppendLiteral("<s>");
			goods = solarSchoolShopGoodsData.Goods;
			defaultInterpolatedStringHandler.AppendFormatted(goods.Price);
			defaultInterpolatedStringHandler.AppendLiteral("</s>");
			text4.SetText(defaultInterpolatedStringHandler.ToStringAndClear(), true);
		}
		UUIText? text5 = GetText(4);
		if (text5 != null)
		{
			((UUIItem)text5).SetUIActive(solarSchoolShopGoodsData.IsDiscounted());
		}
		UUITexture? texture2 = GetTexture(1);
		if (texture2 != null)
		{
			((UUIBatchGeometryRenderable)texture2).SetIsGray(solarSchoolShopGoodsData.IsSoldOut());
		}
		UUIItem? item5 = GetItem(5);
		if (item5 != null)
		{
			item5.SetUIActive(solarSchoolShopGoodsData.IsSoldOut());
		}
		UUISprite? sprite2 = GetSprite(6);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(solarSchoolShopGoodsData.IsDiscounted());
		}
		UUIText? text6 = GetText(7);
		if (text6 != null)
		{
			((UUIItem)text6).SetUIActive(solarSchoolShopGoodsData.IsDiscounted());
		}
		if (solarSchoolShopGoodsData.IsDiscounted())
		{
			goods = solarSchoolShopGoodsData.Goods;
			int value = 100 - goods.Discount / 10;
			UUIText? text7 = GetText(7);
			if (text7 != null)
			{
				text7.SetText($"-{value}%", true);
			}
		}
		SetSelectedState(isSelected);
	}

	public override void Clear()
	{
		Data = null;
	}

	public override object GetKey(SolarSchoolShopSlotData data, int displayIndex)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolShopGoodsData? goods = data.Goods;
		int num;
		if (goods == null)
		{
			num = -displayIndex - 1;
		}
		else
		{
			SolarSchoolShopGoods goods2 = goods.Goods;
			num = goods2.Id;
		}
		return num;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	private void OnToggleChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			ClickCallback?.Invoke(Data);
		}
	}

	private void SetSelectedState(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}
}
