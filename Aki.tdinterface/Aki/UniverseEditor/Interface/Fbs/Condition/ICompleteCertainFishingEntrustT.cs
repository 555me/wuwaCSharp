namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompleteCertainFishingEntrustT
{
	public ECondition Type { get; set; }

	public int Id { get; set; }

	public int Count { get; set; }

	public ICompleteCertainFishingEntrustT()
	{
		Type = ECondition.CompareVar;
		Id = 0;
		Count = 0;
	}
}
