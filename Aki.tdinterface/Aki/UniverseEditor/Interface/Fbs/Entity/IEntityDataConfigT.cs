using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityDataConfigT
{
	public List<IEntityTemplateT> EntityDatas { get; set; }

	public IEntityDataConfigT()
	{
		EntityDatas = null;
	}
}
