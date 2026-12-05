using System.Collections.Generic;
using Aki.Protocol;

public class PayShopInfoData
{
	public int Id;

	public long UpdateTime;

	public long LastUpdateTime;

	public int ShopTabViewType;

	public int DynamicTabId;

	public int Sort;

	public List<int> Money = new List<int>();

	public int SortRule;

	public string TabContentPath = "";

	public bool EnableServerRedDot;

	public void Phrase(PayShopInfo info)
	{
		Id = info.Id;
		UpdateTime = MathUtils.Instance.LongToBigInt(info.UpdateTime);
		LastUpdateTime = MathUtils.Instance.LongToBigInt(info.LastUpdateTime);
		ShopTabViewType = info.ShopTabViewType;
		DynamicTabId = info.DynamicTabId;
		Sort = info.Sort;
		Money = new List<int>((IEnumerable<int>)info.Money);
		SortRule = info.SortRule;
		TabContentPath = info.PayShopTabTogContent;
		EnableServerRedDot = info.EnableServerRedDot;
	}
}
