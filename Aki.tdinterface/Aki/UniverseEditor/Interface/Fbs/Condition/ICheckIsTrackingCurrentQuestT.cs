namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsTrackingCurrentQuestT
{
	public ECondition Type { get; set; }

	public ICheckIsTrackingCurrentQuestT()
	{
		Type = ECondition.CompareVar;
	}
}
