namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetEntityInvisibleT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public int EntityId { get; set; }

	public ITargetEntityInvisibleT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		EntityId = 0;
	}
}
