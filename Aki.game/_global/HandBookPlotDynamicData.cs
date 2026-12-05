using System;
using Aki.TDConfigMgr.Action;

public class HandBookPlotDynamicData
{
	public Nullable PlotAudio;

	public string? TalkOwnerName;

	public string? TalkText;

	public ITalkOption? TalkOption;

	public int TalkItemId = -1;

	public int PlotId = -1;

	public bool? IsChoseOption = false;

	public int? OptionIndex = 0;

	public bool? OptionTalker;

	public int MoveId;

	public string? NodeText;

	public string BelongToNode = "";
}
