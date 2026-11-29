namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreLevelPlayCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public int PreLevelPlay { get; set; }

	public IPreLevelPlayCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		PreLevelPlay = 0;
	}
}
