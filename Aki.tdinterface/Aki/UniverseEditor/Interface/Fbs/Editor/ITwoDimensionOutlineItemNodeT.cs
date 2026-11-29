namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ITwoDimensionOutlineItemNodeT
{
	public ETwoDimensionOutlineNodeType Type { get; set; }

	public int Id { get; set; }

	public ITwoDimensionOutlineItemNodeT()
	{
		Type = ETwoDimensionOutlineNodeType.Folder;
		Id = 0;
	}
}
