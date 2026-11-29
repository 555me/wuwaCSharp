using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class TransitionPopupViewParams
{
	public int? BoardId { get; set; }

	public bool InPlot { get; set; }

	public float? Duration { get; set; }

	public ITransitionPopupStyle? Style { get; set; }
}
