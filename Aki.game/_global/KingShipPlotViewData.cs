using System;
using System.Collections.Generic;

public class KingShipPlotViewData : IKingShipPlotViewData
{
	public string Path { get; set; }

	public List<string> FlowId { get; set; }

	public Action OnCloseCallBack { get; set; }
}
