using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.LevelPlay;

namespace Aki.UniverseEditor.Interface.Fbs.Editor;

public class IDangoBrawlLevelT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public List<TTwoDimensionItemUnion> ItemList { get; set; }

	public IDangoBrawlLevelT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		ItemList = null;
	}
}
