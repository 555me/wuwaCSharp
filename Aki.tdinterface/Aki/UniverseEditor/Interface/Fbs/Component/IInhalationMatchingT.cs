namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IInhalationMatchingT
{
	public int InhalationStrength { get; set; }

	public ICategoryMatchingConditionT EntityMatch { get; set; }

	public IInhalationMatchingT()
	{
		InhalationStrength = 0;
		EntityMatch = null;
	}
}
