namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoHintStepInteractT
{
	public EWuWaGoHintStepType Type { get; set; }

	public IWuWaGoHintStepInteractT()
	{
		Type = EWuWaGoHintStepType.Move;
	}
}
