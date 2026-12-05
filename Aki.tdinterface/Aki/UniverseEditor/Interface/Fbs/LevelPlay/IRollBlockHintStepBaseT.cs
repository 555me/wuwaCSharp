namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockHintStepBaseT
{
	public ERollBlockHintStepType Type { get; set; }

	public IRollBlockHintStepBaseT()
	{
		Type = ERollBlockHintStepType.Roll;
	}
}
