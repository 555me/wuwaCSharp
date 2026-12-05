namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckAvailableSunSpiritCountT
{
	public ECondition Type { get; set; }

	public int AreaId { get; set; }

	public ECompare Compare { get; set; }

	public int Count { get; set; }

	public ICheckAvailableSunSpiritCountT()
	{
		Type = ECondition.CompareVar;
		AreaId = 0;
		Compare = ECompare.Eq;
		Count = 0;
	}
}
