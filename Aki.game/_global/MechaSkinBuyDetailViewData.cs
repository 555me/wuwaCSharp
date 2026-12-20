using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;

public class MechaSkinBuyDetailViewData
{
	private List<MechaSkinData> AllSkinData = new List<MechaSkinData>();

	private List<ShopMechaSkinData> AllGoodsData = new List<ShopMechaSkinData>();

	private int CurrentIndex;

	private string PreviewTitle = "";

	public static MechaSkinBuyDetailViewData Create(List<ShopMechaSkinData> goodsData)
	{
		MechaSkinBuyDetailViewData mechaSkinBuyDetailViewData = new MechaSkinBuyDetailViewData();
		mechaSkinBuyDetailViewData.InitData(goodsData);
		return mechaSkinBuyDetailViewData;
	}

	public void SetPreviewTitle(string title)
	{
		PreviewTitle = title;
	}

	public string GetPreviewTitle()
	{
		return PreviewTitle;
	}

	public void SetIndex(int index)
	{
		CurrentIndex = index;
	}

	public void InitData(List<ShopMechaSkinData> goodsData)
	{
		AllGoodsData = goodsData;
		AllSkinData = new List<MechaSkinData>();
	}

	public bool CheckIfHaveMutiGood()
	{
		return AllGoodsData.Count > 1;
	}

	public ShopMechaSkinData? GetCurrentGoodsData()
	{
		if (AllGoodsData.Count == 0)
		{
			return null;
		}
		return AllGoodsData[CurrentIndex];
	}

	public void SwitchToNextGoods()
	{
		CurrentIndex++;
		if (CurrentIndex > AllGoodsData.Count - 1)
		{
			CurrentIndex = 0;
		}
	}

	public void SwitchToPreGoods()
	{
		CurrentIndex--;
		if (CurrentIndex < 0)
		{
			CurrentIndex = AllGoodsData.Count - 1;
		}
	}

	public MechaSkinData GetCurrentSkinData()
	{
		return AllSkinData[CurrentIndex];
	}

	public string GetDiscountText()
	{
		if (GetCurrentGoodsData() == null)
		{
			return "";
		}
		return GetCurrentGoodsData().GetDiscountText();
	}

	public object? GetDiscountTimeData()
	{
		if (GetCurrentGoodsData() == null)
		{
			return null;
		}
		return GetCurrentGoodsData().GetDiscountTimeData();
	}

	public bool GetIfDirect()
	{
		if (GetCurrentGoodsData() == null)
		{
			return false;
		}
		return GetCurrentGoodsData().GetIfDirect();
	}

	public IPriceData? GetPriceData()
	{
		if (GetCurrentGoodsData() == null)
		{
			return null;
		}
		return GetCurrentGoodsData().GetPriceData();
	}

	public string GetDirectPriceText()
	{
		if (GetCurrentGoodsData() == null)
		{
			return "";
		}
		return GetCurrentGoodsData().GetDirectPriceText();
	}
}
