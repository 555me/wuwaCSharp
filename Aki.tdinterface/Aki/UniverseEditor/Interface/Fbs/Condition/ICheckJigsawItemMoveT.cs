namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckJigsawItemMoveT
{
	public ECheckJigsawInfoType Type { get; set; }

	public int ItemEntityId { get; set; }

	public ECompare Compare { get; set; }

	public ICheckJigsawItemMoveT()
	{
		Type = ECheckJigsawInfoType.CheckJigsawItemPlaceIndex;
		ItemEntityId = 0;
		Compare = ECompare.Eq;
	}
}
