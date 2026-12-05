namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyItemDataT
{
	public int ItemId { get; set; }

	public int Count { get; set; }

	public bool IsAll { get; set; }

	public IDestroyItemDataT()
	{
		ItemId = 0;
		Count = 0;
		IsAll = false;
	}
}
