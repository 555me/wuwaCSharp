using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityOwnerDataT
{
	public int LevelId { get; set; }

	public int EntityId { get; set; }

	public List<TEntityOwnerUnion> Owner { get; set; }

	public IEntityOwnerDataT()
	{
		LevelId = 0;
		EntityId = 0;
		Owner = null;
	}
}
