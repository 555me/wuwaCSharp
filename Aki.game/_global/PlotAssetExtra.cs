using System.Collections.Generic;

public class PlotAssetExtra(string plotId)
{
	public readonly string PlotId = plotId;

	public string? VideoPath;

	public List<int> QteIds = new List<int>();
}
