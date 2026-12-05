namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IItemConfigT
{
	public int ItemId { get; set; }

	public int Count { get; set; }

	public IItemConfigT()
	{
		ItemId = 0;
		Count = 0;
	}
}
