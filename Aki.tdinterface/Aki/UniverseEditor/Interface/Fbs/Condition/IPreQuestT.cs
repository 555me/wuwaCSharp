namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPreQuestT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int PreQuestId { get; set; }

	public IPreQuestT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		PreQuestId = 0;
	}
}
