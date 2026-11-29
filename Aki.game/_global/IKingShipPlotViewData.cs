using System;
using System.Collections.Generic;

public interface IKingShipPlotViewData
{
	string Path { get; set; }

	List<string> FlowId { get; set; }

	Action OnCloseCallBack { get; set; }
}
