using System.Collections.Generic;
using Aki.Protocol;

public interface ISurvivorsShopViewInfo
{
	List<GoodsDetail> DataList { get; }

	int RefreshItemId { get; }

	int RefreshCost { get; }
}
