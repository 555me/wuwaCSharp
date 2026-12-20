using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LeftMechaItem : UiPanelBase
{
	private enum EComponent
	{
		TexRole,
		SprDiscount,
		SprTimeBg,
		TxtTime,
		TxtDiscount
	}

	public LeftMechaItem(UUIItem? item = null)
	{
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
	}

	public void Refresh(ShopMechaSkinData? data)
	{
		if (data != null)
		{
			TrySetTextureByPath(data.GetPreviewTextureInPayShopDetail(), GetTexture(0));
			string discountText = data.GetDiscountText();
			((UUIItem)GetSprite(1)).SetUIActive(discountText != "");
			((UUIItem)GetText(4)).SetUIActive(discountText != "");
			if (discountText != "")
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(4), discountText);
			}
			RefreshDiscountTime(data);
		}
	}

	public void RefreshPreview(string texturePath)
	{
		TrySetTextureByPath(string.IsNullOrWhiteSpace(texturePath) ? null : texturePath, GetTexture(0));
		((UUIItem)GetSprite(1)).SetUIActive(false);
		((UUIItem)GetSprite(2)).SetUIActive(false);
	}

	private void RefreshDiscountTime(ShopMechaSkinData data)
	{
		PayShopGoods currentGoodsData = data.GetCurrentGoodsData();
		IPayShowCountDownRemainTime val;
		if (currentGoodsData.IsDirect())
		{
			val = (currentGoodsData.InUnPermanentSellTime() ? currentGoodsData.GetEndTimeRemainData() : null);
		}
		else
		{
			object? discountTimeData = data.GetDiscountTimeData();
			val = (IPayShowCountDownRemainTime)((discountTimeData is IPayShowCountDownRemainTime) ? discountTimeData : null);
		}
		if (val == null)
		{
			((UUIItem)GetSprite(2)).SetUIActive(false);
			return;
		}
		((UUIItem)GetSprite(2)).SetUIActive(true);
		if (val is PayShowCountDownRemainTime<string> val2)
		{
			UUIText? text = GetText(3);
			if (text != null)
			{
				text.SetText(val2.Value, true);
			}
		}
		else
		{
			IRemainTime val3 = (IRemainTime)(object)((val is IRemainTime) ? val : null);
			if (val3 != null)
			{
				LguiUtil.Instance.SetLocalText(GetText(3), val3.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val3.TimeValue));
			}
		}
	}
}
