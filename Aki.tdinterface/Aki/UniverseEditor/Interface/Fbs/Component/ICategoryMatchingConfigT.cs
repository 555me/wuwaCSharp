namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICategoryMatchingConfigT
{
	public ICategoryMatchingConditionT Condition { get; set; }

	public ICategoryMatchingAnimationT Animation { get; set; }

	public ICategoryMatchingSucceedT Callback { get; set; }

	public IItemLockingConfigT ItemLockingConfig { get; set; }

	public ICategoryMatchingConfigT()
	{
		Condition = null;
		Animation = null;
		Callback = null;
		ItemLockingConfig = null;
	}
}
