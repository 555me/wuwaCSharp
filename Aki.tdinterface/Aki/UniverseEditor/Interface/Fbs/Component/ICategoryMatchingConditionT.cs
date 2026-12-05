namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingConditionT
{
	public IDynamicEntityMatchT EntityMatch { get; set; }

	public string SelfState { get; set; }

	public ICategoryMatchingConditionT()
	{
		EntityMatch = null;
		SelfState = null;
	}
}
