using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityPrefabConfigT
{
	public List<IEntityPrefabT> Prefabs { get; set; }

	public IEntityPrefabConfigT()
	{
		Prefabs = null;
	}
}
