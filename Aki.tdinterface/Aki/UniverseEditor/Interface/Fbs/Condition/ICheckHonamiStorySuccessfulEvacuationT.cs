namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHonamiStorySuccessfulEvacuationT
{
	public ECondition Type { get; set; }

	public bool IsSuccessful { get; set; }

	public ICheckHonamiStorySuccessfulEvacuationT()
	{
		Type = ECondition.CompareVar;
		IsSuccessful = false;
	}
}
