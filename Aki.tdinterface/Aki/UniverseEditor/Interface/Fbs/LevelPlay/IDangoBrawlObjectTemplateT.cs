using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IDangoBrawlObjectTemplateT
{
	public int Id { get; set; }

	public EDangoBrawlObjectType SubType { get; set; }

	public int DataId { get; set; }

	public IVector2T LinkCenterOffset { get; set; }

	public List<IIntVector2T> ShapeCells { get; set; }

	public List<IIntVector2T> StarCells { get; set; }

	public byte NullMask { get; set; }

	public IDangoBrawlObjectTemplateT()
	{
		Id = 0;
		SubType = EDangoBrawlObjectType.Bag;
		DataId = 0;
		LinkCenterOffset = null;
		ShapeCells = null;
		StarCells = null;
		NullMask = 0;
	}
}
