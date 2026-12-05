namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyQuestItemT
{
	public int ItemId { get; set; }

	public int Count { get; set; }

	public bool IsAll { get; set; }

	public IDestroyQuestItemT()
	{
		ItemId = 0;
		Count = 0;
		IsAll = false;
	}
}
