using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopBuffData : ITrapDefenseShopGoods
{
	public TrapDefenseBdBuff Config;

	public int PurchaseLimit;

	public TrapDefenseBdBuffData? BdBuffData;

	public bool IsSold;

	public int Id { get; set; }

	public int? OriginalPrice { get; set; }

	public int CurrentPrice { get; set; }

	public ETrapDefenseShopGoodsType Type { get; set; } = ETrapDefenseShopGoodsType.Buff;

	public int QualityId { get; set; } = 1;

	public string Name { get; set; }

	public string Desc { get; set; }

	public string[]? DescArgs { get; set; }

	public string Icon { get; set; }

	public int CanPurchaseNum { get; set; }

	public bool Disable => IsSold;

	public ETrapDefenseShopGoodsUnavailableReason DisableReason
	{
		get
		{
			if (IsSold)
			{
				return ETrapDefenseShopGoodsUnavailableReason.SoldOut;
			}
			return ETrapDefenseShopGoodsUnavailableReason.None;
		}
	}

	public Func<PropMediumItemGrid> GetItemGridParam { get; set; }

	public static TrapDefenseShopBuffData Create(TrapDefenseShopProductPbInfo serverData)
	{
		TrapDefenseShopBuffData trapDefenseShopBuffData = new TrapDefenseShopBuffData();
		trapDefenseShopBuffData.Init(serverData);
		return trapDefenseShopBuffData;
	}

	public void Update(TrapDefenseShopProductPbInfo serverData)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		TrapDefenseShopBdGroupPbInfo bdGroupPbInfo = serverData.BdGroupPbInfo;
		Id = ((bdGroupPbInfo != null) ? bdGroupPbInfo.BdGrougConfigId : 0);
		TrapDefenseRougeModeData rougeModeData = TrapDefenseModel.Instance.RougeModeData;
		if (rougeModeData != null && rougeModeData.BdBuffDataMap.TryGetValue(Id, out TrapDefenseBdBuffData value))
		{
			BdBuffData = value;
		}
		else
		{
			BdBuffData = null;
		}
		if (BdBuffData != null)
		{
			if (BdBuffData.IsActive && BdBuffData.Level < BdBuffData.MaxLevel)
			{
				Config = TrapDefenseConfig.Instance.GetBdBuffByLevelAndGroup(BdBuffData.Level + 1, BdBuffData.Config.Id) ?? BdBuffData.BdBuffConfig;
			}
			else
			{
				Config = BdBuffData.BdBuffConfig;
			}
			Name = Config.Name;
			Desc = Config.Desc;
			DescArgs = Config.DescArgs();
			Icon = Config.Icon;
			QualityId = BdBuffData.Config.Quality;
			OriginalPrice = serverData.OriginalPrice;
			CurrentPrice = serverData.DiscountPrice;
			TrapDefenseShopBdGroupPbInfo bdGroupPbInfo2 = serverData.BdGroupPbInfo;
			IsSold = bdGroupPbInfo2 != null && bdGroupPbInfo2.IsSold;
		}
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
			IsDisable = Disable,
			SubIconPath = Config.SubIcon
		};
	}

	private void Init(TrapDefenseShopProductPbInfo serverData)
	{
		GetItemGridParam = BuildItemGridParam;
		Update(serverData);
	}
}
