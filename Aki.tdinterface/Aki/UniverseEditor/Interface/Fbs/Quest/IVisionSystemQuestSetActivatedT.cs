namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IVisionSystemQuestSetActivatedT
{
	public EVisionSystemQuestType Type { get; set; }

	public EVisionSetType SetType { get; set; }

	public IVisionSystemQuestSetActivatedT()
	{
		Type = EVisionSystemQuestType.HasVisionGetTargetLevel;
		SetType = EVisionSetType.None;
	}
}
