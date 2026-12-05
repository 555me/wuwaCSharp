namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityIsVisibilityT
{
	public ECondition Type { get; set; }

	public int EntityId { get; set; }

	public bool IsVisible { get; set; }

	public ICheckEntityIsVisibilityT()
	{
		Type = ECondition.CompareVar;
		EntityId = 0;
		IsVisible = false;
	}
}
