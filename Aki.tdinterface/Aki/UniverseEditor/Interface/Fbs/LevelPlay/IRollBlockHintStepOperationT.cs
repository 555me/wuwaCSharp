namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockHintStepOperationT
{
	public ERollBlockHintStepType Type { get; set; }

	public IRollBlockHintStepOperationT()
	{
		Type = ERollBlockHintStepType.Roll;
	}
}
