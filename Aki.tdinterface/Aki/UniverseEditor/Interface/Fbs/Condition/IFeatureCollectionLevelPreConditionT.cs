namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IFeatureCollectionLevelPreConditionT
{
	public EAccessQuestCondition Type { get; set; }

	public int Id { get; set; }

	public ECompare Compare { get; set; }

	public int Level { get; set; }

	public IFeatureCollectionLevelPreConditionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		Id = 0;
		Compare = ECompare.Eq;
		Level = 0;
	}
}
