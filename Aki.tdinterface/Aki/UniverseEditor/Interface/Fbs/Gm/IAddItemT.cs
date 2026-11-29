namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class IAddItemT
{
	public EGmCommand Type { get; set; }

	public int ItemId { get; set; }

	public int Count { get; set; }

	public IAddItemT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		ItemId = 0;
		Count = 0;
	}
}
