using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;

public class SkinBuyDetailViewData
{
	private List<RoleSkinData> AllSkinData = new List<RoleSkinData>();

	private List<ShopSkinData> AllGoodsData = new List<ShopSkinData>();

	private int CurrentIndex;

	private string PreviewTitle = "";

	private bool IsActivityReward;

	public static SkinBuyDetailViewData Create(List<ShopSkinData> goodsData)
	{
		SkinBuyDetailViewData skinBuyDetailViewData = new SkinBuyDetailViewData();
		skinBuyDetailViewData.InitData(goodsData);
		return skinBuyDetailViewData;
	}

	public static SkinBuyDetailViewData CreateByRoleSkinData(List<RoleSkinData> skinData)
	{
		SkinBuyDetailViewData skinBuyDetailViewData = new SkinBuyDetailViewData();
		skinBuyDetailViewData.InitDataByRoleSkinData(skinData);
		return skinBuyDetailViewData;
	}

	public void SetPreviewTitle(string title)
	{
		PreviewTitle = title;
	}

	public string GetPreviewTitle()
	{
		return PreviewTitle;
	}

	public void SetIsActivityReward(bool value)
	{
		IsActivityReward = value;
	}

	public bool GetIsActivityReward()
	{
		return IsActivityReward;
	}

	public void SetIndex(int index)
	{
		CurrentIndex = index;
	}

	public int GetIndex()
	{
		return CurrentIndex;
	}

	public TItem[] GetConnectOtherReward()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		RoleSkin value = SkinConfig.Instance.GetRoleSkinConfig(GetCurrentSkinData().GetItemId()).Value;
		InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(value.HeadId, 0);
		TItem item = new TItem(itemData, 0);
		list.Add(item);
		return list.ToArray();
	}

	public void InitDataByRoleSkinData(List<RoleSkinData> skinData)
	{
		AllSkinData = skinData;
	}

	public void InitData(List<ShopSkinData> goodsData)
	{
		AllGoodsData = goodsData;
		AllSkinData = new List<RoleSkinData>();
		foreach (ShopSkinData goodsDatum in goodsData)
		{
			RoleSkinData roleSkinData = RoleSkinModel.Instance.GetRoleSkinData(goodsDatum.GetItemId());
			AllSkinData.Add(roleSkinData);
		}
	}

	public bool CheckIfHaveMutiGood()
	{
		return AllGoodsData.Count > 1;
	}

	public ShopSkinData? GetCurrentGoodsData()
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

	public RoleSkinData GetCurrentSkinData()
	{
		return AllSkinData[CurrentIndex];
	}

	public void SwitchToNextSkinData()
	{
		if (AllSkinData.Count > 1)
		{
			CurrentIndex = (CurrentIndex + 1) % AllSkinData.Count;
		}
	}

	public bool GetIfNeedShowSwitchItem()
	{
		return GetCurrentSkinData().GetSuitWeaponSkinId() > 0;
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

	public bool GetIfHaveSkinNeedRole()
	{
		return GetCurrentSkinData().GetIfHaveRole();
	}
}
