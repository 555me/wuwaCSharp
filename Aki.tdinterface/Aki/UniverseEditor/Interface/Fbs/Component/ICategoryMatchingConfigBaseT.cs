namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingConfigBaseT
{
	public ICategoryMatchingConditionT Condition { get; set; }

	public ICategoryMatchingAnimationBaseT Animation { get; set; }

	public ICategoryMatchingSucceedBaseT Callback { get; set; }

	public ICategoryMatchingConfigBaseT()
	{
		Condition = null;
		Animation = null;
		Callback = null;
	}
}
