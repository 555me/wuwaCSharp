using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.UiNavigation;

public class PlotMoveRightComponent : PlotInteractComponentBase
{
	public PlotMoveRightComponent(int hotKeyMapIndex)
		: base(hotKeyMapIndex)
	{
	}

	protected override void OnInputAxis(string axisName, float value)
	{
		EventSystem.Instance.Emit(EEventName.NavigationTriggerPlotRight, value * 0.7f);
	}

	protected override bool CheckAxisCanInput()
	{
		return !InputModel.Instance.IsAxisBlock(EInputAxis.Turn);
	}
}
