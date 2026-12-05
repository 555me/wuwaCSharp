using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class ViewHandle
{
	public EUiViewName? ViewName { get; set; }

	public UiParam? Param { get; set; }

	public TCallback? Callback { get; set; }

	public long? OwnerId { get; set; }

	public ViewHandle(EUiViewName? viewName = null, UiParam? param = null, TCallback? callback = null, long? ownerId = null)
	{
		ViewName = viewName;
		Param = param;
		Callback = callback;
		OwnerId = ownerId;
	}
}
