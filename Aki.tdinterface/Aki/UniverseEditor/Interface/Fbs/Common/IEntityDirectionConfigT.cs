using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IEntityDirectionConfigT
{
	public int LevelId { get; set; }

	public List<IEntityDirectionT> EntityDirectionConfig { get; set; }

	public IEntityDirectionConfigT()
	{
		LevelId = 0;
		EntityDirectionConfig = null;
	}
}
