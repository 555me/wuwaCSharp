namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareDungeonIdT
{
	public ECondition Type { get; set; }

	public int DungeonId { get; set; }

	public ECompare Compare { get; set; }

	public ICompareDungeonIdT()
	{
		Type = ECondition.CompareVar;
		DungeonId = 0;
		Compare = ECompare.Eq;
	}
}
