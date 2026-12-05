using CSharpScript.Game.Input;

namespace CSharpScript.Game.Module.ComboTimeline.Entry;

public class ComboTimelineReplayInputBlocker
{
	private InputLayer? Layer;

	public void Enable(int unitId)
	{
		if (unitId != 0)
		{
			InputLayer inputLayer = InputController.Instance.CreateInputLayer(EInputLayer.Swallow);
			if (inputLayer != null)
			{
				InputController.Instance.AddInputLayer(unitId, inputLayer);
				Layer = inputLayer;
			}
		}
		InputController.Instance.SetMoveControlEnabled(bFront: false, bBack: false, bLeft: false, bRight: false);
	}

	public void Disable()
	{
		if (Layer != null)
		{
			InputController.Instance.RemoveInputLayer(Layer);
			Layer.Clear();
			Layer = null;
		}
		InputController.Instance.SetMoveControlEnabled(bFront: true, bBack: true, bLeft: true, bRight: true);
	}
}
