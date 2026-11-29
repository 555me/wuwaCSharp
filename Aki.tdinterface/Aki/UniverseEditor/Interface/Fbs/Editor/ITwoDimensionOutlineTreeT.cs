namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ITwoDimensionOutlineTreeT
{
	public ITwoDimensionOutlineFolderNodeT Root { get; set; }

	public int NextFolderIndex { get; set; }

	public ITwoDimensionOutlineTreeT()
	{
		Root = null;
		NextFolderIndex = 0;
	}
}
