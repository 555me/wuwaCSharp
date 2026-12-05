using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IAllEntityGravityDirectionConfigT
{
	public List<IEntityDirectionConfigT> AllConfig { get; set; }

	public IAllEntityGravityDirectionConfigT()
	{
		AllConfig = null;
	}
}
