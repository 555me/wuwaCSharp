using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionVisualNovelT
{
	public ETalkOptionParamType Type { get; set; }

	public int PlotOptionId { get; set; }

	public List<TVisualNovelPerformanceUnion> OptionPerformances { get; set; }

	public ITalkOptionVisualNovelDoubleConfirmT DoubleConfirm { get; set; }

	public byte NullMask { get; set; }

	public ITalkOptionVisualNovelT()
	{
		Type = ETalkOptionParamType.QteSucceed;
		PlotOptionId = 0;
		OptionPerformances = null;
		DoubleConfirm = null;
		NullMask = 0;
	}
}
