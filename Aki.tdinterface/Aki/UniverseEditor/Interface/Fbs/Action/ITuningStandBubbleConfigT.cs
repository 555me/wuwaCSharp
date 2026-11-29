namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITuningStandBubbleConfigT
{
	public ETuningStandBubbleTriggerType TriggerType { get; set; }

	public IPlayFlowT Flow { get; set; }

	public ITuningStandBubbleConfigT()
	{
		TriggerType = ETuningStandBubbleTriggerType.Enter;
		Flow = null;
	}
}
