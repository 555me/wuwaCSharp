using System.Collections.Generic;

namespace CSharpScript.Game.Module.Plot;

public class PlotReviewViewData
{
	public List<PlotReviewItemData> PlotReviewItemDataList { get; set; }

	public PlotReviewViewData()
	{
		PlotReviewItemDataList = new List<PlotReviewItemData>();
	}
}
