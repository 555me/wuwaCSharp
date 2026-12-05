using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopGoods : ITrapDefenseShopGoods
{
	public int Id { get; set; }

	public int? OriginalPrice { get; set; }

	public int CurrentPrice { get; set; }

	public ETrapDefenseShopGoodsType Type { get; set; }

	public int QualityId { get; set; }

	public string Name { get; set; } = "";

	public string Desc { get; set; } = "";

	public string[]? DescArgs { get; set; }

	public string Icon { get; set; } = "";

	public bool Disable { get; }

	public int CanPurchaseNum { get; }

	public ETrapDefenseShopGoodsUnavailableReason DisableReason { get; }

	public Func<PropMediumItemGrid> GetItemGridParam { get; set; }
}
