namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IExploreLevelCondtionT
{
	public EAccessQuestCondition Type { get; set; }

	public int ExploreLevel { get; set; }

	public IExploreLevelCondtionT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		ExploreLevel = 0;
	}
}
