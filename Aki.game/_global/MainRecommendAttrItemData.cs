using System.Collections.Generic;

public class MainRecommendAttrItemData : IMainRecommendAttrItemData
{
	public string? CostLabel { get; set; }

	public List<RecommendItemData> Items { get; set; } = new List<RecommendItemData>();
}
