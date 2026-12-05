namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ISystemStateConditonT
{
	public EAccessQuestCondition Type { get; set; }

	public TCheckSystemStateUnion Config { get; set; }

	public ISystemStateConditonT()
	{
		Type = EAccessQuestCondition.ExploreLevel;
		Config = null;
	}
}
