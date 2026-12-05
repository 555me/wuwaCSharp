using System.Collections.Generic;
using Aki.Protocol;

internal class SurvivorsShopViewInfo : ISurvivorsShopViewInfo
{
	public List<GoodsDetail> DataList { get; set; }

	public int RefreshItemId { get; set; }

	public int RefreshCost { get; set; }
}
