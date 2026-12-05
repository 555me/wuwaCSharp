using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.UiNavigation;

public class PlotMoveForwardComponent : PlotInteractComponentBase
{
	public PlotMoveForwardComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerPlotForward, value * 0.7f);
	}

	protected override bool CheckAxisCanInput()
	{
		return !InputModel.Instance.IsAxisBlock(EInputAxis.LookUp);
	}
}
