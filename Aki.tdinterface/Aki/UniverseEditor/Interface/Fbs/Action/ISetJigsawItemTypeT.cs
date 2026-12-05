namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetJigsawItemTypeT
{
	public ESetJigsawItemType Type { get; set; }

	public ISetJigsawItemTypeT()
	{
		Type = ESetJigsawItemType.MoveJigsawItem;
	}
}
