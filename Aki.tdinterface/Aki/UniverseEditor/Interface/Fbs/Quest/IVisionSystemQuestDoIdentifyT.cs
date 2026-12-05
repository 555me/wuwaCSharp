namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestDoIdentifyT
{
	public EVisionSystemQuestType Type { get; set; }

	public IVisionSystemQuestDoIdentifyT()
	{
		Type = EVisionSystemQuestType.HasVisionGetTargetLevel;
	}
}
