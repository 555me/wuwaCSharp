namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IEntityStateConditionT
{
	public int EntityId { get; set; }

	public string State { get; set; }

	public IEntityStateConditionT()
	{
		EntityId = 0;
		State = null;
	}
}
