namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCollectiblesDetectionAllowedT
{
	public ECondition Type { get; set; }

	public int CollectiblesDetectionId { get; set; }

	public bool IsDetectable { get; set; }

	public ICheckCollectiblesDetectionAllowedT()
	{
		Type = ECondition.CompareVar;
		CollectiblesDetectionId = 0;
		IsDetectable = false;
	}
}
