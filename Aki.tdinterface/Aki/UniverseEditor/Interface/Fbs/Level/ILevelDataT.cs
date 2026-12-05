using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Entity;

namespace Aki.UniverseEditor.Interface.Fbs.Level;

public class ILevelDataT
{
	public List<IEntityDataT> EntityDatas { get; set; }

	public ILevelDataT()
	{
		EntityDatas = null;
	}
}
