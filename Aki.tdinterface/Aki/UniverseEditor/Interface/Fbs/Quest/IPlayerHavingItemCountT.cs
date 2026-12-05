namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IPlayerHavingItemCountT
{
	public EBindingProgressType Type { get; set; }

	public int ItemId { get; set; }

	public IPlayerHavingItemCountT()
	{
		Type = EBindingProgressType.PlayerHavingItemCount;
		ItemId = 0;
	}
}
