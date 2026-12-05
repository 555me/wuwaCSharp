namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IVisibleConditionT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public IVisibleConditionT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
	}
}
