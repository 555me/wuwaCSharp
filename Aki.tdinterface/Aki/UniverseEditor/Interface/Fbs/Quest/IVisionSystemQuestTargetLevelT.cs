namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestTargetLevelT
{
	public EVisionSystemQuestType Type { get; set; }

	public int TargetLevel { get; set; }

	public IVisionSystemQuestTargetLevelT()
	{
		Type = EVisionSystemQuestType.HasVisionGetTargetLevel;
		TargetLevel = 0;
	}
}
