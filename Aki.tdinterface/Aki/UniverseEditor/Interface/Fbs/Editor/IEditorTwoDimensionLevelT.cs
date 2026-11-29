using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.LevelPlay;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IEditorTwoDimensionLevelT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public List<TTwoDimensionItemUnion> ItemList { get; set; }

	public IEditorTwoDimensionLevelT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		ItemList = null;
	}
}
