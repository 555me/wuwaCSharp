namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStoryActivateTalentT
{
	public ECondition Type { get; set; }

	public int TalentId { get; set; }

	public bool IsActivated { get; set; }

	public ICheckHonamiStoryActivateTalentT()
	{
		Type = ECondition.CompareVar;
		TalentId = 0;
		IsActivated = false;
	}
}
