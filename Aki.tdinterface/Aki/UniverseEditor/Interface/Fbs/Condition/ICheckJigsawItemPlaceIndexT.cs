namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckJigsawItemPlaceIndexT
{
	public ECheckJigsawInfoType Type { get; set; }

	public int ItemEntityId { get; set; }

	public int FoundationEntityId { get; set; }

	public IPieceIndexT PlaceIndex { get; set; }

	public ECompare Compare { get; set; }

	public ICheckJigsawItemPlaceIndexT()
	{
		Type = ECheckJigsawInfoType.CheckJigsawItemPlaceIndex;
		ItemEntityId = 0;
		FoundationEntityId = 0;
		PlaceIndex = null;
		Compare = ECompare.Eq;
	}
}
