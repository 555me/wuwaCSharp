using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITalkOptionVisualNovel_SetValue
{
	public ETalkOptionParamType Type;

	public int? PlotOptionId;

	public List<IVisualNovelPerformanceBase>? OptionPerformances;

	public ITalkOptionVisualNovelDoubleConfirm? DoubleConfirm;
}
