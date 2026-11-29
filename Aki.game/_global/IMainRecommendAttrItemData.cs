using System.Collections.Generic;

public interface IMainRecommendAttrItemData
{
	string? CostLabel { get; set; }

	List<RecommendItemData> Items { get; set; }
}
