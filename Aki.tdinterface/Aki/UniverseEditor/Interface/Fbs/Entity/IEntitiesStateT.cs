using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntitiesStateT
{
	public List<IEntityStateT> Entities { get; set; }

	public int LevelId { get; set; }

	public byte NullMask { get; set; }

	public IEntitiesStateT()
	{
		Entities = null;
		LevelId = 0;
		NullMask = 0;
	}
}
