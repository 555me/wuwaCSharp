using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.PlotView;

public interface ISimulatePlot
{
	ITalkItem? CurrentSubtitle { get; }

	void SimulateClickSubtitle();

	void SimulateClickOption();
}
