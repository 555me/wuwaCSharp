namespace Aki.TDConfigMgr.Action;

public class IMoveJigsawItem_SetValue
{
	public ESetJigsawItemType Type;

	public int ItemEntityId;

	public int FoundationEntityId;

	public IPieceIndex Destination;
}
