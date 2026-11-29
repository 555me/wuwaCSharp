using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class ILevelCustomPrimitiveDataT
{
	public int LevelId { get; set; }

	public List<IEntityCustomPrimitiveDataT> Entities { get; set; }

	public ILevelCustomPrimitiveDataT()
	{
		LevelId = 0;
		Entities = null;
	}
}
