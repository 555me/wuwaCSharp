using System.Collections.Generic;

public class MultiTemplateScrollViewRefreshContext
{
	public List<IMultiTemplateGridData> DataList { get; set; }

	public bool KeepContentPosition { get; set; }

	public int ScrollToGridIndex { get; set; } = -1;

	public bool PlayGridAnim { get; set; }

	public string GridAnimName { get; set; } = "";

	public MultiTemplateScrollViewRefreshContext(List<IMultiTemplateGridData> dataList)
	{
		DataList = dataList;
	}
}
