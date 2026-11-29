namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRhythmSpaceshipConditionStepInteractT
{
	public ERhythmSpaceshipConditionStep Type { get; set; }

	public IRhythmSpaceshipConditionStepInteractT()
	{
		Type = ERhythmSpaceshipConditionStep.Interact;
	}
}
