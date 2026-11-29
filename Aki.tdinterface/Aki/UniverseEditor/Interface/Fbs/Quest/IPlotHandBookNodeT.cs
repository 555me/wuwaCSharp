using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPlotHandBookNodeT
{
	public string TidTip { get; set; }

	public IFlowStateIndexT Flow { get; set; }

	public bool IsHideUi { get; set; }

	public IPlotHandBookNodeT()
	{
		TidTip = null;
		Flow = null;
		IsHideUi = false;
	}
}
