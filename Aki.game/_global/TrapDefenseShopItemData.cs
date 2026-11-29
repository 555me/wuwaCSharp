using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopItemData : ITrapDefenseShopGoods
{
	public TrapDefenseItem Config;

	public int PurchaseLimit;

	public int Stock;

	public TrapDefenseBattleItemData? BattleItemData;

	public int Id { get; set; }

	public int? OriginalPrice { get; set; }

	public int CurrentPrice { get; set; }

	public string[]? DescArgs { get; set; }

	public ETrapDefenseShopGoodsType Type { get; set; }

	public int QualityId { get; set; } = 1;

	public string Name { get; set; }

	public string Desc { get; set; }

	public string Icon { get; set; }

	public int CanPurchaseNum
	{
		get
		{
			int val = (int)Math.Floor((float)TrapDefenseModel.Instance.BattleData.GetGoldNum() / (float)((CurrentPrice == 0) ? 1 : CurrentPrice));
			int val2 = BattleItemData.LimitCount - BattleItemData.InventoryCount;
			return Math.Min(Math.Min(val, val2), Stock);
		}
	}

	public bool InventoryCountReachLimit => BattleItemData.InventoryCount >= BattleItemData.LimitCount;

	public bool Disable
	{
		get
		{
			if (!InventoryCountReachLimit)
			{
				return Stock <= 0;
			}
			return true;
		}
	}

	public ETrapDefenseShopGoodsUnavailableReason DisableReason
	{
		get
		{
			if (InventoryCountReachLimit)
			{
				return ETrapDefenseShopGoodsUnavailableReason.InventoryCountReachLimit;
			}
			if (Stock <= 0)
			{
				return ETrapDefenseShopGoodsUnavailableReason.SoldOut;
			}
			return ETrapDefenseShopGoodsUnavailableReason.None;
		}
	}

	public Func<PropMediumItemGrid> GetItemGridParam { get; set; }

	public static TrapDefenseShopItemData Create(TrapDefenseShopProductPbInfo serverData)
	{
		TrapDefenseShopItemData trapDefenseShopItemData = new TrapDefenseShopItemData();
		trapDefenseShopItemData.Init(serverData);
		return trapDefenseShopItemData;
	}

	public void Update(TrapDefenseShopProductPbInfo serverData)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, TrapDefenseBattleItemData> itemMap = TrapDefenseModel.Instance.BattleInventoryData.ItemMap;
		TrapDefenseShopItemPbInfo itemPbInfo = serverData.ItemPbInfo;
		if (!itemMap.TryGetValue((itemPbInfo != null) ? itemPbInfo.ItemConfigId : 0, out TrapDefenseBattleItemData value))
		{
			BattleItemData = null;
			return;
		}
		BattleItemData = value;
		Config = BattleItemData.Config;
		Id = Config.Id;
		Name = Config.Name;
		Desc = Config.Desc;
		Icon = Config.Icon;
		QualityId = Config.Quality;
		OriginalPrice = serverData.OriginalPrice;
		CurrentPrice = serverData.DiscountPrice;
		TrapDefenseShopItemPbInfo itemPbInfo2 = serverData.ItemPbInfo;
		Stock = ((itemPbInfo2 != null) ? itemPbInfo2.StockCount : 0);
	}

	private PropMediumItemGrid BuildItemGridParam()
	{
		return new PropMediumItemGrid
		{
			ItemPrice = new MediumItemPrice
			{
				CurPrice = CurrentPrice,
				OriginalPrice = OriginalPrice
			},
			IconPath = Icon,
			QualityId = QualityId,
			IsDisable = Disable
		};
	}

	private void Init(TrapDefenseShopProductPbInfo serverData)
	{
		GetItemGridParam = BuildItemGridParam;
		Update(serverData);
	}
}
