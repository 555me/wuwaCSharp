namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveJigsawItemT
{
	public ESetJigsawItemType Type { get; set; }

	public int ItemEntityId { get; set; }

	public int FoundationEntityId { get; set; }

	public IPieceIndexT Destination { get; set; }

	public IMoveJigsawItemT()
	{
		Type = ESetJigsawItemType.MoveJigsawItem;
		ItemEntityId = 0;
		FoundationEntityId = 0;
		Destination = null;
	}
}
