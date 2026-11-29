using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;

namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseShopGoods
{
	int Id { get; set; }

	int? OriginalPrice { get; set; }

	int CurrentPrice { get; set; }

	ETrapDefenseShopGoodsType Type { get; set; }

	int QualityId { get; set; }

	string Name { get; set; }

	string Desc { get; set; }

	string[]? DescArgs { get; set; }

	string Icon { get; set; }

	bool Disable { get; }

	int CanPurchaseNum { get; }

	ETrapDefenseShopGoodsUnavailableReason DisableReason { get; }

	Func<PropMediumItemGrid> GetItemGridParam { get; set; }
}
