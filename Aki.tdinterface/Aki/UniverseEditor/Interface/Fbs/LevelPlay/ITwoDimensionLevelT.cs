using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ITwoDimensionLevelT
{
	public int Id { get; set; }

	public ETwoDimensionLevelType Type { get; set; }

	public List<TTwoDimensionItemUnion> ItemList { get; set; }

	public ITwoDimensionLevelT()
	{
		Id = 0;
		Type = ETwoDimensionLevelType.Marble;
		ItemList = null;
	}
}
