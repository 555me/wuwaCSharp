namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICustomPlaceholderBindingProgressT
{
	public string PlaceHolderName { get; set; }

	public IPlayerHavingItemCountT BindingProgressType { get; set; }

	public ICustomPlaceholderBindingProgressT()
	{
		PlaceHolderName = null;
		BindingProgressType = null;
	}
}
