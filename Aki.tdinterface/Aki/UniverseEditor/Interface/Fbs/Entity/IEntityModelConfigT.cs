using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEntityModelConfigT
{
	public List<IEntityModelT> Models { get; set; }

	public IEntityModelConfigT()
	{
		Models = null;
	}
}
