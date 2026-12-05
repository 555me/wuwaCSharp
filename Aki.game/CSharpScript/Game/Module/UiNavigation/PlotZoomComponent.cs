using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.UiNavigation;

public class PlotZoomComponent : PlotInteractComponentBase
{
	public PlotZoomComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerPlotZoom, value * 30f);
	}

	protected override bool CheckAxisCanInput()
	{
		return !InputModel.Instance.IsAxisBlock(EInputAxis.Zoom);
	}
}
