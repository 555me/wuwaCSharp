using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class ITwoDimensionOutlineFolderNodeT
{
	public ETwoDimensionOutlineNodeType Type { get; set; }

	public string Id { get; set; }

	public string Name { get; set; }

	public List<TTwoDimensionOutlineNodeUnion> Children { get; set; }

	public bool _Folded { get; set; }

	public byte NullMask { get; set; }

	public ITwoDimensionOutlineFolderNodeT()
	{
		Type = ETwoDimensionOutlineNodeType.Folder;
		Id = null;
		Name = null;
		Children = null;
		_Folded = false;
		NullMask = 0;
	}
}
