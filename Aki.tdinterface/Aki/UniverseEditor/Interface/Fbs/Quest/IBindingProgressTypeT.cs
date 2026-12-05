namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IBindingProgressTypeT
{
	public EBindingProgressType Type { get; set; }

	public IBindingProgressTypeT()
	{
		Type = EBindingProgressType.PlayerHavingItemCount;
	}
}
