namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestBaseT
{
	public EVisionSystemQuestType Type { get; set; }

	public IVisionSystemQuestBaseT()
	{
		Type = EVisionSystemQuestType.HasVisionGetTargetLevel;
	}
}
