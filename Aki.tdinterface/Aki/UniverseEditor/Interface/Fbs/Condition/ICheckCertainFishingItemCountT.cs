namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckCertainFishingItemCountT
{
	public ECondition Type { get; set; }

	public int Id { get; set; }

	public ECompare Compare { get; set; }

	public int Count { get; set; }

	public ICheckCertainFishingItemCountT()
	{
		Type = ECondition.CompareVar;
		Id = 0;
		Compare = ECompare.Eq;
		Count = 0;
	}
}
