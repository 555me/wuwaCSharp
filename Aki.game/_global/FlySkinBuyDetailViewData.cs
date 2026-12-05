using System.Collections.Generic;
using CSharpScript.Game.Module.PayShop;

public class FlySkinBuyDetailViewData
{
	private List<FlySkinData> AllSoarWingSkinData = new List<FlySkinData>();

	private List<FlySkinData> AllParaglidingSkinData = new List<FlySkinData>();

	private List<ShopFlySkinData> AllGoodsData = new List<ShopFlySkinData>();

	private int CurrentIndex;

	private string PreviewTitle = "";

	public static FlySkinBuyDetailViewData Create(List<ShopFlySkinData> goodsData)
	{
		FlySkinBuyDetailViewData flySkinBuyDetailViewData = new FlySkinBuyDetailViewData();
		flySkinBuyDetailViewData.InitData(goodsData);
		return flySkinBuyDetailViewData;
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

	public void InitData(List<ShopFlySkinData> goodsData)
	{
		AllGoodsData = goodsData;
		AllSoarWingSkinData = new List<FlySkinData>();
		AllParaglidingSkinData = new List<FlySkinData>();
		foreach (ShopFlySkinData goodsDatum in goodsData)
		{
			FlySkinData flySkinData = FlySkinModel.Instance.GetFlySkinData(goodsDatum.GetSoarWingSkinId());
			AllSoarWingSkinData.Add(flySkinData);
			flySkinData = FlySkinModel.Instance.GetFlySkinData(goodsDatum.GetParaglidingSkinId());
			AllParaglidingSkinData.Add(flySkinData);
		}
	}

	public bool CheckIfHaveMutiGood()
	{
		return AllGoodsData.Count > 1;
	}

	public ShopFlySkinData? GetCurrentGoodsData()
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

	public FlySkinData GetCurrentSkinData(EFlySkinType flySkinType)
	{
		if (flySkinType == EFlySkinType.SoarWing)
		{
			return AllSoarWingSkinData[CurrentIndex];
		}
		return AllParaglidingSkinData[CurrentIndex];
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
