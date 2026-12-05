namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoHintStepBaseT
{
	public EWuWaGoHintStepType Type { get; set; }

	public IWuWaGoHintStepBaseT()
	{
		Type = EWuWaGoHintStepType.Move;
	}
}
